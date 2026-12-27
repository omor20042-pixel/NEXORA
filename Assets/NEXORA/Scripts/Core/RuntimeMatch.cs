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
    Text ammoText;
    Text zoneText;
    PlayerHealth[] targets;
    NEXORASafeZone safeZone;
    WeaponController playerWeapon;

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
            if (root != gameObject && root.GetComponent<EventSystem>() == null) Destroy(root);
        MobileControls.Build();
        BuildArena();
        BuildPlayer();
        BuildTargets();
        BuildLootAndSafeZone();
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
        playerWeapon = weapon;
        CreatePlayerVisual(hero.transform);
        player = hero.transform;

        GameObject camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        gameCamera = camObj.AddComponent<Camera>();
        gameCamera.fieldOfView = 65;
        weapon.aimCamera = gameCamera;
        NEXORACamera follow = camObj.AddComponent<NEXORACamera>();
        follow.target = player;
    }

    GameObject VisualPart(Transform parent, PrimitiveType type, string name, Vector3 localPosition, Vector3 localScale, Color color)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        Renderer renderer = part.GetComponent<Renderer>();
        renderer.material.color = color;
        Collider collider = part.GetComponent<Collider>();
        if (collider != null) Destroy(collider);
        return part;
    }

    void CreatePlayerVisual(Transform parent)
    {
        Color uniform = new Color(0.035f, 0.075f, 0.12f);
        Color armor = new Color(0.10f, 0.22f, 0.29f);
        Color skin = new Color(0.68f, 0.43f, 0.29f);
        Color trim = new Color(0.95f, 0.58f, 0.08f);
        Color black = new Color(0.018f, 0.025f, 0.035f);

        VisualPart(parent, PrimitiveType.Capsule, "NEXORA Soldier Torso", new Vector3(0, 1.42f, 0), new Vector3(0.72f, 0.53f, 0.40f), armor);
        VisualPart(parent, PrimitiveType.Sphere, "NEXORA Soldier Head", new Vector3(0, 2.18f, 0), new Vector3(0.34f, 0.40f, 0.32f), skin);
        VisualPart(parent, PrimitiveType.Sphere, "NEXORA Soldier Helmet", new Vector3(0, 2.39f, -0.015f), new Vector3(0.39f, 0.22f, 0.36f), uniform);
        VisualPart(parent, PrimitiveType.Cube, "NEXORA Helmet Visor", new Vector3(0, 2.25f, 0.27f), new Vector3(0.43f, 0.075f, 0.055f), black);
        VisualPart(parent, PrimitiveType.Cube, "NEXORA Chest Plate", new Vector3(0, 1.52f, 0.205f), new Vector3(0.48f, 0.38f, 0.045f), uniform);
        VisualPart(parent, PrimitiveType.Cube, "NEXORA Chest Insignia", new Vector3(0.16f, 1.60f, 0.24f), new Vector3(0.10f, 0.12f, 0.025f), trim);
        VisualPart(parent, PrimitiveType.Cube, "NEXORA Belt", new Vector3(0, 1.02f, 0), new Vector3(0.57f, 0.14f, 0.38f), black);

        VisualPart(parent, PrimitiveType.Capsule, "NEXORA Left Leg", new Vector3(-0.18f, 0.57f, 0), new Vector3(0.22f, 0.48f, 0.23f), uniform);
        VisualPart(parent, PrimitiveType.Capsule, "NEXORA Right Leg", new Vector3(0.18f, 0.57f, 0), new Vector3(0.22f, 0.48f, 0.23f), uniform);
        VisualPart(parent, PrimitiveType.Cube, "NEXORA Left Boot", new Vector3(-0.18f, 0.12f, 0.08f), new Vector3(0.25f, 0.18f, 0.38f), black);
        VisualPart(parent, PrimitiveType.Cube, "NEXORA Right Boot", new Vector3(0.18f, 0.12f, 0.08f), new Vector3(0.25f, 0.18f, 0.38f), black);

        GameObject leftArm = VisualPart(parent, PrimitiveType.Capsule, "NEXORA Left Arm", new Vector3(-0.43f, 1.48f, 0.10f), new Vector3(0.17f, 0.42f, 0.18f), armor);
        leftArm.transform.localRotation = Quaternion.Euler(0, 0, -18);
        GameObject rightArm = VisualPart(parent, PrimitiveType.Capsule, "NEXORA Right Arm", new Vector3(0.43f, 1.48f, 0.20f), new Vector3(0.17f, 0.42f, 0.18f), armor);
        rightArm.transform.localRotation = Quaternion.Euler(0, 0, 18);
        VisualPart(parent, PrimitiveType.Sphere, "NEXORA Left Glove", new Vector3(-0.43f, 1.13f, 0.22f), new Vector3(0.15f, 0.13f, 0.15f), black);
        VisualPart(parent, PrimitiveType.Sphere, "NEXORA Right Glove", new Vector3(0.43f, 1.13f, 0.33f), new Vector3(0.15f, 0.13f, 0.15f), black);

        VisualPart(parent, PrimitiveType.Cube, "NEXORA Backpack", new Vector3(0, 1.48f, -0.28f), new Vector3(0.48f, 0.58f, 0.22f), uniform);
        VisualPart(parent, PrimitiveType.Cube, "NEXORA Rifle Body", new Vector3(0.28f, 1.30f, 0.48f), new Vector3(0.12f, 0.12f, 0.76f), black);
        VisualPart(parent, PrimitiveType.Cylinder, "NEXORA Rifle Barrel", new Vector3(0.28f, 1.30f, 0.91f), new Vector3(0.035f, 0.28f, 0.035f), black).transform.localRotation = Quaternion.Euler(90, 0, 0);
        VisualPart(parent, PrimitiveType.Cube, "NEXORA Rifle Stock", new Vector3(0.28f, 1.30f, 0.08f), new Vector3(0.15f, 0.16f, 0.22f), uniform);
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
            GameObject enemy = new GameObject("NEXORA Enemy Soldier " + (i+1));
            enemy.transform.position = positions[i];
            CapsuleCollider collider = enemy.AddComponent<CapsuleCollider>();
            collider.height = 2f;
            collider.radius = 0.42f;
            collider.center = Vector3.up;
            CreateEnemyVisual(enemy.transform);
            targets[i] = enemy.AddComponent<PlayerHealth>();
            targets[i].maxHealth = 100;
            targets[i].health = 100;
            BotTrainingAI bot = enemy.AddComponent<BotTrainingAI>();
            bot.target = player;
            bot.health = targets[i];
        }
    }

    void CreateEnemyVisual(Transform parent)
    {
        Color armor = new Color(0.24f, 0.055f, 0.045f);
        Color dark = new Color(0.045f, 0.035f, 0.04f);
        Color skin = new Color(0.48f, 0.29f, 0.20f);
        Color accent = new Color(0.92f, 0.22f, 0.08f);
        VisualPart(parent, PrimitiveType.Capsule, "Enemy Combat Vest", new Vector3(0, 1.42f, 0), new Vector3(0.70f, 0.52f, 0.40f), armor);
        VisualPart(parent, PrimitiveType.Sphere, "Enemy Head", new Vector3(0, 2.17f, 0), new Vector3(0.33f, 0.39f, 0.31f), skin);
        VisualPart(parent, PrimitiveType.Sphere, "Enemy Helmet", new Vector3(0, 2.38f, -0.01f), new Vector3(0.39f, 0.22f, 0.36f), dark);
        VisualPart(parent, PrimitiveType.Cube, "Enemy Face Visor", new Vector3(0, 2.24f, 0.26f), new Vector3(0.42f, 0.07f, 0.05f), accent);
        VisualPart(parent, PrimitiveType.Capsule, "Enemy Left Leg", new Vector3(-0.17f, 0.55f, 0), new Vector3(0.22f, 0.47f, 0.22f), dark);
        VisualPart(parent, PrimitiveType.Capsule, "Enemy Right Leg", new Vector3(0.17f, 0.55f, 0), new Vector3(0.22f, 0.47f, 0.22f), dark);
        GameObject leftArm = VisualPart(parent, PrimitiveType.Capsule, "Enemy Left Arm", new Vector3(-0.42f, 1.45f, 0.12f), new Vector3(0.16f, 0.40f, 0.17f), armor);
        leftArm.transform.localRotation = Quaternion.Euler(0, 0, -16);
        GameObject rightArm = VisualPart(parent, PrimitiveType.Capsule, "Enemy Right Arm", new Vector3(0.42f, 1.45f, 0.18f), new Vector3(0.16f, 0.40f, 0.17f), armor);
        rightArm.transform.localRotation = Quaternion.Euler(0, 0, 16);
        VisualPart(parent, PrimitiveType.Cube, "Enemy Backpack", new Vector3(0, 1.48f, -0.28f), new Vector3(0.46f, 0.54f, 0.20f), dark);
        VisualPart(parent, PrimitiveType.Cube, "Enemy Rifle", new Vector3(0.28f, 1.28f, 0.44f), new Vector3(0.12f, 0.12f, 0.74f), dark);
        VisualPart(parent, PrimitiveType.Cylinder, "Enemy Rifle Barrel", new Vector3(0.28f, 1.28f, 0.88f), new Vector3(0.035f, 0.25f, 0.035f), dark).transform.localRotation = Quaternion.Euler(90, 0, 0);
    }

    void BuildLootAndSafeZone()
    {
        GameObject zoneObject = new GameObject("NEXORA Safe Zone");
        safeZone = zoneObject.AddComponent<NEXORASafeZone>();
        safeZone.target = player;
        safeZone.startRadius = 44f;
        safeZone.endRadius = 10f;
        safeZone.shrinkDelay = 18f;
        safeZone.shrinkDuration = 180f;

        Vector3[] lootPositions = {
            new Vector3(-6f, 0.45f, 3f), new Vector3(7f, 0.45f, 7f),
            new Vector3(-17f, 0.45f, 20f), new Vector3(18f, 0.45f, 25f),
            new Vector3(0f, 0.45f, 32f), new Vector3(27f, 0.45f, -12f)
        };
        for (int i = 0; i < lootPositions.Length; i++)
        {
            bool medkit = (i % 2 == 0);
            GameObject pickup = GameObject.CreatePrimitive(medkit ? PrimitiveType.Cube : PrimitiveType.Sphere);
            pickup.name = medkit ? "NEXORA Medkit Pickup" : "NEXORA Ammo Pickup";
            pickup.transform.position = lootPositions[i];
            pickup.transform.localScale = medkit ? new Vector3(0.75f, 0.5f, 0.75f) : new Vector3(0.62f, 0.62f, 0.62f);
            pickup.GetComponent<Renderer>().material.color = medkit ? new Color(0.1f, 0.85f, 0.35f) : new Color(1f, 0.72f, 0.08f);
            Destroy(pickup.GetComponent<Collider>());
            NEXORALootPickup loot = pickup.AddComponent<NEXORALootPickup>();
            loot.player = player;
            loot.weapon = playerWeapon;
            loot.isMedkit = medkit;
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
        ammoText=MakeHudText(canvas.transform,"AMMO: 30 / 120",new Vector2(.78f,.91f),new Vector2(.98f,.99f),27,Color.white);
        zoneText=MakeHudText(canvas.transform,"SAFE ZONE: 44m",new Vector2(.40f,.91f),new Vector2(.72f,.99f),24,new Color(0.35f,0.85f,1f));
        MakeHudText(canvas.transform,"MOVE  |  AIM  |  FIRE  |  SCOPE  |  RELOAD  |  COLLECT MEDKITS & AMMO",new Vector2(.02f,.02f),new Vector2(.72f,.09f),19,Color.white);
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
        if (playerWeapon != null && ammoText != null)
            ammoText.text = "AMMO: " + playerWeapon.AmmoInMagazine + " / " + playerWeapon.ReserveAmmo + (playerWeapon.IsScoped ? "  [SCOPE]" : "");
        if (safeZone != null && zoneText != null)
            zoneText.text = "SAFE ZONE: " + Mathf.CeilToInt(safeZone.CurrentRadius) + "m";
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
