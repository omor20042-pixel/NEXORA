using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class RuntimeMatch : MonoBehaviour
{
    static RuntimeMatch instance;
    Transform player;
    Camera gameCamera;
    WeaponController weapon;
    PlayerHealth playerHealth;
    Text infoText;
    Text ammoText;
    TrainingTarget[] targets;
    float hudTimer;

    public static void BeginTraining()
    {
        if (instance == null) instance = FindObjectOfType<RuntimeMatch>();
        if (instance != null) instance.BuildTrainingRange();
    }

    void Awake() { instance = this; }

    void BuildTrainingRange()
    {
        if (player != null) return;
        MobileControls.Build();
        BuildEnvironment();
        BuildPlayer();
        BuildTargets();
        BuildHud();
        Debug.Log("NEXORA Offline Shooting Training initialized.");
    }

    void BuildEnvironment()
    {
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(.55f,.66f,.72f);
        RenderSettings.fogDensity = .0018f;
        GameObject sun = new GameObject("Training Sun");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.25f;
        sun.transform.rotation = Quaternion.Euler(48,-30,0);
        Make(PrimitiveType.Plane,"Training Ground",new Vector3(0,-.12f,0),new Vector3(12,1,12),new Color(.22f,.36f,.20f));
        Color concrete = new Color(.38f,.40f,.40f);
        Make(PrimitiveType.Cube,"North Boundary",new Vector3(0,1,49),new Vector3(100,2,1),concrete);
        Make(PrimitiveType.Cube,"South Boundary",new Vector3(0,1,-49),new Vector3(100,2,1),concrete);
        Make(PrimitiveType.Cube,"East Boundary",new Vector3(49,1,0),new Vector3(1,2,100),concrete);
        Make(PrimitiveType.Cube,"West Boundary",new Vector3(-49,1,0),new Vector3(1,2,100),concrete);
        // Training buildings and solid cover blocks.
        for(int i=0;i<4;i++)
        {
            float x=-27+i*18;
            Make(PrimitiveType.Cube,"Training House",new Vector3(x,1.6f,19),new Vector3(10,3.2f,8),new Color(.57f,.49f,.36f));
            Make(PrimitiveType.Cube,"House Roof",new Vector3(x,3.35f,19),new Vector3(10.5f,.35f,8.5f),new Color(.18f,.20f,.22f));
            Make(PrimitiveType.Cube,"Cover Wall",new Vector3(x,1.1f,5),new Vector3(7,2.2f,1),new Color(.32f,.34f,.36f));
        }
        for(int i=0;i<12;i++)
        {
            float x=(i%4)*13f-19.5f;
            float z= -27f+(i/4)*7f;
            Make(PrimitiveType.Cube,"Practice Barricade",new Vector3(x,.8f,z),new Vector3(3.5f,1.6f,1.2f),new Color(.42f,.29f,.16f));
        }
        for(int i=0;i<14;i++)
        {
            float x=Mathf.Sin(i*2.2f)*42f, z=Mathf.Cos(i*1.8f)*42f;
            Make(PrimitiveType.Cylinder,"Tree Trunk",new Vector3(x,1,z),new Vector3(.35f,2,.35f),new Color(.28f,.16f,.08f));
            Make(PrimitiveType.Sphere,"Tree Leaves",new Vector3(x,3,z),new Vector3(2.5f,3,2.5f),new Color(.08f,.27f,.10f));
        }
    }

    GameObject Make(PrimitiveType type,string name,Vector3 pos,Vector3 scale,Color color)
    {
        GameObject o=GameObject.CreatePrimitive(type);
        o.name=name; o.transform.position=pos; o.transform.localScale=scale;
        o.GetComponent<Renderer>().material.color=color;
        return o;
    }

    void BuildPlayer()
    {
        GameObject hero=new GameObject("NEXORA Training Soldier");
        hero.transform.position=new Vector3(0,.1f,-12);
        CharacterController cc=hero.AddComponent<CharacterController>();
        cc.height=2f; cc.radius=.38f; cc.center=Vector3.up;
        hero.AddComponent<ThirdPersonMover>();
        playerHealth=hero.AddComponent<PlayerHealth>();
        weapon=hero.AddComponent<WeaponController>();
        player=hero.transform;
        CreateSoldierModel(player);
        GameObject cam=new GameObject("Main Camera");
        cam.tag="MainCamera";
        gameCamera=cam.AddComponent<Camera>();
        gameCamera.fieldOfView=65;
        weapon.aimCamera=gameCamera;
        NEXORACamera follow=cam.AddComponent<NEXORACamera>();
        follow.target=player;
    }

    void CreateSoldierModel(Transform p)
    {
        Color dark=new Color(.035f,.07f,.10f), vest=new Color(.12f,.24f,.29f), skin=new Color(.62f,.39f,.27f);
        Part(p,PrimitiveType.Capsule,"Soldier Body",new Vector3(0,1.35f,0),new Vector3(.68f,.52f,.38f),vest);
        Part(p,PrimitiveType.Sphere,"Soldier Head",new Vector3(0,2.12f,0),new Vector3(.34f,.40f,.32f),skin);
        Part(p,PrimitiveType.Sphere,"Combat Helmet",new Vector3(0,2.34f,0),new Vector3(.40f,.22f,.37f),dark);
        Part(p,PrimitiveType.Cube,"Chest Armor",new Vector3(0,1.48f,.20f),new Vector3(.50f,.38f,.05f),dark);
        Part(p,PrimitiveType.Cube,"Backpack",new Vector3(0,1.42f,-.27f),new Vector3(.46f,.55f,.22f),dark);
        Part(p,PrimitiveType.Capsule,"Left Arm",new Vector3(-.40f,1.40f,.12f),new Vector3(.16f,.39f,.16f),vest);
        Part(p,PrimitiveType.Capsule,"Right Arm",new Vector3(.40f,1.40f,.22f),new Vector3(.16f,.39f,.16f),vest);
        Part(p,PrimitiveType.Capsule,"Left Leg",new Vector3(-.17f,.53f,0),new Vector3(.19f,.43f,.20f),dark);
        Part(p,PrimitiveType.Capsule,"Right Leg",new Vector3(.17f,.53f,0),new Vector3(.19f,.43f,.20f),dark);
        Part(p,PrimitiveType.Cube,"Rifle",new Vector3(.25f,1.25f,.48f),new Vector3(.12f,.12f,.75f),new Color(.025f,.03f,.035f));
        Part(p,PrimitiveType.Cylinder,"Rifle Barrel",new Vector3(.25f,1.25f,.90f),new Vector3(.035f,.25f,.035f),dark).transform.localRotation=Quaternion.Euler(90,0,0);
    }

    GameObject Part(Transform p,PrimitiveType type,string name,Vector3 pos,Vector3 scale,Color color)
    {
        GameObject o=Make(type,name,p.TransformPoint(pos),scale,color);
        o.transform.SetParent(p,true);
        Collider c=o.GetComponent<Collider>();
        if(c!=null) Destroy(c);
        return o;
    }

    void BuildTargets()
    {
        Vector3[] spots={new Vector3(-16,0,12),new Vector3(-8,0,28),new Vector3(0,0,36),new Vector3(8,0,28),new Vector3(16,0,12),new Vector3(0,0,45)};
        targets=new TrainingTarget[spots.Length];
        for(int i=0;i<spots.Length;i++)
        {
            GameObject root=new GameObject("Practice Target "+(i+1));
            root.transform.position=spots[i];
            CapsuleCollider col=root.AddComponent<CapsuleCollider>();
            col.height=2f; col.radius=.42f; col.center=Vector3.up;
            PlayerHealth hp=root.AddComponent<PlayerHealth>();
            hp.maxHealth=100; hp.health=100;
            TrainingTarget target=root.AddComponent<TrainingTarget>();
            target.health=hp;
            target.label="TARGET "+(i+1);
            GameObject torso=Make(PrimitiveType.Capsule,"Target Body",root.transform.position+Vector3.up*1.05f,new Vector3(.65f,.52f,.35f),new Color(.78f,.12f,.08f));
            torso.transform.SetParent(root.transform,true); Destroy(torso.GetComponent<Collider>());
            GameObject head=Make(PrimitiveType.Sphere,"Target Head",root.transform.position+Vector3.up*2.0f,new Vector3(.34f,.34f,.34f),new Color(.95f,.68f,.35f));
            head.transform.SetParent(root.transform,true); Destroy(head.GetComponent<Collider>());
            targets[i]=target;
        }
    }

    void BuildHud()
    {
        GameObject go=new GameObject("Training HUD",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        Canvas canvas=go.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler=go.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution=new Vector2(1920,1080);
        if(FindObjectOfType<EventSystem>()==null) new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
        infoText=HudText(canvas.transform,"NEXORA  |  OFFLINE SHOOTING TRAINING",new Vector2(.02f,.91f),new Vector2(.65f,.99f),28,Color.white);
        ammoText=HudText(canvas.transform,"AMMO 30 / 120",new Vector2(.77f,.91f),new Vector2(.98f,.99f),28,Color.white);
        HudText(canvas.transform,"AIM  •  FIRE  •  SCOPE  •  RELOAD",new Vector2(.32f,.02f),new Vector2(.68f,.09f),22,Color.white);
        HudText(canvas.transform,"+",new Vector2(.485f,.485f),new Vector2(.515f,.535f),42,Color.white);
    }

    Text HudText(Transform parent,string value,Vector2 min,Vector2 max,int size,Color color)
    {
        GameObject o=new GameObject("HUD Text",typeof(RectTransform),typeof(Text)); o.transform.SetParent(parent,false);
        RectTransform r=o.GetComponent<RectTransform>(); r.anchorMin=min;r.anchorMax=max;r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;
        Text t=o.GetComponent<Text>();t.text=value;t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");if(t.font==null)t.font=Resources.GetBuiltinResource<Font>("Arial.ttf");t.raycastTarget=false;t.fontSize=size;t.color=color;t.alignment=TextAnchor.MiddleCenter;t.fontStyle=FontStyle.Bold;
        return t;
    }

    void Update()
    {
        if(player==null)return;
        hudTimer+=Time.deltaTime;
        if(hudTimer<.12f)return;
        hudTimer=0;
        int hits=0;
        if(targets!=null) foreach(TrainingTarget t in targets) if(t!=null && t.health!=null && t.health.health<=0) hits++;
        if(infoText) infoText.text="NEXORA  |  TRAINING  |  TARGETS HIT: "+hits+"/"+(targets==null?0:targets.Length)+"  |  HP: "+Mathf.CeilToInt(playerHealth.health);
        if(ammoText && weapon) ammoText.text="AMMO "+weapon.AmmoInMagazine+" / "+weapon.ReserveAmmo;
    }
}

public class TrainingTarget : MonoBehaviour
{
    public PlayerHealth health;
    public string label;
    float respawnAt;
    bool waitingToRespawn;

    void Update()
    {
        if (health == null) return;
        Collider hitbox = GetComponent<Collider>();
        if (health.IsDead && !waitingToRespawn)
        {
            waitingToRespawn = true;
            respawnAt = Time.time + 3f;
            if (hitbox != null) hitbox.enabled = false;
            transform.localScale = Vector3.one * 0.82f;
        }
        if (waitingToRespawn && Time.time >= respawnAt)
        {
            health.health = health.maxHealth;
            transform.localScale = Vector3.one;
            if (hitbox != null) hitbox.enabled = true;
            waitingToRespawn = false;
        }
    }
}

// Third-person follow camera used by the offline training scene.
public class NEXORACamera : MonoBehaviour
{
    public Transform target;
    public float distance = 5.2f;
    public float height = 2.15f;
    public float sensitivity = 2.2f;
    public float minPitch = -18f;
    public float maxPitch = 58f;

    float yaw;
    float pitch = 12f;

    void Start()
    {
        if (target != null)
        {
            yaw = target.eulerAngles.y;
            pitch = 12f;
            ApplyCameraPosition();
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector2 look = MobileControls.ConsumeLook();
#if UNITY_EDITOR || UNITY_STANDALONE
        look += new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 4f;
#endif
        yaw += look.x * sensitivity * 0.035f;
        pitch = Mathf.Clamp(pitch - look.y * sensitivity * 0.12f, minPitch, maxPitch);
        ApplyCameraPosition();
    }

    void ApplyCameraPosition()
    {
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focus = target.position + Vector3.up * height;
        transform.position = focus - rotation * Vector3.forward * distance;
        transform.rotation = rotation;
    }
}
