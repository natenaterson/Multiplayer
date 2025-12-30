using UnityEngine;

namespace Script.Imported.Dani
{
    public class GrapplingGun : MonoBehaviour {

        public LineRenderer _lr;
        private Vector3 _grapplePoint;
        public LayerMask whatIsGrappleable;
        public Transform gunTip, player;
        public Camera _camera;
        private float _maxDistance = 100f;
        private SpringJoint _joint;
    
        //Alteruna(multiplayer)
        public Alteruna.Avatar _avatar;

        private void Awake() {
            //_avatar =  transform.GetComponentInParent<Alteruna.Avatar>();
            Debug.Log("avatar exist is " + (_avatar is null));
            if (!_avatar.IsMe) return;
            Debug.Log("is the correct avatar");
            //_lr = GetComponent<LineRenderer>();
            //_camera =  Camera.main;
        }

        private void Update() {
            if (!_avatar.IsMe) return;
            _camera = Camera.main;
            if (Input.GetMouseButtonDown(0)) {
                StartGrapple();
            }
            else if (Input.GetMouseButtonUp(0)) {
                StopGrapple();
            }
        }

        //Called after Update
        private void LateUpdate() {
            if (!_avatar.IsMe) return;
            DrawRope();
        }

        /// <summary>
        /// Call whenever we want to start a grapple
        /// </summary>
        private void StartGrapple() {
            RaycastHit hit;
            if (_camera is null) Debug.Log("no camera");
            if (Physics.Raycast(_camera.transform.position, _camera.transform.forward, out hit, _maxDistance, whatIsGrappleable)) {
                _grapplePoint = hit.point;
                _joint = player.gameObject.AddComponent<SpringJoint>();
                _joint.autoConfigureConnectedAnchor = false;
                _joint.connectedAnchor = _grapplePoint;

                float distanceFromPoint = Vector3.Distance(player.position, _grapplePoint);

                //The distance grapple will try to keep from grapple point. 
                _joint.maxDistance = distanceFromPoint * 0.8f;
                _joint.minDistance = distanceFromPoint * 0.25f;

                //Adjust these values to fit your game.
                _joint.spring = 4.5f;
                _joint.damper = 7f;
                _joint.massScale = 4.5f;

                _lr.positionCount = 2;
                _currentGrapplePosition = gunTip.position;
            }
        }


        /// <summary>
        /// Call whenever we want to stop a grapple
        /// </summary>
        private void StopGrapple() {
            _lr.positionCount = 0;
            Destroy(_joint);
        }

        private Vector3 _currentGrapplePosition;
    
        private void DrawRope() {
            //If not grappling, don't draw rope
            if (!_joint) return;

            _currentGrapplePosition = Vector3.Lerp(_currentGrapplePosition, _grapplePoint, Time.deltaTime * 8f);
        
            _lr.SetPosition(0, gunTip.position);
            _lr.SetPosition(1, _currentGrapplePosition);
        }

        public bool IsGrappling() {
            return _joint != null;
        }

        public Vector3 GetGrapplePoint() {
            return _grapplePoint;
        }
    }
}
