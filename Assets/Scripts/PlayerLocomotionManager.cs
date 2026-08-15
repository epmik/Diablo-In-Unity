using UnityEngine;

namespace DiU
{
    public class PlayerLocomotionManager : MonoBehaviour
    {
        PlayerManager player;

        private void Awake()
        {
            player = GetComponent<PlayerManager>();
        }

        public void MovePlayerToPosition(Vector3 targetPosition)
        {
            player.navMeshAgent.SetDestination(targetPosition);
        }
    }
}
