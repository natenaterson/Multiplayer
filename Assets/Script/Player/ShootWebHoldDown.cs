using Alteruna;
using Unity.VisualScripting;
using UnityEngine;
using Avatar = Alteruna.Avatar;

namespace Script.Player
{
    public class ShootWebHoldDown : MonoBehaviour
    {
        public Avatar avatar;
        //public GameObject ShootPoint;
        private Spawner _spawner;
        private Camera _camera;
        private GameObject _webBall;
        public float forceMagnitude;

        [SerializeField] private int indexToSpawn = 0;

        private void Start()
        {
            if (!avatar.IsMe) return;
            _camera = Camera.main;
            _spawner =  GameObject.FindGameObjectsWithTag("Network Manager")[0].GetComponent<Spawner>();
        }

        // Update is called once per frame
        private void Update()
        {
            if (!avatar.IsMe) return;
            if (Input.GetMouseButton(0)) return;
            if (Input.GetMouseButtonDown(1))
            {
                ShootWeb();
            }
        }

        private void ShootWeb()
        {
            _webBall = _spawner.Spawn(indexToSpawn, _camera.transform.position  + _camera.transform.forward * 3f);
            Vector3 forceDirection = _camera.transform.forward * forceMagnitude;
            _webBall.GetComponent<RigidbodySynchronizable>().AddForce(forceDirection, ForceMode.Impulse);
        }
    }
}
