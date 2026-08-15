using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace DiU
{
    public class InputManager : MonoBehaviour
    {
        public static InputManager Instance { get; private set; }

        private PlayerControls playerControls;

        public PlayerManager player;

        [Header("Inputs")]
        [SerializeField] private bool leftClick = false;

        [Header("Movement Postiiton")]
        [SerializeField] private Vector3 movementPosition;

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }

            DontDestroyOnLoad(gameObject);
        }

        void Start()
        {
            SceneManager.activeSceneChanged += OnSceneChanged;
            gameObject.SetActive(false);
        }

        private void OnSceneChanged(Scene currencScene, Scene nextScene)
        {
            var activeScene = SceneManager.GetActiveScene();

            // Disable the InputManager in the menu scene, and enable it in any world scene
            if (activeScene.buildIndex == WorldSaveGameManager.Instance.menuSceneIndex)
            {
                gameObject.SetActive(false);
            }
            else
            {
                gameObject.SetActive(true);
            }
        }

        private void OnEnable()
        {
            if (playerControls == null)
            {
                playerControls = new PlayerControls();
            }

            playerControls.Enable();

            playerControls.Player.LeftClick.performed += i => leftClick = true;
        }

        private void OnDisable()
        {
            playerControls.Disable();
        }

        private void Update()
        {
            HandleInputActions();
        }

        private void HandleInputActions()
        {
            HandleLeftClickAction();
            //HandleRightClickAction();
            //HandleFKeyAction();
        }

        private void HandleLeftClickAction()
        {
            if (leftClick)
            {
                leftClick = false;

                if(player == null)
                {
                    return;
                }

                // If there is a monster, attack it
                // If there is an interactable, interact with it
                // if there is nothing, move to the clicked position

                //var ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                var ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

                // Mathf.Infinity == float.PositiveInfinity
                if (Physics.Raycast(ray, out RaycastHit hitInfo, Mathf.Infinity))
                {
                    movementPosition = hitInfo.point;
                }

                player.playerLocomotionManager.MovePlayerToPosition(movementPosition);
            }
        } 

        private void OnDrawGizmos()
        {
            if(movementPosition == Vector3.zero)
            {
                return;
            }

            Gizmos.color = Color.red;
            Gizmos.DrawSphere(movementPosition, 0.2f);
        }
    }
}
