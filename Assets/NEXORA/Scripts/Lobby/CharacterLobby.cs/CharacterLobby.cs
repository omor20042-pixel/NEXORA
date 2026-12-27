using UnityEngine;
using UnityEngine.SceneManagement;

namespace NEXORA.Lobby
{
    public class CharacterLobby : MonoBehaviour
    {
        public string trainingSceneName = "TrainingArena";
        public int selectedCharacterIndex = 0;

        public void SelectCharacter(int index)
        {
            selectedCharacterIndex = index;
        }

        public void StartTraining()
        {
            SceneManager.LoadScene(trainingSceneName);
        }
    }
}
