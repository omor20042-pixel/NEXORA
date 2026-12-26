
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

    // Runs when Unity loads the Editor scripts.
    static NEXORAProjectBuilder()
    {
        EditorApplication.delayCall += EnsureScene;
    }

    // Runs again before the actual Unity build pipeline.
    public void OnPreprocessBuild(BuildReport report)
    {
        EnsureScene();
    }

    [MenuItem("NEXORA/Generate Training Scene")]
    public static void EnsureScene()
    {
        Directory.CreateDirectory("Assets/NEXORA/Scenes");

        if (!File.Exists(ScenePath))
        {
            var scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene,
                NewSceneMode.Single
            );

            var ground = GameObject.CreatePrimitive(
                PrimitiveType.Plane
            );
            ground.name = "Training Ground";
            ground.transform.localScale =
                new Vector3(10, 1, 10);

            var player = GameObject.CreatePrimitive(
                PrimitiveType.Capsule
            );
            player.name = "NEXORA Player";
            player.transform.position =
                new Vector3(0, 1, 0);

            Object.DestroyImmediate(
                player.GetComponent<CapsuleCollider>()
            );

            player.AddComponent<CharacterController>();
            player.AddComponent<ThirdPersonMover>();
            player.AddComponent<PlayerHealth>();
            player.AddComponent<WeaponController>();

            var camgo = new GameObject("Main Camera");
            camgo.tag = "MainCamera";

            var cam = camgo.AddComponent<Camera>();
            cam.fieldOfView = 65;

            var follow = camgo.AddComponent<FollowCamera>();
            follow.target = player.transform;

            for (int i = 0; i < 8; i++)
            {
                var cube = GameObject.CreatePrimitive(
                    PrimitiveType.Cube
                );

                cube.name = "Cover " + (i + 1);

                cube.transform.position = new Vector3(
                    (i % 4) * 7 - 10,
                    1,
                    (i / 4) * 12 + 8
                );

                cube.transform.localScale =
                    new Vector3(3, 2, 2);
            }

            for (int i = 0; i < 3; i++)
            {
                var target = GameObject.CreatePrimitive(
                    PrimitiveType.Capsule
                );

                target.name = "Training Target " + (i + 1);
                target.transform.position =
                    new Vector3(-8 + i * 8, 1, 22);

                target.AddComponent<PlayerHealth>();
            }

            var light = new GameObject("Sun");
            var directionalLight = light.AddComponent<Light>();
            directionalLight.type = LightType.Directional;

            light.transform.rotation =
                Quaternion.Euler(50, -30, 0);

            new GameObject("Runtime Bootstrap")
                .AddComponent<RuntimeBootstrap>();

            new GameObject("Match Manager")
                .AddComponent<MatchManager>();

            EditorSceneManager.SaveScene(scene, ScenePath);

            AssetDatabase.Refresh(
                ImportAssetOptions.ForceSynchronousImport
            );

            Debug.Log("NEXORA: Training Scene created.");
        }

        // Always register the scene in Build Settings.
        var scenes = EditorBuildSettings.scenes.ToList();

        var existing = scenes.FindIndex(
            s => s.path == ScenePath
        );

        if (existing >= 0)
        {
            scenes[existing] =
                new EditorBuildSettingsScene(ScenePath, true);
        }
        else
        {
            scenes.Add(
                new EditorBuildSettingsScene(ScenePath, true)
            );
        }

        EditorBuildSettings.scenes = scenes.ToArray();

        Debug.Log(
            "NEXORA: TrainingArena registered in Build Settings."
        );
    }
}
