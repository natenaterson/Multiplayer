using UnityEngine;

namespace Script.Player
{
    public class StartSinglePlayer : MonoBehaviour
    {
        public GameObject player;
        public GameObject spawnPoint;

        private void Awake()
        {
            Instantiate(player,  spawnPoint.transform.position, Quaternion.identity);
        }
    }
}
