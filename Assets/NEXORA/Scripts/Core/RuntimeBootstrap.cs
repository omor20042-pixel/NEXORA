
using UnityEngine;

public class RuntimeBootstrap : MonoBehaviour
{
    private static bool started;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void InitializeNEXORA()
    {
        if (started) return;

        started = true;

        Debug.Log("NEXORA Lobby Loaded Successfully");
    }
}
