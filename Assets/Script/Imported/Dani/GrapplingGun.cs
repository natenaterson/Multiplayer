using System;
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
        
        private Vector3 _grapplePoint;
        public LayerMask whatIsGrappleable;
        public Transform gunTip, player;
        private Camera playerCamera;
        private readonly float _maxDistance = 250f;
        private SpringJoint _joint;
    
        //Alteruna(multiplayer)
        [FormerlySerializedAs("_avatar")] public Alteruna.Avatar avatar;

        private void Start()
        {
            if (!avatar.IsMe) return;
            playerCamera = Camera.main;
        }

        private void Update() {
            if (!avatar.IsMe) return;
            if (Input.GetMouseButtonDown(0)) {
                StartGrapple();
            }
            else if (Input.GetMouseButtonUp(0)) {
                StopGrapple();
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
            if (!Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out var hit,
                    _maxDistance, whatIsGrappleable)) return;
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
        public void StopGrapple() {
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
    }
}
