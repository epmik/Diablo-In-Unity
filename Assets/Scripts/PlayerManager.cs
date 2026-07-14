
namespace DiU
{
    using UnityEngine;

    public class PlayerManager : MonoBehaviour
    {
        void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }
    }
}
