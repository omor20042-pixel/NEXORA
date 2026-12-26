
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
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

    [MenuItem("NEXORA/Generate Training Scene")]
    public static void EnsureScene()
    {
        Directory.CreateDirectory("Assets/NEXORA/Scenes");

        SceneAssetCheck();

        var scenes = EditorBuildSettings.scenes.ToList();
        int index = scenes.FindIndex(s => s.path == ScenePath);

        if (index >= 0)
            scenes[index] = new EditorBuildSettingsScene(ScenePath, true);
        else
            scenes.Add(new EditorBuildSettingsScene(ScenePath, true));

        EditorBuildSettings.scenes = scenes.ToArray();

        Debug.Log("NEXORA: Training Arena ready.");
    }

    private static void SceneAssetCheck()
    {
        UnityEngine.SceneManagement.Scene scene;

        if (File.Exists(ScenePath))
        {
            scene = EditorSceneManager.OpenScene(
                ScenePath, OpenSceneMode.Single);
        }
        else
        {
            scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

        if (scene.rootCount > 0)
        {
            Debug.Log("NEXORA: Existing scene objects found.");
            return;
        }

        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Training Ground";
        ground.transform.localScale = new Vector3(10, 1, 10);

        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "NEXORA Player";
        player.transform.position = new Vector3(0, 1, 0);

        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());

        player.AddComponent<CharacterController>();
        player.AddComponent<ThirdPersonMover>();
        player.AddComponent<PlayerHealth>();

        var weapon = player.AddComponent<WeaponController>();

        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";

        var camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 65;

        var follow = cameraObject.AddComponent<FollowCamera>();
        follow.target = player.transform;

        weapon.aimCamera = camera;

        for (int i = 0; i < 8; i++)
        {
            var cover = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cover.name = "Cover " + (i + 1);

            cover.transform.position = new Vector3(
                (i % 4) * 7 - 10,
                1,
                (i / 4) * 12 + 8
            );

            cover.transform.localScale = new Vector3(3, 2, 2);
        }

        for (int i = 0; i < 3; i++)
        {
            var target = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            target.name = "Training Target " + (i + 1);
            target.transform.position = new Vector3(-8 + i * 8, 1, 22);
            target.AddComponent<PlayerHealth>();
        }

        var sun = new GameObject("Sun");
        var light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;
        sun.transform.rotation = Quaternion.Euler(50, -30, 0);

        new GameObject("Runtime Bootstrap")
            .AddComponent<RuntimeBootstrap>();

        new GameObject("Match Manager")
            .AddComponent<MatchManager>();

        EditorSceneManager.SaveScene(scene, ScenePath);

        Debug.Log("NEXORA: Training Arena generated.");
    }
}
