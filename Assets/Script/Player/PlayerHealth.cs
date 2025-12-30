using Alteruna;
using Script.Imported.Dani;
using UnityEngine;
using Avatar = Alteruna.Avatar;

namespace Script.Player
{
    public class PlayerHealth : MonoBehaviour
    {
        //[SynchronizableField] public float health;
        public float health;
        public Canvas deathScreen;
        private Camera _camera;
        
        
        public Avatar avatar;
        
        // public float knockbackForce = 10f;
        // public float knockbackDuration = 0.2f;
        // public RigidbodySynchronizable playerRigidbody; 
        // //public PlayerMovementMultiplayer playerMovement; // Reference to the player movement script
        // //public GrapplingGun grappling;
        // private float _timeRemaining;
        // private bool playerIsMoving = true;


        private void Awake()
        {
            if(!avatar.IsMe) return;
            _camera = Camera.main;
        }
        
        //Start is called before the first frame update
        // void Start()
        // {
        //     
        // }

        // Update is called once per frame
        void Update()
        {
            if (!avatar.IsMe) return;
            if (health <= 0)
            {
                //deathScreen.gameObject.SetActive(true);
                Canvas screen =Instantiate(deathScreen, new Vector3(0,0,0), Quaternion.identity);
                screen.worldCamera = _camera;
            }
            // if (_timeRemaining > 0)
            // {
            //     _timeRemaining -= Time.deltaTime;
            // }
            // else
            // {
            //     if (!playerIsMoving)
            //     {
            //         playerIsMoving = true;
            //         //playerMovement.enabled = true;
            //     }
            // }
        }

        public void TakeDamage(float damage)
        {
            health -=  damage;
        }
        
        //Damage with knockback
        
        // public void TakeDamage(float damage, Vector3 forceDirection)
        // {
        //     if (!avatar.IsMe) return;
        //     health -=  damage;
        //     
        // Disable player controls temporarily
        // playerMovement.enabled = false;
        // _timeRemaining =  knockbackDuration;
        // playerIsMoving = false;
        //     
        //     // Calculate the direction away from the enemy
        //     Vector3 knockbackDirection = (playerRigidbody.transform.position - forceDirection).normalized;
        //     
        //     // Apply the force as an Impulse for an immediate push
        //     playerRigidbody.AddForce(knockbackDirection * knockbackForce, ForceMode.Impulse);
        //
        //     
        //     
        //     // Disable the swinging
        //    // grappling.StopGrapple();
        // }
    }
}
