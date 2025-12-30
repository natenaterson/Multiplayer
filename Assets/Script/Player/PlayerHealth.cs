using Alteruna;

namespace Script.Player
{
    public class PlayerHealth : AttributesSync
    {
        [SynchronizableField] public float health;
        
        public Avatar avatar;
        
        // Start is called before the first frame update
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
            //if (!avatar.IsMe) return;
            //Do something if health is less than or equal to 0
        }

        public void TakeDamage(float damage)
        {
            health -=  damage;
        }
    }
}
