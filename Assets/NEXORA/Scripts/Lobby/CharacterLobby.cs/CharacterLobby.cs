
using UnityEngine;

public class CharacterLobby : MonoBehaviour
{
    private GameObject player;
    private Camera lobbyCamera;

    void Start()
    {
        CreateLobby();
    }

    void CreateLobby()
    {
        // Background
        RenderSettings.ambientLight = new Color(0.55f, 0.55f, 0.55f);

        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.transform.position = Vector3.zero;
        floor.transform.localScale = new Vector3(8f, 1f, 8f);

        // Temporary character placeholder
        player = new GameObject("LobbyCharacter");
        player.transform.position = new Vector3(0f, 0f, 0f);

        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.transform.SetParent(player.transform);
        body.transform.localPosition = new Vector3(0f, 1f, 0f);
        body.transform.localScale = new Vector3(0.65f, 1f, 0.4f);

        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.transform.SetParent(player.transform);
        head.transform.localPosition = new Vector3(0f, 2.05f, 0f);
        head.transform.localScale = Vector3.one * 0.48f;

        // Camera
        GameObject cam = new GameObject("LobbyCamera");
        lobbyCamera = cam.AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.transform.position = new Vector3(0f, 2.1f, -5.5f);
        cam.transform.LookAt(new Vector3(0f, 1.2f, 0f));

        // Light
        GameObject lightObject = new GameObject("LobbyLight");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;
        lightObject.transform.rotation = Quaternion.Euler(45f, -30f, 0f);
    }

    void Update()
    {
        if (player != null)
            player.transform.Rotate(Vector3.up * 20f * Time.deltaTime);
    }
}

