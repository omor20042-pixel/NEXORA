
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

        Debug.Log("NEXORA Lobby generated.");
    }

    static Material Mat(Color color)
    {
        Shader shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");

        Material material = new Material(shader);
        material.color = color;
        return material;
    }

    static GameObject Part(string name, PrimitiveType type, Transform parent,
        Vector3 position, Vector3 scale, Color color)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = name;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;
        obj.GetComponent<Renderer>().material = Mat(color);
        return obj;
    }

    static void CreateLobby()
    {
        RenderSettings.ambientLight = new Color(0.6f, 0.6f, 0.65f);

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Lobby Ground";
        ground.transform.localScale = new Vector3(8, 1, 8);
        ground.GetComponent<Renderer>().material =
            Mat(new Color(0.18f, 0.25f, 0.22f));

        Part("Background Building", PrimitiveType.Cube, null,
            new Vector3(0, 2, 12), new Vector3(22, 4, 2),
            new Color(0.25f, 0.29f, 0.34f));

        GameObject character = new GameObject("NEXORA Character");

        Color outfit = new Color(0.08f, 0.18f, 0.38f);
        Color skin = new Color(0.72f, 0.48f, 0.32f);
        Color dark = new Color(0.08f, 0.09f, 0.12f);

        Part("Torso", PrimitiveType.Capsule, character.transform,
            new Vector3(0, 1.35f, 0), new Vector3(0.65f, 0.75f, 0.4f), outfit);

        Part("Head", PrimitiveType.Sphere, character.transform,
            new Vector3(0, 2.45f, 0), new Vector3(0.43f, 0.48f, 0.42f), skin);

        Part("Left Arm", PrimitiveType.Capsule, character.transform,
            new Vector3(-0.48f, 1.35f, 0), new Vector3(0.20f, 0.62f, 0.20f), outfit);

        Part("Right Arm", PrimitiveType.Capsule, character.transform,
            new Vector3(0.48f, 1.35f, 0), new Vector3(0.20f, 0.62f, 0.20f), outfit);

        Part("Left Leg", PrimitiveType.Capsule, character.transform,
            new Vector3(-0.20f, 0.45f, 0), new Vector3(0.23f, 0.55f, 0.23f), dark);

        Part("Right Leg", PrimitiveType.Capsule, character.transform,
            new Vector3(0.20f, 0.45f, 0), new Vector3(0.23f, 0.55f, 0.23f), dark);

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";

        Camera cam = cameraObject.AddComponent<Camera>();
        cam.fieldOfView = 42;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 200;
        cam.clearFlags = CameraClearFlags.Skybox;

        cameraObject.transform.position = new Vector3(0, 2.4f, -6);
        cameraObject.transform.LookAt(new Vector3(0, 1.3f, 0));

        GameObject sun = new GameObject("Lobby Light");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.3f;
        sun.transform.rotation = Quaternion.Euler(45, -30, 0);

        GameObject canvasObject = new GameObject("Lobby UI",
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        AddText(canvas.transform, "NEXORA",
            new Vector2(0.04f, 0.82f), new Vector2(0.35f, 0.96f),
            64, Color.white, TextAnchor.MiddleLeft);

        AddText(canvas.transform, "BATTLE ROYALE",
            new Vector2(0.05f, 0.76f), new Vector2(0.35f, 0.83f),
            25, Color.yellow, TextAnchor.MiddleLeft);

        AddText(canvas.transform, "CHARACTER",
            new Vector2(0.78f, 0.68f), new Vector2(0.97f, 0.77f),
            26, Color.white, TextAnchor.MiddleCenter);

        AddText(canvas.transform, "VAULT",
            new Vector2(0.78f, 0.55f), new Vector2(0.97f, 0.64f),
            26, Color.white, TextAnchor.MiddleCenter);

        AddText(canvas.transform, "STORE",
            new Vector2(0.78f, 0.42f), new Vector2(0.97f, 0.51f),
            26, Color.white, TextAnchor.MiddleCenter);

        AddPanel(canvas.transform,
            new Vector2(0.76f, 0.12f), new Vector2(0.97f, 0.27f),
            new Color(0.8f, 0.12f, 0.06f));

        AddText(canvas.transform, "PLAY",
            new Vector2(0.76f, 0.12f), new Vector2(0.97f, 0.27f),
            45, Color.white, TextAnchor.MiddleCenter);

        AddText(canvas.transform, "LOBBY",
            new Vector2(0.04f, 0.03f), new Vector2(0.30f, 0.10f),
            22, Color.white, TextAnchor.MiddleLeft);
    }

    static void AddPanel(Transform parent, Vector2 min, Vector2 max, Color color)
    {
        GameObject obj = new GameObject("Panel", typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        obj.GetComponent<Image>().color = color;
    }

    static void AddText(Transform parent, string value, Vector2 min,
        Vector2 max, int size, Color color, TextAnchor alignment)
    {
        GameObject obj = new GameObject(value, typeof(RectTransform), typeof(Text));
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
    }
}
