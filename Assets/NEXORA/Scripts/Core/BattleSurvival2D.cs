using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class BattleSurvival2D : MonoBehaviour
{
    static Sprite circleSprite, squareSprite;
    Camera cam;
    Canvas canvas;
    Text statusText, hpText, ammoText, zoneText, waveText, toastText;
    GameObject menuRoot, hudRoot, endRoot;
    Transform player;
    Transform worldRoot;
    SpriteRenderer playerRenderer;
    readonly List<Enemy2D> enemies = new List<Enemy2D>();
    readonly List<Bullet2D> bullets = new List<Bullet2D>();
    readonly List<Loot2D> loot = new List<Loot2D>();
    Vector2 moveInput;
    bool firing, playing, ended;
    float playerHp = 100f, fireTimer, zoneRadius = 31f, zoneTimer, toastTimer;
    int ammo = 90, magazine = 30, wave = 1, kills, medkits = 2;
    const int MaxMagazine = 30;

    void Awake()
    {
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        Application.targetFrameRate = 60;
        foreach (GameObject root in gameObject.scene.GetRootGameObjects())
            if (root != gameObject) Destroy(root);
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        MakeSprites();
        BuildCamera();
        BuildCanvas();
        ShowMenu();
    }

    static void MakeSprites()
    {
        if (circleSprite != null) return;
        circleSprite = MakeSprite(true);
        squareSprite = MakeSprite(false);
    }

    static Sprite MakeSprite(bool circle)
    {
        const int size = 64;
        Texture2D t = new Texture2D(size, size, TextureFormat.RGBA32, false);
        t.filterMode = FilterMode.Bilinear;
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float dx = (x + .5f - size * .5f) / (size * .5f);
            float dy = (y + .5f - size * .5f) / (size * .5f);
            bool inside = !circle || dx * dx + dy * dy <= 1f;
            t.SetPixel(x, y, inside ? Color.white : Color.clear);
        }
        t.Apply();
        return Sprite.Create(t, new Rect(0, 0, size, size), new Vector2(.5f, .5f), 64);
    }

    void BuildCamera()
    {
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cam = cameraObject.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 11f;
        cam.backgroundColor = new Color(.035f, .10f, .12f);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cameraObject.transform.position = new Vector3(0, 0, -10);
    }

    void BuildCanvas()
    {
        GameObject go = new GameObject("Game UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;
        CanvasScaler scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = .5f;
        if (FindObjectOfType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
    }

    void ShowMenu()
    {
        menuRoot = Panel("Main Menu", new Color(.025f, .055f, .09f, .96f), Vector2.zero, Vector2.one);
        Label(menuRoot.transform, "NEXORA", new Vector2(.2f,.61f), new Vector2(.8f,.82f), 100, new Color(1f,.78f,.12f), TextAnchor.MiddleCenter);
        Label(menuRoot.transform, "BATTLE SURVIVAL", new Vector2(.2f,.52f), new Vector2(.8f,.64f), 42, Color.white, TextAnchor.MiddleCenter);
        Label(menuRoot.transform, "SURVIVE • LOOT • FIGHT • WIN", new Vector2(.2f,.43f), new Vector2(.8f,.51f), 25, new Color(.55f,.85f,1f), TextAnchor.MiddleCenter);
        Button(menuRoot.transform, "PLAY", new Vector2(.36f,.22f), new Vector2(.64f,.37f), new Color(.95f,.55f,.05f), StartGame);
        Label(menuRoot.transform, "OFFLINE MODE  |  MOBILE READY", new Vector2(.2f,.08f), new Vector2(.8f,.16f), 20, new Color(.7f,.78f,.82f), TextAnchor.MiddleCenter);
    }

    void StartGame()
    {
        Time.timeScale = 1f;
        if (menuRoot != null) Destroy(menuRoot);
        if (endRoot != null) Destroy(endRoot);
        foreach (Enemy2D e in enemies) if (e != null) Destroy(e.gameObject);
        foreach (Bullet2D b in bullets) if (b != null) Destroy(b.gameObject);
        foreach (Loot2D l in loot) if (l != null) Destroy(l.gameObject);
        enemies.Clear(); bullets.Clear(); loot.Clear();
        playerHp = 100; ammo = 90; magazine = MaxMagazine; medkits = 2;
        wave = 1; kills = 0; zoneRadius = 31; zoneTimer = 0;
        ended = false; playing = true; moveInput = Vector2.zero; firing = false;
        if (worldRoot != null) Destroy(worldRoot.gameObject);
        worldRoot = new GameObject("Battle World").transform;
        player = null;
        BuildArena();
        BuildPlayer();
        BuildHud();
        SpawnWave();
        ShowToast("WAVE 1 — SURVIVE!");
    }

    void BuildArena()
    {
        MakeWorld("Grassland", Vector2.zero, new Vector2(90,90), new Color(.12f,.34f,.22f), squareSprite, -5);
        MakeWorld("Central Ground", Vector2.zero, new Vector2(54,54), new Color(.19f,.42f,.25f), squareSprite, -4);
        // Roads and buildings
        MakeWorld("North Road", new Vector2(0,18), new Vector2(58,4), new Color(.28f,.29f,.27f), squareSprite, -3);
        MakeWorld("South Road", new Vector2(0,-18), new Vector2(58,4), new Color(.28f,.29f,.27f), squareSprite, -3);
        Vector2[] blocks = { new Vector2(-17,12), new Vector2(17,12), new Vector2(-17,-12), new Vector2(17,-12), new Vector2(-8,0), new Vector2(8,0) };
        for (int i=0;i<blocks.Length;i++)
        {
            MakeWorld("Building", blocks[i], new Vector2(5.5f,4.5f), new Color(.43f,.34f,.25f), squareSprite, -1);
            MakeWorld("Roof", blocks[i]+new Vector2(0,.7f), new Vector2(5.2f,1.0f), new Color(.19f,.22f,.25f), squareSprite, 0);
        }
        for (int i=0;i<22;i++)
        {
            float a=i*Mathf.PI*2/22f;
            Vector2 p=new Vector2(Mathf.Cos(a),Mathf.Sin(a))*34f;
            MakeWorld("Tree",p,new Vector2(2.2f,2.2f),new Color(.055f,.22f,.12f),circleSprite,1);
        }
        GameObject ring = new GameObject("Safe Zone Ring");
        ring.transform.SetParent(worldRoot, true);
        LineRenderer line = ring.AddComponent<LineRenderer>();
        line.useWorldSpace = true; line.loop = true; line.positionCount = 96;
        line.startWidth = .16f; line.endWidth = .16f;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startColor = new Color(.15f,.85f,1f); line.endColor = new Color(.15f,.85f,1f);
        ring.AddComponent<SafeRing2D>().owner = this;
    }

    GameObject MakeWorld(string n, Vector2 p, Vector2 size, Color color, Sprite sprite, int order)
    {
        GameObject go = new GameObject(n);
        if (worldRoot != null) go.transform.SetParent(worldRoot, true);
        go.transform.position = p;
        go.transform.localScale = size;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite; sr.color = color; sr.sortingOrder = order;
        return go;
    }

    void BuildPlayer()
    {
        GameObject go = MakeWorld("Player", Vector2.zero, new Vector2(1.05f,1.05f), new Color(.12f,.72f,1f), circleSprite, 8);
        player = go.transform; playerRenderer = go.GetComponent<SpriteRenderer>();
        MakeWorld("Player Helmet", new Vector2(0,.18f), new Vector2(.5f,.5f), new Color(.95f,.72f,.16f), circleSprite, 9).transform.SetParent(player);
    }

    void BuildHud()
    {
        hudRoot = new GameObject("HUD", typeof(RectTransform));
        hudRoot.transform.SetParent(canvas.transform,false);
        RectTransform hudRect=hudRoot.GetComponent<RectTransform>();
        hudRect.anchorMin=Vector2.zero;hudRect.anchorMax=Vector2.one;hudRect.offsetMin=Vector2.zero;hudRect.offsetMax=Vector2.zero;
        statusText=Label(hudRoot.transform,"",new Vector2(.02f,.90f),new Vector2(.40f,.99f),28,Color.white,TextAnchor.MiddleLeft);
        hpText=Label(hudRoot.transform,"HP 100",new Vector2(.02f,.82f),new Vector2(.22f,.90f),28,new Color(.3f,1f,.5f),TextAnchor.MiddleLeft);
        waveText=Label(hudRoot.transform,"WAVE 1",new Vector2(.43f,.90f),new Vector2(.60f,.99f),28,Color.yellow,TextAnchor.MiddleCenter);
        zoneText=Label(hudRoot.transform,"ZONE 31m",new Vector2(.62f,.90f),new Vector2(.80f,.99f),24,new Color(.3f,.85f,1f),TextAnchor.MiddleCenter);
        ammoText=Label(hudRoot.transform,"30 / 90",new Vector2(.82f,.90f),new Vector2(.98f,.99f),28,Color.white,TextAnchor.MiddleRight);
        toastText=Label(hudRoot.transform,"",new Vector2(.25f,.75f),new Vector2(.75f,.86f),34,Color.yellow,TextAnchor.MiddleCenter);
        GameObject pad=Button(hudRoot.transform,"MOVE",new Vector2(.04f,.08f),new Vector2(.23f,.39f),new Color(.12f,.18f,.22f,.55f),null);
        pad.AddComponent<MoveJoystick2D>().game=this;
        GameObject fire=Button(hudRoot.transform,"FIRE",new Vector2(.86f,.25f),new Vector2(.98f,.48f),new Color(.85f,.12f,.08f,.88f),null);
        fire.AddComponent<FireButton2D>().game=this;
        Button(hudRoot.transform,"RELOAD",new Vector2(.75f,.10f),new Vector2(.87f,.22f),new Color(.15f,.32f,.48f,.9f),Reload);
        Button(hudRoot.transform,"MEDKIT",new Vector2(.89f,.08f),new Vector2(.99f,.20f),new Color(.08f,.55f,.28f,.9f),UseMedkit);
        Button(hudRoot.transform,"PAUSE",new Vector2(.90f,.82f),new Vector2(.99f,.90f),new Color(.15f,.18f,.22f,.9f),PauseGame);
    }

    Text Label(Transform parent,string value,Vector2 min,Vector2 max,int size,Color color,TextAnchor anchor)
    {
        GameObject go=new GameObject("Text",typeof(RectTransform),typeof(Text));
        go.transform.SetParent(parent,false);
        RectTransform r=go.GetComponent<RectTransform>(); r.anchorMin=min;r.anchorMax=max;r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;
        Text t=go.GetComponent<Text>();t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.text=value;t.fontSize=size;t.color=color;t.fontStyle=FontStyle.Bold;t.alignment=anchor;t.resizeTextForBestFit=true;t.raycastTarget=false;
        return t;
    }

    GameObject Panel(string name,Color color,Vector2 min,Vector2 max)
    {
        GameObject go=new GameObject(name,typeof(RectTransform),typeof(Image));go.transform.SetParent(canvas.transform,false);
        RectTransform r=go.GetComponent<RectTransform>();r.anchorMin=min;r.anchorMax=max;r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;
        go.GetComponent<Image>().color=color;return go;
    }

    GameObject Button(Transform parent,string label,Vector2 min,Vector2 max,Color color,UnityEngine.Events.UnityAction action)
    {
        GameObject go=new GameObject(label,typeof(RectTransform),typeof(Image),typeof(Button));
        go.transform.SetParent(parent,false);RectTransform r=go.GetComponent<RectTransform>();r.anchorMin=min;r.anchorMax=max;r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;
        go.GetComponent<Image>().color=color;
        GameObject tx=new GameObject("Label",typeof(RectTransform),typeof(Text));tx.transform.SetParent(go.transform,false);
        RectTransform tr=tx.GetComponent<RectTransform>();tr.anchorMin=Vector2.zero;tr.anchorMax=Vector2.one;tr.offsetMin=Vector2.zero;tr.offsetMax=Vector2.zero;
        Text t=tx.GetComponent<Text>();t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.text=label;t.fontSize=26;t.fontStyle=FontStyle.Bold;t.color=Color.white;t.alignment=TextAnchor.MiddleCenter;t.raycastTarget=false;
        if(action!=null)go.GetComponent<Button>().onClick.AddListener(action);
        return go;
    }

    void SpawnWave()
    {
        int count=5+wave*2;
        for(int i=0;i<count;i++)
        {
            float a=(i/(float)count)*Mathf.PI*2;
            Vector2 p=new Vector2(Mathf.Cos(a),Mathf.Sin(a))*Random.Range(18f,27f);
            GameObject go=MakeWorld("Enemy",p,new Vector2(1.0f,1.0f),new Color(.88f,.18f,.15f),circleSprite,7);
            CircleCollider2D hitbox=go.AddComponent<CircleCollider2D>();hitbox.radius=.52f;hitbox.isTrigger=true;
            Enemy2D e=go.AddComponent<Enemy2D>();e.game=this;e.hp=50+wave*8;enemies.Add(e);
        }
        waveText.text="WAVE "+wave;
    }

    void Update()
    {
        if(!playing||ended)return;
        if(player==null)return;
#if UNITY_EDITOR || UNITY_STANDALONE
        Vector2 keyboard=new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical"));
        moveInput=Vector2.ClampMagnitude(keyboard,1f);
#endif
        player.position+=(Vector3)(moveInput*5.2f*Time.deltaTime);
        player.position=new Vector3(Mathf.Clamp(player.position.x,-31,31),Mathf.Clamp(player.position.y,-31,31),0);
        cam.transform.position=Vector3.Lerp(cam.transform.position,new Vector3(player.position.x,player.position.y,-10),8*Time.deltaTime);
        if(firing || Input.GetKey(KeyCode.Space)) Shoot();
        fireTimer=Mathf.Max(0,fireTimer-Time.deltaTime);
        zoneTimer+=Time.deltaTime;
        if(zoneTimer>35f)zoneRadius=Mathf.Max(7f,zoneRadius-0.035f*Time.deltaTime);
        if(Vector2.Distance(player.position,Vector2.zero)>zoneRadius)DamagePlayer(7f*Time.deltaTime);
        for(int i=bullets.Count-1;i>=0;i--)if(bullets[i]==null)bullets.RemoveAt(i);
        for(int i=loot.Count-1;i>=0;i--)if(loot[i]==null)loot.RemoveAt(i);
        if(toastTimer>0){toastTimer-=Time.deltaTime;if(toastTimer<=0&&toastText!=null)toastText.text="";}
        UpdateHud();
        if(playerHp<=0){EndGame(false);return;}
        if(enemies.Count==0)
        {
            wave++;
            if(wave>5)EndGame(true);
            else {SpawnWave();ShowToast("WAVE "+wave+" — MORE ENEMIES!");}
        }
    }

    void Shoot()
    {
        if(fireTimer>0)return;
        fireTimer=.22f;
        if(magazine<=0){ShowToast("RELOAD!");return;}
        Enemy2D target=null;float best=999f;
        foreach(Enemy2D e in enemies)if(e!=null&&e.hp>0){float d=Vector2.Distance(player.position,e.transform.position);if(d<best){best=d;target=e;}}
        if(target==null)return;
        magazine--;
        Vector2 dir=((Vector2)target.transform.position-(Vector2)player.position).normalized;
        GameObject go=MakeWorld("Bullet",player.position+(Vector3)(dir*.8f),new Vector2(.24f,.24f),new Color(1f,.83f,.2f),circleSprite,12);
        Bullet2D b=go.AddComponent<Bullet2D>();b.game=this;b.direction=dir;bullets.Add(b);
    }

    public void HitEnemy(Enemy2D enemy,float damage)
    {
        if(enemy==null||enemy.hp<=0)return;
        enemy.hp-=damage;
        if(enemy.hp<=0)
        {
            Vector2 p=enemy.transform.position;enemies.Remove(enemy);Destroy(enemy.gameObject);kills++;
            SpawnLoot(p);
            ShowToast("ENEMY DOWN!");
        }
    }

    void SpawnLoot(Vector2 p)
    {
        bool med=Random.value<.3f;
        GameObject go=MakeWorld(med?"MEDKIT":"AMMO",p,new Vector2(.7f,.7f),med?new Color(.15f,1f,.4f):new Color(1f,.75f,.1f),squareSprite,6);
        Loot2D l=go.AddComponent<Loot2D>();l.game=this;l.medkit=med;loot.Add(l);
    }

    public void Collect(Loot2D item)
    {
        if(item==null)return;
        if(item.medkit)medkits=Mathf.Min(5,medkits+1);else ammo+=20;
        loot.Remove(item);Destroy(item.gameObject);ShowToast(item.medkit?"MEDKIT +1":"AMMO +20");
    }

    public void DamagePlayer(float damage){playerHp=Mathf.Max(0,playerHp-damage);}
    void Reload(){if(magazine<MaxMagazine&&ammo>0){int take=Mathf.Min(MaxMagazine-magazine,ammo);magazine+=take;ammo-=take;ShowToast("RELOADED");}}
    void UseMedkit(){if(medkits>0&&playerHp<100){medkits--;playerHp=Mathf.Min(100,playerHp+40);ShowToast("HP +40");}else ShowToast("NO MEDKIT");}
    void PauseGame(){if(!playing||ended)return;Time.timeScale=0;GameObject p=Panel("Paused",new Color(.01f,.03f,.06f,.94f),Vector2.zero,Vector2.one);Label(p.transform,"PAUSED",new Vector2(.2f,.58f),new Vector2(.8f,.75f),70,Color.white,TextAnchor.MiddleCenter);Button(p.transform,"RESUME",new Vector2(.36f,.35f),new Vector2(.64f,.49f),new Color(.1f,.55f,.28f),()=>{Time.timeScale=1;Destroy(p);});Button(p.transform,"QUIT",new Vector2(.36f,.17f),new Vector2(.64f,.31f),new Color(.7f,.18f,.12f),()=>{Time.timeScale=1;Destroy(p);EndGame(false);});}
    void ShowToast(string s){if(toastText!=null)toastText.text=s;toastTimer=2.0f;}
    void UpdateHud(){if(statusText!=null)statusText.text="KILLS  "+kills+"     ENEMIES  "+enemies.Count;if(hpText!=null)hpText.text="HP  "+Mathf.CeilToInt(playerHp)+"   MED "+medkits;if(ammoText!=null)ammoText.text=magazine+" / "+ammo;if(zoneText!=null)zoneText.text="ZONE "+zoneRadius.ToString("0")+"m";}

    void EndGame(bool win)
    {
        if(ended)return;ended=true;playing=false;firing=false;
        if(hudRoot!=null)Destroy(hudRoot);
        endRoot=Panel("Result",new Color(.015f,.035f,.06f,.96f),Vector2.zero,Vector2.one);
        Label(endRoot.transform,win?"BOOYAH!":"GAME OVER",new Vector2(.15f,.55f),new Vector2(.85f,.75f),90,win?Color.yellow:new Color(1f,.25f,.2f),TextAnchor.MiddleCenter);
        Label(endRoot.transform,"KILLS  "+kills+"     WAVE  "+wave,new Vector2(.2f,.43f),new Vector2(.8f,.54f),34,Color.white,TextAnchor.MiddleCenter);
        Button(endRoot.transform,"PLAY AGAIN",new Vector2(.34f,.23f),new Vector2(.66f,.37f),new Color(.95f,.55f,.05f),StartGame);
        Button(endRoot.transform,"MAIN MENU",new Vector2(.34f,.08f),new Vector2(.66f,.21f),new Color(.12f,.25f,.38f),()=>{if(endRoot!=null)Destroy(endRoot);ShowMenu();});
        Time.timeScale=1;
    }

    public void SetMove(Vector2 v){moveInput=Vector2.ClampMagnitude(v,1);}
    public void SetFire(bool v){firing=v;}
    public float ZoneRadius{get{return zoneRadius;}}
}

public class Enemy2D : MonoBehaviour
{
    public BattleSurvival2D game; public float hp=50; float attack;
    void Update()
    {
        if(game==null||game.transform==null)return;
        GameObject p=GameObject.Find("Player");if(p==null)return;
        Vector2 d=(Vector2)p.transform.position-(Vector2)transform.position;float dist=d.magnitude;
        if(dist>1.2f)transform.position+=(Vector3)(d.normalized*(1.5f+Mathf.Min(.8f,hp*.002f))*Time.deltaTime);
        else if(Time.time>attack){attack=Time.time+1.0f;game.DamagePlayer(7f);}
        if(dist<.8f){transform.localScale=Vector3.one*1.15f;}else transform.localScale=Vector3.one;
    }
}

public class Bullet2D : MonoBehaviour
{
    public BattleSurvival2D game; public Vector2 direction; float life=2.5f;
    void Update()
    {
        transform.position+=(Vector3)(direction*17f*Time.deltaTime);life-=Time.deltaTime;
        Collider2D[] hits=Physics2D.OverlapCircleAll(transform.position,.3f);
        foreach(Collider2D hit in hits){Enemy2D e=hit.GetComponent<Enemy2D>();if(e!=null){game.HitEnemy(e,26);Destroy(gameObject);return;}}
        if(life<=0)Destroy(gameObject);
    }
    void OnTriggerEnter2D(Collider2D other){Enemy2D e=other.GetComponent<Enemy2D>();if(e!=null){game.HitEnemy(e,26);Destroy(gameObject);}}
}

public class Loot2D : MonoBehaviour
{
    public BattleSurvival2D game;public bool medkit;
    void Update(){GameObject p=GameObject.Find("Player");if(p!=null&&Vector2.Distance(p.transform.position,transform.position)<1.1f)game.Collect(this);transform.Rotate(0,0,65*Time.deltaTime);}
}

public class SafeRing2D : MonoBehaviour
{
    public BattleSurvival2D owner;LineRenderer line;
    void Start(){line=GetComponent<LineRenderer>();}
    void Update(){if(owner==null||line==null)return;float r=owner.ZoneRadius;for(int i=0;i<line.positionCount;i++){float a=i*Mathf.PI*2/line.positionCount;line.SetPosition(i,new Vector3(Mathf.Cos(a)*r,Mathf.Sin(a)*r,0));}}
}

public class MoveJoystick2D : MonoBehaviour,IBeginDragHandler,IDragHandler,IEndDragHandler,IPointerDownHandler
{
    public BattleSurvival2D game;Vector2 origin;
    public void OnPointerDown(PointerEventData e){origin=e.position;Apply(e.position);}
    public void OnBeginDrag(PointerEventData e){origin=e.position;Apply(e.position);}
    public void OnDrag(PointerEventData e){Apply(e.position);}
    public void OnEndDrag(PointerEventData e){game.SetMove(Vector2.zero);}
    void Apply(Vector2 p){Vector2 delta=(p-origin)/105f;game.SetMove(Vector2.ClampMagnitude(delta,1));}
}

public class FireButton2D : MonoBehaviour,IPointerDownHandler,IPointerUpHandler
{
    public BattleSurvival2D game;
    public void OnPointerDown(PointerEventData e){game.SetFire(true);}
    public void OnPointerUp(PointerEventData e){game.SetFire(false);}
}
