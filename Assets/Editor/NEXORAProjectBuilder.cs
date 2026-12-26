
using UnityEngine;
using UnityEngine.UI;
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
    private const string ScenePath =
        "Assets/NEXORA/Scenes/TrainingArena.unity";

    public int callbackOrder => -1000;

    static NEXORAProjectBuilder()
    {
        EditorApplication.delayCall += EnsureScene;
    }

    public void OnPreprocessBuild(BuildReport report)
    {
        EnsureScene();
    }

    [MenuItem("NEXORA/Generate Lobby")]
    public static void EnsureScene()
    {
        // Android landscape settings
        PlayerSettings.defaultInterfaceOrientation =
            UIOrientation.LandscapeLeft;

        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;

        Directory.CreateDirectory("Assets/NEXORA/Scenes");

        Scene scene;

        if (File.Exists(ScenePath))
        {
            scene = EditorSceneManager.OpenScene(
                ScenePath, OpenSceneMode.Single);
        }
        else
        {
            scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene,
                NewSceneMode.Single);
        }

        // Clear the old generated scene
        foreach (GameObject obj in scene.GetRootGameObjects())
        {
            Object.DestroyImmediate(obj);
        }

        CreateLobby();

        var scenes = EditorBuildSettings.scenes.ToList();
        int index = scenes.FindIndex(s => s.path == ScenePath);

        if (index >= 0)
            scenes[index] = new EditorBuildSettingsScene(ScenePath, true);
        else
            scenes.Add(new EditorBuildSettingsScene(ScenePath, true));

        EditorBuildSettings.scenes = scenes.ToArray();

        EditorSceneManager.SaveScene(scene, ScenePath);

        Debug.Log("NEXORA: Lobby generated successfully.");
    }

    static Material MakeMaterial(Color color)
    {
        Shader shader = Shader.Find("Standard");

        if (shader == null)
            shader = Shader.Find("Universal Render Pipeline/Lit");

        Material mat = new Material(shader);
        mat.color = color;
        return mat;
    }

    static GameObject Part(
        string name,
        PrimitiveType type,
        Transform parent,
        Vector3 position,
        Vector3 scale,
        Color color)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = name;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().material = MakeMaterial(color);
        return obj;
    }

    static void CreateLobby()
    {
        // Environment
        RenderSettings.ambientLight =
            new Color(0.55f, 0.55f, 0.58f);

        GameObject ground = GameObject.CreatePrimitive(
            PrimitiveType.Plane);

        ground.name = "Lobby Ground";
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(5, 1, 5);
        ground.GetComponent<Renderer>().material =
            MakeMaterial(new Color(0.20f, 0.30f, 0.23f));

        // Background structures
        Part("Lobby Building A", PrimitiveType.Cube,
            null, new Vector3(-8, 2, 8),
            new Vector3(8, 4, 2),
            new Color(0.30f, 0.34f, 0.35f));

        Part("Lobby Building B", PrimitiveType.Cube,
            null, new Vector3(8, 2, 10),
            new Vector3(7, 4, 2),
            new Color(0.35f, 0.32f, 0.27f));

        // Character root
        GameObject character = new GameObject("NEXORA Lobby Character");
        character.transform.position = new Vector3(0, 0, 1);

        Color outfit = new Color(0.12f, 0.20f, 0.34f);
        Color skin = new Color(0.75f, 0.52f, 0.36f);
        Color boots = new Color(0.12f, 0.12f, 0.14f);

        // Body
        Part("Body", PrimitiveType.Capsule,
            character.transform,
            new Vector3(0, 1.35f, 0),
            new Vector3(0.75f, 0.85f, 0.48f), outfit);

        // Head
        Part("Head", PrimitiveType.Sphere,
            character.transform,
            new Vector3(0, 2.55f, 0),
            new Vector3(0.48f, 0.52f, 0.46f), skin);

        // Arms
        Part("Left Arm", PrimitiveType.Capsule,
            character.transform,
            new Vector3(-0.55f, 1.45f, 0),
            new Vector3(0.22f, 0.65f, 0.22f), outfit);

        Part("Right Arm", PrimitiveType.Capsule,
            character.transform,
            new Vector3(0.55f, 1.45f, 0),
            new Vector3(0.22f, 0.65f, 0.22f), outfit);

        // Legs
        Part("Left Leg", PrimitiveType.Capsule,
            character.transform,
            new Vector3(-0.22f, 0.48f, 0),
            new Vector3(0.24f, 0.55f, 0.24f), boots);

        Part("Right Leg", PrimitiveType.Capsule,
            character.transform,
            new Vector3(0.22f, 0.48f, 0),
            new Vector3(0.24f, 0.55f, 0.24f), boots);

        // Camera
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";

        Camera cam = cameraObject.AddComponent<Camera>();
        cam.fieldOfView = 48;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 200;
        cam.clearFlags = CameraClearFlags.Skybox;

        cameraObject.transform.position =
            new Vector3(0, 2.5f, -7);

        cameraObject.transform.LookAt(
            new Vector3(0, 1.4f, 1));

        // Lighting
        GameObject sun = new GameObject("Lobby Sun");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.3f;
        sun.transform.rotation = Quaternion.Euler(45, -30, 0);

        // UI Canvas
        GameObject canvasObject = new GameObject(
            "NEXORA Lobby UI",
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler =
            canvasObject.GetComponent<CanvasScaler>();

        scaler.uiScaleMode =
            CanvasScaler.ScaleMode.ScaleWithScreenSize;

        scaler.referenceResolution =
            new Vector2(1920, 1080);

        scaler.matchWidthOrHeight = 0.5f;

        // Event system
        if (Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            new GameObject(
                "EventSystem",
                typeof(UnityEngine.EventSystems.EventSystem),
                typeof(UnityEngine.EventSystems.StandaloneInputModule));
        }

        // Title
        AddText(canvas.transform, "NEXORA",
            new Vector2(0.05f, 0.82f),
            new Vector2(0.40f, 0.96f),
            65, Color.white, TextAnchor.MiddleLeft);

        AddText(canvas.transform, "BATTLE ROYALE",
            new Vector2(0.055f, 0.76f),
            new Vector2(0.35f, 0.83f),
            25, new Color(1f, 0.72f, 0.25f),
            TextAnchor.MiddleLeft);

        // Right side menu
        AddText(canvas.transform, "CHARACTER",
            new Vector2(0.77f, 0.68f),
            new Vector2(0.97f, 0.77f),
            25, Color.white, TextAnchor.MiddleCenter);

        AddText(canvas.transform, "VAULT",
            new Vector2(0.77f, 0.56f),
            new Vector2(0.97f, 0.65f),
            25, Color.white, TextAnchor.MiddleCenter);

        AddText(canvas.transform, "STORE",
            new Vector2(0.77f, 0.44f),
            new Vector2(0.97f, 0.53f),
            25, Color.white, TextAnchor.MiddleCenter);

        // Play button visual
        AddPanel(canvas.transform,
            new Vector2(0.76f, 0.12f),
            new Vector2(0.96f, 0.26f),
            new Color(0.78f, 0.18f, 0.08f, 0.95f));

        AddText(canvas.transform, "PLAY",
            new Vector2(0.76f, 0.12f),
            new Vector2(0.96f, 0.26f),
            42, Color.white, TextAnchor.MiddleCenter);

        AddText(canvas.transform, "LOBBY PREVIEW",
            new Vector2(0.05f, 0.04f),
            new Vector2(0.40f, 0.10f),
            22, Color.white, TextAnchor.MiddleLeft);
    }

    static void AddPanel(
        Transform parent,
        Vector2 min,
        Vector2 max,
        Color color)
    {
        GameObject panel = new GameObject(
            "Lobby Panel",
            typeof(RectTransform),
            typeof(Image));

        panel.transform.SetParent(parent, false);

        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        panel.GetComponent<Image>().color = color;
    }

    static void AddText(
        Transform parent,
        string value,
        Vector2 min,
        Vector2 max,
        int size,
        Color color,
        TextAnchor alignment)
    {
        GameObject obj = new GameObject(
            value,
            typeof(RectTransform),
            typeof(Text));

        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Text text = obj.GetComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = size;
        text.fontStyle = FontStyle.Bold;
        text.color = color;
        text.alignment = alignment;
        text.resizeTextForBestFit = true;
        text.resizeTextMinSize = 12;
        text.resizeTextMaxSize = size;
    }
}
