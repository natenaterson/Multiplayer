using Alteruna;
using Script.Player;
using UnityEngine;
using UnityEngine.Serialization;

namespace Script.Imported.Dani
{
    public class GrapplingGun : MonoBehaviour
    {
        /// <summary>
        ///  Need to make this synchronous so that it shows for multiple people 
        /// </summary>
        public LineRenderer lr;
        
        // Grappling variables
        private Vector3 _grapplePoint;
        public LayerMask whatIsGrappleable;
        public Transform gunTip, player;
        private Camera _playerCamera;
        private readonly float _maxDistance = 250f;
        private SpringJoint _joint;
        
        //Variables for jumping
        public PlayerMovementMultiplayer playerMovementMultiplayer;
        public RigidbodySynchronizable playerRigidbody;
        private bool _isGrappling;
        private readonly Vector3 _normalVector = Vector3.up;
        public float jumpForce = 550f;
        public float playerMovementChange = 0.25f;
    
        //Alteruna(multiplayer)
        [FormerlySerializedAs("_avatar")] public Alteruna.Avatar avatar;

        private void Start()
        {
            if (!avatar.IsMe) return;
            _playerCamera = Camera.main;
        }

        private void Update() {
            if (!avatar.IsMe) return;
            if (Input.GetMouseButtonDown(0)) {
                StartGrapple();
                playerMovementMultiplayer.universalForce = playerMovementChange;
            }
            else if (Input.GetMouseButtonUp(0)) {
                StopGrapple();
            }
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Jump();
            }
        }

        //Called after Update
        private void LateUpdate() {
            if (!avatar.IsMe) return;
            DrawRope();
        }

        /// <summary>
        /// Call whenever we want to start a grapple
        /// </summary>
        private void StartGrapple()
        {
            if (!Physics.Raycast(_playerCamera.transform.position, _playerCamera.transform.forward, out var hit,
                    _maxDistance, whatIsGrappleable)) return;
            _isGrappling = true;
            _grapplePoint = hit.point;
            _joint = player.gameObject.AddComponent<SpringJoint>();
            _joint.autoConfigureConnectedAnchor = false;
            _joint.connectedAnchor = _grapplePoint;

            float distanceFromPoint = Vector3.Distance(player.position, _grapplePoint);

            //The distance grapple will try to keep from grapple point. 
            _joint.maxDistance = distanceFromPoint * 0.8f;
            _joint.minDistance = distanceFromPoint * 0.25f;

            //Adjust these values to fit your game.
            _joint.spring = 10f;
            _joint.damper = 10f;
            _joint.massScale = 4.5f;

            lr.positionCount = 2;
            _currentGrapplePosition = gunTip.position;
        }


        /// <summary>
        /// Call whenever we want to stop a grapple
        /// </summary>
        private void StopGrapple() {
            playerMovementMultiplayer.universalForce = 1;
            _isGrappling = false;
            lr.positionCount = 0;
            Destroy(_joint);
        }

        private Vector3 _currentGrapplePosition;
    
        private void DrawRope() {
            //If not grappling, don't draw rope
            if (!_joint) return;

            _currentGrapplePosition = Vector3.Lerp(_currentGrapplePosition, _grapplePoint, Time.deltaTime * 8f);
        
            lr.SetPosition(0, gunTip.position);
            lr.SetPosition(1, _currentGrapplePosition);
        }

        public bool IsGrappling() {
            return _joint != null;
        }

        public Vector3 GetGrapplePoint() {
            return _grapplePoint;
        }

        private void Jump()
        {
            if (_isGrappling && playerRigidbody.transform.position.y < _grapplePoint.y)
            {
                StopGrapple();
                //Add jump forces
                playerRigidbody.AddForce(Vector2.up * (jumpForce * 1.5f));
                playerRigidbody.AddForce(_normalVector * (jumpForce * 0.5f));

                //If jumping while falling, reset y velocity.
                Vector3 vel = playerRigidbody.velocity;
                if (playerRigidbody.velocity.y < 0.5f)
                    playerRigidbody.velocity = new Vector3(vel.x, 0, vel.z);
                else if (playerRigidbody.velocity.y > 0)
                    playerRigidbody.velocity = new Vector3(vel.x, vel.y / 2, vel.z);
            }
        }
    }
}
