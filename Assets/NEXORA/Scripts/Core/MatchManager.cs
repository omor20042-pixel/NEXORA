using UnityEngine;

namespace NEXORA.Core
{
    public class MatchManager : MonoBehaviour
    {
        public static MatchManager Instance { get; private set; }
        public float matchDuration = 300f;
        public float remainingTime;
        public bool isMatchActive = true;
        public int kills;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            remainingTime = matchDuration;
        }

        void Update()
        {
            if (!isMatchActive) return;
            remainingTime = Mathf.Max(0f, remainingTime - Time.deltaTime);
            if (remainingTime <= 0f) isMatchActive = false;
        }

        public void AddKill()
        {
            kills++;
        }
    }
}
