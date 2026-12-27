
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine.SceneManagement;
using System.IO;
using System.Linq;

[InitializeOnLoad]
public class NEXORAProjectBuilder : IPreprocessBuildWithReport
{
    const string ScenePath = "Assets/NEXORA/Scenes/TrainingArena.unity";

    static Font gameFont;
    public int callbackOrder => -1000;

    static NEXORAProjectBuilder()
    {
        EditorApplication.delayCall += () =>
        {
            if (!EditorApplication.isPlayingOrWillChangePlaymode)
                EnsureScene();
        };
    }

    public void OnPreprocessBuild(BuildReport report)
    {
        EnsureScene();
    }

    [MenuItem("NEXORA/Generate Offline Training Scene")]
    public static void EnsureScene()
    {
        PlayerSettings.productName = "NEXORA";
        PlayerSettings.companyName = "NEXORA Studio";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.nexora.battleroyale");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;

        Directory.CreateDirectory("Assets/NEXORA/Scenes");

        Scene scene = File.Exists(ScenePath)
            ? EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single)
            : EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Preserve existing scene objects. Only add the required bootstrap
        // components when they are missing, so repeated build callbacks do not
        // erase valid scene content or create duplicate EventSystems.
        GameObject[] roots = scene.GetRootGameObjects();
        bool hasBootstrap = roots.Any(root =>
            root.GetComponentInChildren<BattleSurvival2D>(true) != null);
        bool hasEventSystem = roots.Any(root =>
            root.GetComponentInChildren<EventSystem>(true) != null);

        RenderSettings.ambientLight = new Color(0.65f, 0.72f, 0.82f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.45f, 0.68f, 0.85f);
        RenderSettings.fogDensity = 0.003f;

        gameFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        if (!hasEventSystem)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        if (!hasBootstrap)
            new GameObject("NEXORA Offline Training Bootstrap").AddComponent<BattleSurvival2D>();

        var scenes = EditorBuildSettings.scenes.ToList();
        int index = scenes.FindIndex(s => s.path == ScenePath);
        var entry = new EditorBuildSettingsScene(ScenePath, true);

        if (index >= 0) scenes[index] = entry;
        else scenes.Add(entry);

        EditorBuildSettings.scenes = scenes.ToArray();
        EditorSceneManager.SaveScene(scene, ScenePath);

