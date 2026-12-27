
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
        PlayerSettings.defaultInterfaceOrientation =
            UIOrientation.LandscapeLeft;

        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;

        Directory.CreateDirectory("Assets/NEXORA/Scenes");

        Scene scene = File.Exists(ScenePath)
            ? EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single)
            : EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene,
                NewSceneMode.Single);

        foreach (GameObject obj in scene.GetRootGameObjects())
            Object.DestroyImmediate(obj);

        RenderSettings.ambientLight =
            new Color(0.55f, 0.58f, 0.68f);

        RenderSettings.fog = true;
        RenderSettings.fogColor =
            new Color(0.12f, 0.18f, 0.28f);
        RenderSettings.fogDensity = 0.008f;

        CreateEnvironment();
        CreateHuman();
        CreateWeapon();
        CreateCamera();
        CreateLights();
        CreateLobbyUI();

        var scenes = EditorBuildSettings.scenes.ToList();

        int index = scenes.FindIndex(s => s.path == ScenePath);

        var entry = new EditorBuildSettingsScene(ScenePath, true);

        if (index >= 0)
            scenes[index] = entry;
        else
            scenes.Add(entry);

        EditorBuildSettings.scenes = scenes.ToArray();

        EditorSceneManager.SaveScene(scene, ScenePath);

        Debug.Log("NEXORA 3D Lobby Generated.");
    }

    static Material Mat(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");

        if (shader == null)
            shader = Shader.Find("Standard");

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

        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;

        Renderer renderer = obj.GetComponent<Renderer>();
        renderer.material = Mat(color);

        Collider collider = obj.GetComponent<Collider>();

        if (collider != null)
            Object.DestroyImmediate(collider);

        return obj;
    }

    static void CreateEnvironment()
    {
        Color groundColor = new Color(0.10f, 0.16f, 0.19f);
        Color metal = new Color(0.12f, 0.20f, 0.29f);
        Color blue = new Color(0.03f, 0.40f, 0.75f);

        Part("Lobby Ground", PrimitiveType.Plane, null,
            new Vector3(0, -0.2f, 0),
            new Vector3(12, 1, 12), groundColor);

        Part("Character Platform", PrimitiveType.Cylinder, null,
            new Vector3(0, 0.02f, 0),
            new Vector3(2.2f, 0.10f, 2.2f), metal);

        Part("Platform Ring", PrimitiveType.Cylinder, null,
            new Vector3(0, 0.12f, 0),
            new Vector3(1.9f, 0.025f, 1.9f), blue);

        Part("Rear Building", PrimitiveType.Cube, null,
            new Vector3(0, 3, 12),
            new Vector3(30, 7, 2), metal);

        Part("Left Building", PrimitiveType.Cube, null,
            new Vector3(-10, 2, 5),
            new Vector3(5, 5, 5),
            new Color(0.18f, 0.25f, 0.35f));

        Part("Right Building", PrimitiveType.Cube, null,
            new Vector3(10, 2, 5),
            new Vector3(5, 5, 5),
            new Color(0.18f, 0.25f, 0.35f));

        Part("NEXORA Display", PrimitiveType.Cube, null,
            new Vector3(0, 4, 10.8f),
            new Vector3(7, 1.5f, 0.2f), blue);

        for (int i = -3; i <= 3; i++)
        {
            Part("Lobby Light Pillar",
                PrimitiveType.Cylinder, null,
                new Vector3(i * 3, 1.5f, 7),
                new Vector3(0.12f, 1.5f, 0.12f),
                new Color(0.05f, 0.55f, 0.95f));
        }
    }

    static void CreateHuman()
    {
        GameObject root = new GameObject("NEXORA_Human_Player");

        root.transform.position = Vector3.zero;

        Color skin = new Color(0.65f, 0.39f, 0.25f);
        Color shirt = new Color(0.04f, 0.18f, 0.42f);
        Color pants = new Color(0.07f, 0.09f, 0.14f);
        Color boots = new Color(0.025f, 0.03f, 0.045f);
        Color hair = new Color(0.025f, 0.02f, 0.025f);
        Color white = Color.white;
        Color black = Color.black;

        // Head
        Part("Human Head", PrimitiveType.Sphere, root.transform,
            new Vector3(0, 2.55f, 0),
            new Vector3(0.38f, 0.47f, 0.35f), skin);

        Part("Hair", PrimitiveType.Sphere, root.transform,
            new Vector3(0, 2.80f, -0.02f),
            new Vector3(0.40f, 0.24f, 0.37f), hair);

        Part("Left Ear", PrimitiveType.Sphere, root.transform,
            new Vector3(-0.19f, 2.55f, 0),
            new Vector3(0.10f, 0.14f, 0.11f), skin);

        Part("Right Ear", PrimitiveType.Sphere, root.transform,
            new Vector3(0.19f, 2.55f, 0),
            new Vector3(0.10f, 0.14f, 0.11f), skin);

        // Face
        Part("Left Eye", PrimitiveType.Sphere, root.transform,
            new Vector3(-0.09f, 2.61f, 0.16f),
            new Vector3(0.045f, 0.04f, 0.035f), black);

        Part("Right Eye", PrimitiveType.Sphere, root.transform,
            new Vector3(0.09f, 2.61f, 0.16f),
            new Vector3(0.045f, 0.04f, 0.035f), black);

        Part("Nose", PrimitiveType.Sphere, root.transform,
            new Vector3(0, 2.51f, 0.19f),
            new Vector3(0.065f, 0.10f, 0.06f), skin);

        Part("Mouth", PrimitiveType.Cube, root.transform,
            new Vector3(0, 2.43f, 0.17f),
            new Vector3(0.11f, 0.025f, 0.025f), black);

        // Neck and torso
        Part("Neck", PrimitiveType.Cylinder, root.transform,
            new Vector3(0, 2.23f, 0),
            new Vector3(0.14f, 0.18f, 0.14f), skin);

        Part("Chest Armor", PrimitiveType.Sphere, root.transform,
            new Vector3(0, 1.86f, 0),
            new Vector3(0.70f, 0.62f, 0.40f), shirt);

        Part("Chest Plate", PrimitiveType.Cube, root.transform,
            new Vector3(0, 1.90f, 0.20f),
            new Vector3(0.42f, 0.34f, 0.06f),
            new Color(0.12f, 0.28f, 0.43f));

        Part("Waist", PrimitiveType.Cube, root.transform,
            new Vector3(0, 1.40f, 0),
            new Vector3(0.52f, 0.30f, 0.34f), pants);

        Part("Belt", PrimitiveType.Cube, root.transform,
            new Vector3(0, 1.52f, 0.02f),
            new Vector3(0.55f, 0.07f, 0.37f), black);

        // Shoulder armor
        Part("Left Shoulder", PrimitiveType.Sphere, root.transform,
            new Vector3(-0.42f, 2.08f, 0),
            new Vector3(0.28f, 0.28f, 0.32f), pants);

        Part("Right Shoulder", PrimitiveType.Sphere, root.transform,
            new Vector3(0.42f, 2.08f, 0),
            new Vector3(0.28f, 0.28f, 0.32f), pants);

        // Arms
        Part("Left Upper Arm", PrimitiveType.Cylinder, root.transform,
            new Vector3(-0.49f, 1.82f, 0),
            new Vector3(0.14f, 0.29f, 0.14f), shirt);

        Part("Right Upper Arm", PrimitiveType.Cylinder, root.transform,
            new Vector3(0.49f, 1.82f, 0),
            new Vector3(0.14f, 0.29f, 0.14f), shirt);

        Part("Left Forearm", PrimitiveType.Cylinder, root.transform,
            new Vector3(-0.54f, 1.43f, 0.03f),
            new Vector3(0.12f, 0.25f, 0.12f), pants);

        Part("Right Forearm", PrimitiveType.Cylinder, root.transform,
            new Vector3(0.54f, 1.43f, 0.03f),
            new Vector3(0.12f, 0.25f, 0.12f), pants);

        Part("Left Hand", PrimitiveType.Sphere, root.transform,
            new Vector3(-0.54f, 1.15f, 0.05f),
            new Vector3(0.13f, 0.16f, 0.13f), skin);

        Part("Right Hand", PrimitiveType.Sphere, root.transform,
            new Vector3(0.54f, 1.15f, 0.05f),
            new Vector3(0.13f, 0.16f, 0.13f), skin);

        // Legs
        Part("Left Thigh", PrimitiveType.Cylinder, root.transform,
            new Vector3(-0.17f, 1.10f, 0),
            new Vector3(0.19f, 0.34f, 0.19f), pants);

        Part("Right Thigh", PrimitiveType.Cylinder, root.transform,
            new Vector3(0.17f, 1.10f, 0),
            new Vector3(0.19f, 0.34f, 0.19f), pants);

        Part("Left Knee", PrimitiveType.Sphere, root.transform,
            new Vector3(-0.17f, 0.72f, 0.02f),
            new Vector3(0.19f, 0.17f, 0.20f), pants);

        Part("Right Knee", PrimitiveType.Sphere, root.transform,
            new Vector3(0.17f, 0.72f, 0.02f),
            new Vector3(0.19f, 0.17f, 0.20f), pants);

        Part("Left Lower Leg", PrimitiveType.Cylinder, root.transform,
            new Vector3(-0.17f, 0.39f, 0),
            new Vector3(0.13f, 0.29f, 0.14f), pants);

        Part("Right Lower Leg", PrimitiveType.Cylinder, root.transform,
            new Vector3(0.17f, 0.39f, 0),
            new Vector3(0.13f, 0.29f, 0.14f), pants);

        // Boots
        Part("Left Boot", PrimitiveType.Cube, root.transform,
            new Vector3(-0.17f, 0.09f, 0.09f),
            new Vector3(0.25f, 0.17f, 0.40f), boots);

        Part("Right Boot", PrimitiveType.Cube, root.transform,
            new Vector3(0.17f, 0.09f, 0.09f),
            new Vector3(0.25f, 0.17f, 0.40f), boots);

        // Backpack
        Part("Backpack", PrimitiveType.Cube, root.transform,
            new Vector3(0, 1.83f, -0.29f),
            new Vector3(0.45f, 0.55f, 0.22f),
            new Color(0.08f, 0.12f, 0.18f));

        Part("Chest Logo", PrimitiveType.Cube, root.transform,
            new Vector3(0.12f, 1.98f, 0.205f),
            new Vector3(0.12f, 0.14f, 0.025f), white);
    }

    static void CreateWeapon()
    {
        GameObject gun = new GameObject("NEXORA_Rifle");

        gun.transform.position = new Vector3(0.42f, 1.38f, 0.40f);
        gun.transform.rotation = Quaternion.Euler(0, 0, 90);

        Color gunColor = new Color(0.035f, 0.045f, 0.06f);

        Part("Rifle Body", PrimitiveType.Cube, gun.transform,
            Vector3.zero,
            new Vector3(0.16f, 0.65f, 0.13f), gunColor);

        Part("Rifle Barrel", PrimitiveType.Cylinder, gun.transform,
            new Vector3(0, 0.45f, 0),
            new Vector3(0.045f, 0.35f, 0.045f), gunColor);

        Part("Rifle Stock", PrimitiveType.Cube, gun.transform,
            new Vector3(0, -0.42f, 0),
            new Vector3(0.13f, 0.28f, 0.12f), gunColor);

        Part("Rifle Magazine", PrimitiveType.Cube, gun.transform,
            new Vector3(0, -0.12f, 0),
            new Vector3(0.09f, 0.22f, 0.10f),
            new Color(0.12f, 0.14f, 0.17f));
    }

    static void CreateCamera()
    {
        GameObject cameraObject = new GameObject("Main Camera");

        cameraObject.tag = "MainCamera";

        Camera cam = cameraObject.AddComponent<Camera>();

        cam.fieldOfView = 43;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 300;
        cam.backgroundColor = new Color(0.10f, 0.16f, 0.26f);

        cam.clearFlags = CameraClearFlags.SolidColor;

        cameraObject.transform.position =
            new Vector3(0, 2.7f, -7.5f);

        cameraObject.transform.LookAt(
            new Vector3(0, 1.45f, 0));
    }

    static void CreateLights()
    {
        GameObject sun = new GameObject("NEXORA Sun");

        Light light = sun.AddComponent<Light>();

        light.type = LightType.Directional;
        light.intensity = 1.35f;
        light.color = new Color(1f, 0.91f, 0.78f);

        sun.transform.rotation =
            Quaternion.Euler(45, -30, 0);

        GameObject fill = new GameObject("NEXORA Fill Light");

        Light fillLight = fill.AddComponent<Light>();

        fillLight.type = LightType.Directional;
        fillLight.intensity = 0.45f;
        fillLight.color = new Color(0.45f, 0.65f, 1f);

        fill.transform.rotation =
            Quaternion.Euler(25, 140, 0);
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

        CanvasScaler scaler =
            canvasObject.GetComponent<CanvasScaler>();

        scaler.uiScaleMode =
            CanvasScaler.ScaleMode.ScaleWithScreenSize;

        scaler.referenceResolution =
            new Vector2(1920, 1080);

        AddText(canvas.transform, "NEXORA",
            new Vector2(0.03f, 0.82f),
            new Vector2(0.32f, 0.97f),
            65, Color.white, TextAnchor.MiddleLeft);

        AddText(canvas.transform, "BATTLE ROYALE",
            new Vector2(0.04f, 0.76f),
            new Vector2(0.35f, 0.84f),
            28, Color.cyan, TextAnchor.MiddleLeft);

        AddText(canvas.transform, "CHARACTER",
            new Vector2(0.79f, 0.68f),
            new Vector2(0.98f, 0.78f),
            28, Color.white, TextAnchor.MiddleCenter);

        AddText(canvas.transform, "VAULT",
            new Vector2(0.79f, 0.55f),
            new Vector2(0.98f, 0.65f),
            28, Color.white, TextAnchor.MiddleCenter);

        AddText(canvas.transform, "STORE",
            new Vector2(0.79f, 0.42f),
            new Vector2(0.98f, 0.52f),
            28, Color.white, TextAnchor.MiddleCenter);

        AddPanel(canvas.transform,
            new Vector2(0.77f, 0.12f),
            new Vector2(0.98f, 0.28f),
            new Color(0.75f, 0.12f, 0.05f));

        AddText(canvas.transform, "PLAY",
            new Vector2(0.77f, 0.12f),
            new Vector2(0.98f, 0.28f),
            48, Color.white, TextAnchor.MiddleCenter);

        AddText(canvas.transform, "ONLINE / TRAINING",
            new Vector2(0.04f, 0.04f),
            new Vector2(0.38f, 0.12f),
            23, Color.white, TextAnchor.MiddleLeft);

        AddText(canvas.transform, "VERSION 0.2",
            new Vector2(0.82f, 0.02f),
            new Vector2(0.98f, 0.08f),
            18, Color.white, TextAnchor.MiddleRight);
    }

    static void AddPanel(
        Transform parent,
        Vector2 min,
        Vector2 max,
        Color color)
    {
        GameObject obj = new GameObject(
            "Lobby Panel",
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
