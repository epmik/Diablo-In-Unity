
namespace DiU
{
    using Unity.Netcode;
    using UnityEngine;
    using UnityEngine.AI;

    public class PlayerManager : NetworkBehaviour
    {
        [HideInInspector] public NavMeshAgent navMeshAgent;

        [HideInInspector] public PlayerLocomotionManager playerLocomotionManager;

        void Awake()
        {
            DontDestroyOnLoad(gameObject);

            navMeshAgent = GetComponentInChildren<NavMeshAgent>();

            playerLocomotionManager = GetComponent<PlayerLocomotionManager>();
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();

            if (IsOwner)
            {
                // Enable the NavMeshAgent for the local player
                InputManager.Instance.player = this;
            }
        }
    }
}
