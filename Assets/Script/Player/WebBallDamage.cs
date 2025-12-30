using Alteruna;
using UnityEngine;

namespace Script.Player
{
    public class WebBallDamage : MonoBehaviour
    {
        private Spawner _spawner;
        public float damage;

        private void Awake()
        {
            _spawner =  GameObject.FindGameObjectsWithTag("Network Manager")[0].GetComponent<Spawner>();
        }
        
        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.layer == LayerMask.NameToLayer("Player"))
            {
                //collision.gameObject.GetComponent<PlayerHealth>().TakeDamage(damage, gameObject.transform.forward);
                //collision.gameObject.GetComponent<PlayerHealth>().TakeDamage(damage);
            }

            if (collision.gameObject.layer == LayerMask.NameToLayer("Target"))
            {
                
            }
            _spawner.Despawn(gameObject);
        }
    }
}