        Debug.Log("NEXORA Offline Training Scene prepared successfully.");
    }

    static Material MaterialColor(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Sprites/Default");

        Material mat = new Material(shader);
        mat.color = color;
        return mat;
    }

    static GameObject Part(
        string name, PrimitiveType type, Transform parent,
        Vector3 position, Vector3 scale, Color color)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = name;

        if (parent != null)
            obj.transform.SetParent(parent, false);

        obj.transform.localPosition = position;
        obj.transform.localScale = scale;

        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer != null)
            renderer.material = MaterialColor(color);

        Collider col = obj.GetComponent<Collider>();
        if (col != null)
            Object.DestroyImmediate(col);

        return obj;
    }

    static void CreateEnvironment()
    {
        Color ocean = new Color(0.025f, 0.32f, 0.53f);
        Color sand = new Color(0.69f, 0.59f, 0.39f);
        Color green = new Color(0.12f, 0.34f, 0.17f);
        Color building = new Color(0.62f, 0.53f, 0.39f);

        // Ocean
        Part("Tropical Ocean", PrimitiveType.Plane, null,
            new Vector3(0, -0.35f, 5),
            new Vector3(30, 1, 30), ocean);

        // Island ground
        Part("Island Ground", PrimitiveType.Plane, null,
            new Vector3(0, -0.05f, 0),
            new Vector3(11, 1, 7), sand);

        // Distant island hills
        Part("Island Hill Left", PrimitiveType.Sphere, null,
            new Vector3(-12, 1.5f, 17),
            new Vector3(13, 4, 8), green);

        Part("Island Hill Right", PrimitiveType.Sphere, null,
            new Vector3(13, 1.8f, 20),
            new Vector3(15, 5, 9), green);

        // Harbor buildings
        for (int i = 0; i < 5; i++)
        {
            float x = -10 + i * 5;

            Part("Harbor Building", PrimitiveType.Cube, null,
                new Vector3(x, 1.1f, 12 + (i % 2)),
                new Vector3(3.4f, 2.2f, 3),
                building);

            Part("Building Roof", PrimitiveType.Cube, null,
                new Vector3(x, 2.35f, 12 + (i % 2)),
                new Vector3(3.7f, 0.3f, 3.3f),
                new Color(0.25f, 0.23f, 0.20f));
        }

        // Small island rocks
        for (int i = 0; i < 8; i++)
        {
            float x = (i - 4) * 3.2f;
            Part("Island Rock", PrimitiveType.Sphere, null,
                new Vector3(x, 0.2f, 19 + (i % 3)),
                new Vector3(2.4f, 1.3f, 2),
                new Color(0.25f, 0.38f, 0.24f));
        }

        // Palm trees
        CreatePalm(-8, 0, 5);
        CreatePalm(8, 0, 7);
        CreatePalm(-13, 0, 13);
        CreatePalm(13, 0, 14);

        // Platform
        Part("Hero Platform", PrimitiveType.Cylinder, null,
            new Vector3(0, 0.02f, 0),
            new Vector3(2.5f, 0.12f, 2.5f),
            new Color(0.06f, 0.10f, 0.17f));

        Part("Platform Blue Ring", PrimitiveType.Cylinder, null,
            new Vector3(0, 0.10f, 0),
            new Vector3(2.25f, 0.035f, 2.25f),
            new Color(0.0f, 0.52f, 1f));
    }

    static void CreatePalm(float x, float y, float z)
    {
        Color trunk = new Color(0.35f, 0.20f, 0.09f);
        Color leaf = new Color(0.07f, 0.32f, 0.10f);

        Part("Palm Trunk", PrimitiveType.Cylinder, null,
            new Vector3(x, 2f, z),
            new Vector3(0.20f, 2f, 0.20f), trunk);

        for (int i = 0; i < 5; i++)
        {
            GameObject branch = Part("Palm Leaf",
                PrimitiveType.Cube, null,
                new Vector3(x, 4f, z),
                new Vector3(0.18f, 0.10f, 2.3f), leaf);

            branch.transform.rotation =
                Quaternion.Euler(0, i * 72, 25);
        }
    }

    static void CreateHero()
    {
        GameObject hero = new GameObject("NEXORA Hero");
        hero.transform.position = new Vector3(0, 0, 0);

        Color skin = new Color(0.72f, 0.43f, 0.28f);
        Color black = new Color(0.035f, 0.045f, 0.065f);
        Color gold = new Color(1f, 0.65f, 0.04f);
        Color shirt = new Color(0.045f, 0.07f, 0.11f);
        Color pants = new Color(0.045f, 0.05f, 0.08f);

        // Head and hair
        Part("Hero Head", PrimitiveType.Sphere, hero.transform,
            new Vector3(0, 2.55f, 0),
            new Vector3(0.38f, 0.47f, 0.34f), skin);

        Part("Hero Hair", PrimitiveType.Sphere, hero.transform,
            new Vector3(0, 2.82f, -0.02f),
            new Vector3(0.39f, 0.24f, 0.35f), black);

        Part("Hero Eye Left", PrimitiveType.Sphere, hero.transform,
            new Vector3(-0.10f, 2.61f, 0.16f),
            new Vector3(0.045f, 0.04f, 0.03f), black);

        Part("Hero Eye Right", PrimitiveType.Sphere, hero.transform,
            new Vector3(0.10f, 2.61f, 0.16f),
            new Vector3(0.045f, 0.04f, 0.03f), black);

        // Body
        Part("Hero Neck", PrimitiveType.Cylinder, hero.transform,
            new Vector3(0, 2.22f, 0),
            new Vector3(0.14f, 0.17f, 0.14f), skin);

        Part("Hero Jacket", PrimitiveType.Cube, hero.transform,
            new Vector3(0, 1.86f, 0),
            new Vector3(0.70f, 0.72f, 0.40f), shirt);

        Part("Hero Chest Gold Logo", PrimitiveType.Cube, hero.transform,
            new Vector3(0.20f, 1.98f, 0.21f),
            new Vector3(0.12f, 0.18f, 0.03f), gold);

        Part("Hero Waist", PrimitiveType.Cube, hero.transform,
            new Vector3(0, 1.38f, 0),
            new Vector3(0.54f, 0.30f, 0.34f), pants);

        // Arms
        Part("Hero Left Arm", PrimitiveType.Cylinder, hero.transform,
            new Vector3(-0.48f, 1.75f, 0),
            new Vector3(0.14f, 0.43f, 0.14f), shirt);

        Part("Hero Right Arm", PrimitiveType.Cylinder, hero.transform,
            new Vector3(0.48f, 1.75f, 0),
            new Vector3(0.14f, 0.43f, 0.14f), shirt);

        Part("Hero Left Hand", PrimitiveType.Sphere, hero.transform,
            new Vector3(-0.48f, 1.30f, 0.04f),
            new Vector3(0.13f, 0.15f, 0.13f), skin);

        Part("Hero Right Hand", PrimitiveType.Sphere, hero.transform,
            new Vector3(0.48f, 1.30f, 0.04f),
            new Vector3(0.13f, 0.15f, 0.13f), skin);

        // Legs
        Part("Hero Left Leg", PrimitiveType.Cylinder, hero.transform,
            new Vector3(-0.17f, 0.85f, 0),
            new Vector3(0.17f, 0.50f, 0.17f), pants);

        Part("Hero Right Leg", PrimitiveType.Cylinder, hero.transform,
            new Vector3(0.17f, 0.85f, 0),
            new Vector3(0.17f, 0.50f, 0.17f), pants);

        Part("Hero Left Boot", PrimitiveType.Cube, hero.transform,
            new Vector3(-0.17f, 0.10f, 0.12f),
            new Vector3(0.25f, 0.18f, 0.40f), black);

        Part("Hero Right Boot", PrimitiveType.Cube, hero.transform,
            new Vector3(0.17f, 0.10f, 0.12f),
            new Vector3(0.25f, 0.18f, 0.40f), black);

        // Backpack
        Part("Hero Backpack", PrimitiveType.Cube, hero.transform,
            new Vector3(0, 1.85f, -0.28f),
            new Vector3(0.48f, 0.52f, 0.23f),
            new Color(0.13f, 0.16f, 0.19f));

        CreateRifle(hero.transform);
    }

    static void CreateRifle(Transform parent)
    {
        GameObject rifle = new GameObject("Hero Rifle");
        rifle.transform.SetParent(parent, false);
        rifle.transform.localPosition = new Vector3(0.40f, 1.38f, 0.38f);
        rifle.transform.localRotation = Quaternion.Euler(0, 0, 90);

        Color metal = new Color(0.035f, 0.045f, 0.06f);

        Part("Rifle Body", PrimitiveType.Cube, rifle.transform,
            Vector3.zero, new Vector3(0.16f, 0.85f, 0.13f), metal);

        Part("Rifle Barrel", PrimitiveType.Cylinder, rifle.transform,
            new Vector3(0, 0.55f, 0),
            new Vector3(0.045f, 0.42f, 0.045f), metal);

        Part("Rifle Stock", PrimitiveType.Cube, rifle.transform,
            new Vector3(0, -0.53f, 0),
            new Vector3(0.15f, 0.30f, 0.13f), metal);

        Part("Rifle Magazine", PrimitiveType.Cube, rifle.transform,
            new Vector3(0, -0.12f, 0),
            new Vector3(0.10f, 0.25f, 0.11f),
            new Color(0.15f, 0.16f, 0.18f));
    }

    static void CreatePet()
    {
        GameObject pet = new GameObject("NEXORA Pet");
        pet.transform.position = new Vector3(1.55f, 0, 0.4f);

        Color white = new Color(0.88f, 0.88f, 0.83f);
        Color black = new Color(0.035f, 0.035f, 0.04f);
        Color red = new Color(0.65f, 0.035f, 0.035f);

        Part("Pet Body", PrimitiveType.Sphere, pet.transform,
            new Vector3(0, 0.75f, 0),
            new Vector3(0.65f, 0.70f, 0.48f), white);

        Part("Pet Head", PrimitiveType.Sphere, pet.transform,
            new Vector3(0, 1.45f, 0),
            new Vector3(0.52f, 0.48f, 0.45f), white);

        Part("Pet Left Ear", PrimitiveType.Sphere, pet.transform,
            new Vector3(-0.35f, 1.76f, 0),
            new Vector3(0.20f, 0.20f, 0.15f), black);

        Part("Pet Right Ear", PrimitiveType.Sphere, pet.transform,
            new Vector3(0.35f, 1.76f, 0),
            new Vector3(0.20f, 0.20f, 0.15f), black);

        Part("Pet Left Eye", PrimitiveType.Sphere, pet.transform,
            new Vector3(-0.17f, 1.52f, 0.40f),
            new Vector3(0.09f, 0.11f, 0.04f), black);

        Part("Pet Right Eye", PrimitiveType.Sphere, pet.transform,
            new Vector3(0.17f, 1.52f, 0.40f),
            new Vector3(0.09f, 0.11f, 0.04f), black);

        Part("Pet Jacket", PrimitiveType.Cube, pet.transform,
            new Vector3(0, 0.80f, 0.30f),
            new Vector3(0.62f, 0.42f, 0.12f), red);

        Part("Pet Crown", PrimitiveType.Cube, pet.transform,
            new Vector3(0, 1.90f, 0),
            new Vector3(0.35f, 0.10f, 0.25f),
            new Color(1f, 0.70f, 0.05f));
    }

    static void CreateCamera()
    {
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";

        Camera cam = cameraObject.AddComponent<Camera>();
        cam.fieldOfView = 48;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 350;
        cam.backgroundColor = new Color(0.35f, 0.65f, 0.92f);
        cam.clearFlags = CameraClearFlags.SolidColor;

        cameraObject.transform.position = new Vector3(0, 3.1f, -9.5f);
        cameraObject.transform.LookAt(new Vector3(0, 1.55f, 2.5f));
    }

    static void CreateLights()
    {
        GameObject sun = new GameObject("NEXORA Sun");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.4f;
        light.color = new Color(1f, 0.91f, 0.78f);
        sun.transform.rotation = Quaternion.Euler(48, -30, 0);

        GameObject fill = new GameObject("NEXORA Fill Light");
        Light fillLight = fill.AddComponent<Light>();
        fillLight.type = LightType.Directional;
        fillLight.intensity = 0.5f;
        fillLight.color = new Color(0.48f, 0.68f, 1f);
        fill.transform.rotation = Quaternion.Euler(25, 140, 0);
    }

    static void CreateLobbyUI()
    {
        GameObject canvasObject = new GameObject(
            "NEXORA Lobby UI",
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        // Top bar
        Panel(canvas.transform, new Vector2(0, 0.91f),
            new Vector2(1, 1), new Color(0.015f, 0.025f, 0.06f, 0.88f));

        TextUI(canvas.transform, "NEXORA_Gamer",
            new Vector2(0.015f, 0.945f), new Vector2(0.19f, 0.99f),
            25, Color.white, TextAnchor.MiddleLeft);

        TextUI(canvas.transform, "LV.1",
            new Vector2(0.015f, 0.91f), new Vector2(0.10f, 0.95f),
            19, Color.white, TextAnchor.MiddleLeft);

        TextUI(canvas.transform, "🟡 1000",
            new Vector2(0.20f, 0.92f), new Vector2(0.32f, 0.99f),
            28, Color.white, TextAnchor.MiddleCenter);

        TextUI(canvas.transform, "💎 0",
            new Vector2(0.34f, 0.92f), new Vector2(0.43f, 0.99f),
            28, Color.white, TextAnchor.MiddleCenter);

        TextUI(canvas.transform, "NEXORA",
            new Vector2(0.02f, 0.78f), new Vector2(0.22f, 0.90f),
            54, Color.white, TextAnchor.MiddleLeft);

        TextUI(canvas.transform, "BATTLE ROYALE",
            new Vector2(0.035f, 0.73f), new Vector2(0.25f, 0.80f),
            29, Color.yellow, TextAnchor.MiddleLeft);

        // Left menu
        Panel(canvas.transform, new Vector2(0, 0.12f),
            new Vector2(0.145f, 0.70f),
            new Color(0.015f, 0.02f, 0.035f, 0.76f));

        ButtonUI(canvas.transform, "STORE",
            new Vector2(0.005f, 0.62f), new Vector2(0.14f, 0.70f),
            new Color(1f, 0.65f, 0.02f), 29);

        ButtonUI(canvas.transform, "LUCK ROYALE",
            new Vector2(0.005f, 0.54f), new Vector2(0.14f, 0.62f),
            new Color(0.06f, 0.08f, 0.13f, 0.95f), 23);

        ButtonUI(canvas.transform, "CHARACTER",
            new Vector2(0.005f, 0.46f), new Vector2(0.14f, 0.54f),
            new Color(0.06f, 0.08f, 0.13f, 0.95f), 24);

        ButtonUI(canvas.transform, "VAULT",
            new Vector2(0.005f, 0.38f), new Vector2(0.14f, 0.46f),
            new Color(0.06f, 0.08f, 0.13f, 0.95f), 25);

        ButtonUI(canvas.transform, "PET",
            new Vector2(0.005f, 0.30f), new Vector2(0.14f, 0.38f),
            new Color(0.06f, 0.08f, 0.13f, 0.95f), 25);

        ButtonUI(canvas.transform, "COLLECTION",
            new Vector2(0.005f, 0.22f), new Vector2(0.14f, 0.30f),
            new Color(0.06f, 0.08f, 0.13f, 0.95f), 22);

        ButtonUI(canvas.transform, "WEAPON",
            new Vector2(0.005f, 0.14f), new Vector2(0.14f, 0.22f),
            new Color(0.06f, 0.08f, 0.13f, 0.95f), 24);

        // Right side mode
        Panel(canvas.transform, new Vector2(0.79f, 0.78f),
            new Vector2(0.99f, 0.90f),
            new Color(0.92f, 0.94f, 0.97f, 0.94f));

        TextUI(canvas.transform, "CLASSIC",
            new Vector2(0.80f, 0.83f), new Vector2(0.98f, 0.89f),
            31, Color.black, TextAnchor.MiddleCenter);

        TextUI(canvas.transform, "Bermuda",
            new Vector2(0.80f, 0.78f), new Vector2(0.98f, 0.84f),
            22, Color.black, TextAnchor.MiddleCenter);

        // Rewards
        ButtonUI(canvas.transform, "DAILY REWARDS",
            new Vector2(0.86f, 0.62f), new Vector2(0.99f, 0.75f),
            new Color(0.05f, 0.08f, 0.15f, 0.92f), 19);

        ButtonUI(canvas.transform, "7 DAYS LOGIN",
            new Vector2(0.86f, 0.49f), new Vector2(0.99f, 0.62f),
            new Color(0.05f, 0.08f, 0.15f, 0.92f), 19);

        ButtonUI(canvas.transform, "ELITE PASS",
            new Vector2(0.86f, 0.36f), new Vector2(0.99f, 0.49f),
            new Color(0.05f, 0.08f, 0.15f, 0.92f), 19);

        // Bottom chat
        Panel(canvas.transform, new Vector2(0, 0.015f),
            new Vector2(0.28f, 0.09f),
            new Color(0.015f, 0.02f, 0.035f, 0.85f));

        TextUI(canvas.transform, "[World] NEXORA: Let's play!",
            new Vector2(0.015f, 0.025f), new Vector2(0.27f, 0.08f),
            19, Color.white, TextAnchor.MiddleLeft);

        // Start panel
        TextUI(canvas.transform, "BR-RANKED",
            new Vector2(0.80f, 0.22f), new Vector2(0.99f, 0.30f),
            27, Color.yellow, TextAnchor.MiddleCenter);

        TextUI(canvas.transform, "Random Map",
            new Vector2(0.80f, 0.18f), new Vector2(0.99f, 0.24f),
            20, Color.white, TextAnchor.MiddleCenter);

        ButtonUI(canvas.transform, "START",
            new Vector2(0.77f, 0.015f), new Vector2(1f, 0.16f),
            new Color(1f, 0.76f, 0.015f), 54);

        TextUI(canvas.transform, "VERSION 0.3",
            new Vector2(0.84f, 0.16f), new Vector2(0.99f, 0.20f),
            17, Color.white, TextAnchor.MiddleRight);
    }

    static void Panel(Transform parent, Vector2 min, Vector2 max, Color color)
    {
        GameObject obj = new GameObject(
            "Lobby Panel", typeof(RectTransform), typeof(Image));

        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        obj.GetComponent<Image>().color = color;
    }

    static void TextUI(
        Transform parent, string value,
        Vector2 min, Vector2 max,
        int size, Color color, TextAnchor alignment)
    {
        GameObject obj = new GameObject(
            value, typeof(RectTransform), typeof(Text));

        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Text text = obj.GetComponent<Text>();
        text.text = value;
        text.font = gameFont;
        text.fontSize = size;
        text.fontStyle = FontStyle.Bold;
        text.color = color;
        text.alignment = alignment;
        text.resizeTextForBestFit = true;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
    }

    static void ButtonUI(
        Transform parent, string value,
        Vector2 min, Vector2 max, Color color, int size)
    {
        GameObject obj = new GameObject(
            value + " Button",
            typeof(RectTransform),
            typeof(Image),
            typeof(Button));

        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = obj.GetComponent<Image>();
        image.color = color;

        Button button = obj.GetComponent<Button>();
        button.targetGraphic = image;

        GameObject label = new GameObject(
            value, typeof(RectTransform), typeof(Text));

        label.transform.SetParent(obj.transform, false);

        RectTransform labelRect = label.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        Text text = label.GetComponent<Text>();
        text.text = value;
        text.font = gameFont;
        text.fontSize = size;
        text.fontStyle = FontStyle.Bold;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        text.resizeTextForBestFit = true;

        button.onClick.AddListener(() =>
        {
            if (value == "START")
                RuntimeMatch.BeginTraining();
            else
                Debug.Log("NEXORA Menu Selected: " + value);
        });
    }
}
