
using UnityEngine;

public class RuntimeBootstrap : MonoBehaviour
{
    private static bool initialized;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void StartNEXORA()
    {
        if (initialized) return;

        initialized = true;

        GameObject bootstrap =
            new GameObject("NEXORA_RuntimeBootstrap");

        bootstrap.AddComponent<RuntimeBootstrap>();
        DontDestroyOnLoad(bootstrap);
    }

    private void Awake()
    {
        SetupCamera();
        SetupLighting();

        try
        {
            MobileControls.Build();
        }
        catch (System.Exception e)
        {
            Debug.LogError(
                "NEXORA Mobile Controls Error: " + e);
        }

        Debug.Log("NEXORA Runtime Started Successfully");
    }

    private void SetupCamera()
    {
        Camera cam = Camera.main;

        if (cam == null)
        {
            cam = FindObjectOfType<Camera>();
        }

        if (cam == null)
        {
            GameObject cameraObject =
                new GameObject("Main Camera");

            cameraObject.tag = "MainCamera";

            cam = cameraObject.AddComponent<Camera>();

            cam.transform.position =
                new Vector3(0, 4, -8);

            cam.transform.rotation =
                Quaternion.Euler(20, 0, 0);
        }

        cam.gameObject.SetActive(true);
        cam.enabled = true;
        cam.tag = "MainCamera";
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor =
            new Color(0.025f, 0.04f, 0.12f);
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 1000f;
    }

    private void SetupLighting()
    {
        Light lightSource =
            FindObjectOfType<Light>();

        if (lightSource == null)
        {
            GameObject lightObject =
                new GameObject("NEXORA_DirectionalLight");

            lightSource =
                lightObject.AddComponent<Light>();

            lightSource.type = LightType.Directional;

            lightSource.transform.rotation =
                Quaternion.Euler(50, -30, 0);
        }

        lightSource.enabled = true;
        lightSource.intensity = 1.2f;
    }

    private void OnGUI()
    {
        GUIStyle title = new GUIStyle();

        title.fontSize =
            Mathf.Max(28, Screen.height / 18);

        title.fontStyle = FontStyle.Bold;
        title.alignment = TextAnchor.MiddleCenter;
        title.normal.textColor = Color.white;

        GUI.Label(
            new Rect(0, Screen.height * 0.35f,
            Screen.width, 80),
            "NEXORA",
            title
        );

        GUIStyle subtitle = new GUIStyle();

        subtitle.fontSize = 20;
        subtitle.alignment = TextAnchor.MiddleCenter;
        subtitle.normal.textColor = Color.cyan;

        GUI.Label(
            new Rect(0, Screen.height * 0.48f,
            Screen.width, 60),
            "GAME IS STARTING...",
            subtitle
        );
    }
}
