using UnityEngine;

// Scene bootstrap kept under the existing class name so the editor-generated
// TrainingArena scene starts the 3D offline shooting range.
public class BattleSurvival2D : MonoBehaviour
{
    void Start()
    {
        RuntimeMatch match = FindObjectOfType<RuntimeMatch>();
        if (match == null)
            match = new GameObject("NEXORA Offline Training Runtime").AddComponent<RuntimeMatch>();
        RuntimeMatch.BeginTraining();
        Destroy(gameObject);
    }
}