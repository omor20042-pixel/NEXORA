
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
    const string ScenePath = "Assets/NEXORA/Scenes/TrainingArena.unity";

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
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;

        Directory.CreateDirectory("Assets/NEXORA/Scenes");

        Scene scene = File.Exists(ScenePath)
            ? EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single)
            : EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        foreach (GameObject obj in scene.GetRootGameObjects())
            Object.DestroyImmediate(obj);

        CreateLobby();

        var scenes = EditorBuildSettings.scenes.ToList();
        int index = scenes.FindIndex(s => s.path == ScenePath);
        var entry = new EditorBuildSettingsScene(ScenePath, true);

        if (index >= 0) scenes[index] = entry;
        else scenes.Add(entry);

        EditorBuildSettings.scenes = scenes.ToArray();
        EditorSceneManager.SaveScene(scene, ScenePath);

        Debug.Log("NEXORA Human Character Lobby generated.");
    }

    static Material Mat(Color color)
    {
        Shader shader = Shader.Find("Standard");
        if (shader == null)
            shader = Shader.Find("Universal Render Pipeline/Lit");

        Material material = new Material(shader);
        material.color = color;
        return material;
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

        if (parent != null)
            obj.transform.SetParent(parent, false);

        obj.transform.localPosition = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().material = Mat(color);

        return obj;
    }

    static void CreateHumanCharacter(Transform root)
    {
        Color skin = new Color(0.66f, 0.40f, 0.26f);
        Color shirt = new Color(0.08f, 0.16f, 0.34f);
        Color pants = new Color(0.10f, 0.12f, 0.17f);
        Color boots = new Color(0.035f, 0.035f, 0.045f);
        Color hair = new Color(0.035f, 0.025f, 0.02f);
        Color white = Color.white;
        Color black = Color.black;

        // Head and face
        Part("Head", PrimitiveType.Sphere, root,
            new Vector3(0, 2.65f, 0),
            new Vector3(0.40f, 0.49f, 0.38f), skin);

        Part("Hair", PrimitiveType.Sphere, root,
            new Vector3(0, 2.88f, -0.015f),
            new Vector3(0.42f, 0.24f, 0.40f), hair);

        Part("Left Ear", PrimitiveType.Sphere, root,
            new Vector3(-0.205f, 2.65f, 0),
            new Vector3(0.10f, 0.15f, 0.10f), skin);

        Part("Right Ear", PrimitiveType.Sphere, root,
            new Vector3(0.205f, 2.65f, 0),
            new Vector3(0.10f, 0.15f, 0.10f), skin);

        Part("Left Eye", PrimitiveType.Sphere, root,
            new Vector3(-0.105f, 2.70f, 0.18f),
            new Vector3(0.055f, 0.045f, 0.035f), black);

        Part("Right Eye", PrimitiveType.Sphere, root,
            new Vector3(0.105f, 2.70f, 0.18f),
            new Vector3(0.055f, 0.045f, 0.035f), black);

        Part("Nose", PrimitiveType.Sphere, root,
            new Vector3(0, 2.62f, 0.205f),
            new Vector3(0.07f, 0.10f, 0.07f), skin);

        Part("Mouth", PrimitiveType.Cube, root,
            new Vector3(0, 2.53f, 0.19f),
            new Vector3(0.12f, 0.025f, 0.025f), black);

        // Neck and upper body
        Part("Neck", PrimitiveType.Cylinder, root,
            new Vector3(0, 2.34f, 0),
            new Vector3(0.14f, 0.17f, 0.14f), skin);

        Part("Chest", PrimitiveType.Sphere, root,
            new Vector3(0, 1.92f, 0),
            new Vector3(0.72f, 0.64f, 0.40f), shirt);

        Part("Waist", PrimitiveType.Cube, root,
            new Vector3(0, 1.48f, 0),
            new Vector3(0.52f, 0.30f, 0.34f), pants);

        Part("Belt", PrimitiveType.Cube, root,
            new Vector3(0, 1.54f, 0.015f),
            new Vector3(0.54f, 0.07f, 0.36f), black);

        // Shoulder armor
        Part("Left Shoulder", PrimitiveType.Sphere, root,
            new Vector3(-0.43f, 2.15f, 0),
            new Vector3(0.28f, 0.27f, 0.30f), pants);

        Part("Right Shoulder", PrimitiveType.Sphere, root,
            new Vector3(0.43f, 2.15f, 0),
            new Vector3(0.28f, 0.27f, 0.30f), pants);

        // Arms
        Part("Left Upper Arm", PrimitiveType.Cylinder, root,
            new Vector3(-0.52f, 1.88f, 0),
            new Vector3(0.15f, 0.27f, 0.15f), shirt);

        Part("Right Upper Arm", PrimitiveType.Cylinder, root,
            new Vector3(0.52f, 1.88f, 0),
            new Vector3(0.15f, 0.27f, 0.15f), shirt);

        Part("Left Elbow", PrimitiveType.Sphere, root,
            new Vector3(-0.54f, 1.58f, 0),
            new Vector3(0.16f, 0.16f, 0.16f), pants);

        Part("Right Elbow", PrimitiveType.Sphere, root,
            new Vector3(0.54f, 1.58f, 0),
            new Vector3(0.16f, 0.16f, 0.16f), pants);

        Part("Left Forearm", PrimitiveType.Cylinder, root,
            new Vector3(-0.55f, 1.37f, 0),
            new Vector3(0.12f, 0.24f, 0.12f), shirt);

        Part("Right Forearm", PrimitiveType.Cylinder, root,
            new Vector3(0.55f, 1.37f, 0),
            new Vector3(0.12f, 0.24f, 0.12f), shirt);

        Part("Left Hand", PrimitiveType.Sphere, root,
            new Vector3(-0.55f, 1.10f, 0),
            new Vector3(0.14f, 0.16f, 0.13f), skin);

        Part("Right Hand", PrimitiveType.Sphere, root,
            new Vector3(0.55f, 1.10f, 0),
            new Vector3(0.14f, 0.16f, 0.13f), skin);

        // Legs
        Part("Left Thigh", PrimitiveType.Cylinder, root,
            new Vector3(-0.18f, 1.12f, 0),
            new Vector3(0.20f, 0.33f, 0.20f), pants);

        Part("Right Thigh", PrimitiveType.Cylinder, root,
            new Vector3(0.18f, 1.12f, 0),
            new Vector3(0.20f, 0.33f, 0.20f), pants);

        Part("Left Knee", PrimitiveType.Sphere, root,
            new Vector3(-0.18f, 0.76f, 0.02f),
            new Vector3(0.21f, 0.18f, 0.22f), pants);

        Part("Right Knee", PrimitiveType.Sphere, root,
            new Vector3(0.18f, 0.76f, 0.02f),
            new Vector3(0.21f, 0.18f, 0.22f), pants);

        Part("Left Lower Leg", PrimitiveType.Cylinder, root,
            new Vector3(-0.18f, 0.40f, 0),
            new Vector3(0.14f, 0.31f, 0.15f), pants);

        Part("Right Lower Leg", PrimitiveType.Cylinder, root,
            new Vector3(0.18f, 0.40f, 0),
            new Vector3(0.14f, 0.31f, 0.15f), pants);

        // Boots
        Part("Left Boot", PrimitiveType.Cube, root,
            new Vector3(-0.18f, 0.10f, 0.09f),
            new Vector3(0.25f, 0.18f, 0.40f), boots);

        Part("Right Boot", PrimitiveType.Cube, root,
            new Vector3(0.18f, 0.10f, 0.09f),
            new Vector3(0.25f, 0.18f, 0.40f), boots);

        // Shirt details
        Part("Chest Logo", PrimitiveType.Cube, root,
            new Vector3(0.12f, 1.98f, 0.205f),
            new Vector3(0.12f, 0.18f, 0.025f), white);
    }

    static void CreateLobby()
    {
        RenderSettings.ambientLight =
            new Color(0.6f, 0.6f, 0.65f);

        GameObject ground = GameObject.CreatePrimitive(
            PrimitiveType.Plane);

        ground.name = "Lobby Ground";
        ground.transform.localScale = new Vector3(8, 1, 8);
        ground.GetComponent<Renderer>().material =
            Mat(new Color(0.18f, 0.25f, 0.22f));

        Part("Background Building", PrimitiveType.Cube, null,
            new Vector3(0, 2, 12),
            new Vector3(22, 4, 2),
            new Color(0.25f, 0.29f, 0.34f));

        GameObject character =
            new GameObject("NEXORA Human Character");

        character.transform.position = Vector3.zero;

        CreateHumanCharacter(character.transform);

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";

        Camera cam = cameraObject.AddComponent<Camera>();
        cam.fieldOfView = 42;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 200;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor =
            new Color(0.12f, 0.18f, 0.25f);

        cameraObject.transform.position =
            new Vector3(0, 2.2f, -6.5f);

        cameraObject.transform.LookAt(
            new Vector3(0, 1.45f, 0));

        GameObject sun = new GameObject("Lobby Light");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.3f;
        sun.transform.rotation =
            Quaternion.Euler(45, -30, 0);

        GameObject canvasObject = new GameObject(
            "Lobby UI",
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

        AddText(canvas.transform, "NEXORA",
            new Vector2(0.04f, 0.82f),
            new Vector2(0.35f, 0.96f),
            64, Color.white, TextAnchor.MiddleLeft);

        AddText(canvas.transform, "BATTLE ROYALE",
            new Vector2(0.05f, 0.76f),
            new Vector2(0.35f, 0.83f),
            25, Color.yellow, TextAnchor.MiddleLeft);

        AddText(canvas.transform, "CHARACTER",
            new Vector2(0.78f, 0.68f),
            new Vector2(0.97f, 0.77f),
            26, Color.white, TextAnchor.MiddleCenter);

        AddText(canvas.transform, "VAULT",
            new Vector2(0.78f, 0.55f),
            new Vector2(0.97f, 0.64f),
            26, Color.white, TextAnchor.MiddleCenter);

        AddText(canvas.transform, "STORE",
            new Vector2(0.78f, 0.42f),
            new Vector2(0.97f, 0.51f),
            26, Color.white, TextAnchor.MiddleCenter);

        AddPanel(canvas.transform,
            new Vector2(0.76f, 0.12f),
            new Vector2(0.97f, 0.27f),
            new Color(0.8f, 0.12f, 0.06f));

        AddText(canvas.transform, "PLAY",
            new Vector2(0.76f, 0.12f),
            new Vector2(0.97f, 0.27f),
            45, Color.white, TextAnchor.MiddleCenter);

        AddText(canvas.transform, "LOBBY",
            new Vector2(0.04f, 0.03f),
            new Vector2(0.30f, 0.10f),
            22, Color.white, TextAnchor.MiddleLeft);
    }

    static void AddPanel(
        Transform parent,
        Vector2 min,
        Vector2 max,
        Color color)
    {
        GameObject obj = new GameObject(
            "Panel",
            typeof(RectTransform),
            typeof(Image));

        obj.transform.SetParent(parent, false);

        RectTransform rect =
            obj.GetComponent<RectTransform>();

        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        obj.GetComponent<Image>().color = color;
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

        RectTransform rect =
            obj.GetComponent<RectTransform>();

        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Text text = obj.GetComponent<Text>();
        text.text = value;
        text.font =
            Resources.GetBuiltinResource<Font>("Arial.ttf");

        text.fontSize = size;
        text.fontStyle = FontStyle.Bold;
        text.color = color;
        text.alignment = alignment;
        text.resizeTextForBestFit = true;
    }
}
