using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class RuntimeMatch : MonoBehaviour
{
    static RuntimeMatch instance;
    bool running;
    bool won;
    Transform player;
    Camera gameCamera;
    Text statusText;
    Text healthText;
    PlayerHealth[] targets;

    public static void BeginTraining()
    {
        if (instance == null)
            instance = FindObjectOfType<RuntimeMatch>();
        if (instance != null)
            instance.StartTraining();
    }

    void Awake() { instance = this; }

    void Start()
    {
        if (instance == null) instance = this;
    }

    void StartTraining()
    {
        if (running) return;
        running = true;
        // Remove lobby-only objects and camera before creating the match.
        foreach (GameObject root in gameObject.scene.GetRootGameObjects())
            if (root != gameObject) Destroy(root);
        MobileControls.Build();
        BuildArena();
        BuildPlayer();
        BuildTargets();
        BuildHud();
        Debug.Log("NEXORA Training match started.");
    }

    void BuildArena()
    {
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.55f, 0.68f, 0.78f);
        RenderSettings.fogDensity = 0.0025f;
        GameObject sun = new GameObject("Training Sun");
        Light sunlight = sun.AddComponent<Light>();
        sunlight.type = LightType.Directional;
        sunlight.intensity = 1.25f;
        sunlight.color = new Color(1f, 0.93f, 0.82f);
        sun.transform.rotation = Quaternion.Euler(48f, -30f, 0f);
        MakePrimitive(PrimitiveType.Plane, "Training Ground", new Vector3(0,-0.1f,0), new Vector3(12,1,12), new Color(0.20f,0.34f,0.19f));
        MakePrimitive(PrimitiveType.Cube, "North Wall", new Vector3(0,1,48), new Vector3(100,2,1), new Color(0.28f,0.31f,0.34f));
        MakePrimitive(PrimitiveType.Cube, "South Wall", new Vector3(0,1,-48), new Vector3(100,2,1), new Color(0.28f,0.31f,0.34f));
        MakePrimitive(PrimitiveType.Cube, "East Wall", new Vector3(48,1,0), new Vector3(1,2,100), new Color(0.28f,0.31f,0.34f));
        MakePrimitive(PrimitiveType.Cube, "West Wall", new Vector3(-48,1,0), new Vector3(1,2,100), new Color(0.28f,0.31f,0.34f));
        for (int i=0;i<8;i++)
        {
            float x = (i%4)*17f-25f;
            float z = (i/4)*25f+8f;
            MakePrimitive(PrimitiveType.Cube,"Training Building",new Vector3(x,1.5f,z),new Vector3(8,3,7),new Color(0.42f,0.38f,0.29f));
            MakePrimitive(PrimitiveType.Cube,"Building Roof",new Vector3(x,3.15f,z),new Vector3(8.5f,0.3f,7.5f),new Color(0.16f,0.18f,0.20f));
        }
        for(int i=0;i<18;i++)
        {
            float x=Mathf.Sin(i*2.4f)*38f;
            float z=Mathf.Cos(i*1.7f)*38f;
            MakePrimitive(PrimitiveType.Cylinder,"Tree Trunk",new Vector3(x,1,z),new Vector3(.45f,2,.45f),new Color(.28f,.16f,.08f));
            MakePrimitive(PrimitiveType.Sphere,"Tree Crown",new Vector3(x,3.2f,z),new Vector3(3,3,3),new Color(.08f,.28f,.11f));
        }
    }

    void BuildPlayer()
    {
        GameObject hero = new GameObject("NEXORA Player");
        hero.transform.position = new Vector3(0,0.1f,-8);
        CharacterController controller = hero.AddComponent<CharacterController>();
        controller.center = Vector3.up;
        hero.AddComponent<ThirdPersonMover>();
        hero.AddComponent<PlayerHealth>();
        WeaponController weapon = hero.AddComponent<WeaponController>();
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = "Player Visual";
        body.transform.SetParent(hero.transform,false);
        body.transform.localPosition = new Vector3(0,1,0);
        body.transform.localScale = new Vector3(.75f,1f,.75f);
        Destroy(body.GetComponent<Collider>());
        body.GetComponent<Renderer>().material.color = new Color(.04f,.12f,.22f);
        player = hero.transform;

        GameObject camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        gameCamera = camObj.AddComponent<Camera>();
        gameCamera.fieldOfView = 65;
        weapon.aimCamera = gameCamera;
        NEXORACamera follow = camObj.AddComponent<NEXORACamera>();
        follow.target = player;
    }

    void BuildTargets()
    {
        targets = new PlayerHealth[5];
        Vector3[] positions = {
            new Vector3(-12,0,12), new Vector3(12,0,18),
            new Vector3(-24,0,30), new Vector3(24,0,34),
            new Vector3(0,0,40)
        };
        for(int i=0;i<positions.Length;i++)
        {
            GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            enemy.name = "Training Enemy " + (i+1);
            enemy.transform.position = positions[i] + Vector3.up;
            enemy.transform.localScale = new Vector3(.9f,1.1f,.9f);
            enemy.GetComponent<Renderer>().material.color = new Color(.55f,.08f,.06f);
            targets[i] = enemy.AddComponent<PlayerHealth>();
            targets[i].maxHealth = 100;
            targets[i].health = 100;
            BotTrainingAI bot = enemy.AddComponent<BotTrainingAI>();
            bot.target = player;
            bot.health = targets[i];
        }
    }

    void BuildHud()
    {
        GameObject canvasObject = new GameObject("NEXORA Match HUD",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        Canvas canvas=canvasObject.GetComponent<Canvas>();
        canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler=canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1920,1080);
        if(FindObjectOfType<EventSystem>()==null)
            new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
        statusText=MakeHudText(canvas.transform,"NEXORA TRAINING  |  ENEMIES: 5",new Vector2(.02f,.91f),new Vector2(.58f,.99f),30,Color.white);
        healthText=MakeHudText(canvas.transform,"HP: 100",new Vector2(.02f,.84f),new Vector2(.25f,.91f),26,new Color(0.4f,1f,0.5f));
        MakeHudText(canvas.transform,"MOVE: left pad   AIM: right pad   FIRE: red button",new Vector2(.02f,.02f),new Vector2(.60f,.09f),20,Color.white);
        MakeHudText(canvas.transform,"+",new Vector2(.485f,.485f),new Vector2(.515f,.535f),42,Color.white);
    }

    Text MakeHudText(Transform parent,string value,Vector2 min,Vector2 max,int size,Color color)
    {
        GameObject go=new GameObject("HUD Text",typeof(RectTransform),typeof(Text));
        go.transform.SetParent(parent,false);
        RectTransform r=go.GetComponent<RectTransform>();
        r.anchorMin=min;r.anchorMax=max;r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;
        Text t=go.GetComponent<Text>();
        t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.text=value;t.fontSize=size;t.fontStyle=FontStyle.Bold;t.color=color;
        t.alignment=TextAnchor.MiddleLeft;t.resizeTextForBestFit=true;
        return t;
    }

    GameObject MakePrimitive(PrimitiveType type,string name,Vector3 pos,Vector3 scale,Color color)
    {
        GameObject go=GameObject.CreatePrimitive(type);
        go.name=name;go.transform.position=pos;go.transform.localScale=scale;
        go.GetComponent<Renderer>().material.color=color;
        return go;
    }

    void Update()
    {
        if(!running || won || targets==null) return;
        int alive=0;
        foreach(PlayerHealth target in targets)
            if(target!=null && target.health>0) alive++;
        if(statusText!=null) statusText.text="NEXORA TRAINING  |  ENEMIES: "+alive+" / "+targets.Length;
        PlayerHealth playerHealth = player != null ? player.GetComponent<PlayerHealth>() : null;
        if (playerHealth != null && healthText != null) healthText.text = "HP: " + Mathf.CeilToInt(playerHealth.health);
        if (playerHealth != null && playerHealth.health <= 0)
        {
            won = true;
            statusText.text = "ELIMINATED";
            return;
        }
        if(alive==0)
        {
            won=true;
            statusText.text="BOOYAH!  TRAINING CLEARED";
            Debug.Log("NEXORA BOOYAH - training targets eliminated.");
        }
    }
}

