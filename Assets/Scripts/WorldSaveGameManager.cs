
namespace DiU
{
    using UnityEngine;
    using UnityEngine.SceneManagement;

    public class WorldSaveGameManager : MonoBehaviour
    {
        public static WorldSaveGameManager Instance { get; private set; }

        [Header("Scene index")]
        [SerializeField] public int menuSceneIndex = 0;
        [SerializeField] private int worldSceneIndex = 1;

        void Awake()
        {
            if(Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            DontDestroyOnLoad(gameObject);
        }

        public void StartNewGame()
        {
            SceneManager.LoadScene(worldSceneIndex);
        }
    }
}