public class NEXORACamera : MonoBehaviour
{
    public Transform target;
    float yaw;
    float pitch=12f;
    void LateUpdate()
    {
        if(target==null) return;
        Vector2 look=MobileControls.ConsumeLook();
#if UNITY_EDITOR || UNITY_STANDALONE
        look+=new Vector2(Input.GetAxis("Mouse X"),Input.GetAxis("Mouse Y"))*.5f;
#endif
        yaw+=look.x*2.2f;
        pitch=Mathf.Clamp(pitch-look.y*1.8f,-5f,55f);
        Quaternion rotation=Quaternion.Euler(pitch,yaw,0);
        Vector3 desired=target.position+Vector3.up*2.1f-rotation*Vector3.forward*5.5f;
        transform.position=Vector3.Lerp(transform.position,desired,12f*Time.deltaTime);
        transform.rotation=rotation;
    }
}


public class BotTrainingAI : MonoBehaviour
{
    public Transform target;
    public PlayerHealth health;
    public float moveSpeed = 2.2f;
    public float attackRange = 8f;
    public float attackDamage = 5f;
    float nextAttack;

    void Update()
    {
        if (health == null || health.health <= 0 || target == null) return;
        PlayerHealth playerHealth = target.GetComponent<PlayerHealth>();
        if (playerHealth == null || playerHealth.health <= 0) return;
        Vector3 delta = target.position - transform.position;
        delta.y = 0;
        float distance = delta.magnitude;
        if (distance > attackRange)
        {
            Vector3 direction = delta.normalized;
            transform.position += direction * moveSpeed * Time.deltaTime;
            if (direction.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(direction);
        }
        else if (Time.time >= nextAttack)
        {
            nextAttack = Time.time + 1.1f;
            playerHealth.TakeDamage(attackDamage);
        }
    }
}
