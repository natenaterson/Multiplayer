using System;
using Alteruna;
using UnityEngine;

namespace Script.Player
{
    public class PlayerMovementMultiplayer : MonoBehaviour
    {
        //Camera
        private Camera _playerCamera;
        public float cameraYOffset;

        //Other
        private RigidbodySynchronizable _rb;

        //Rotation and look
        private float _xRotation;
        private readonly float _sensitivity = 50f;
        private readonly float _sensMultiplier = 1f;

        //Movement
        public float moveSpeed = 4500;
        public float maxSpeed = 20;
        public bool grounded;
        public LayerMask whatIsGround;

        public float counterMovement = 0.175f;
        private readonly float _threshold = 0.01f;
        public float maxSlopeAngle = 35f;

        //Crouch & Slide
        private readonly Vector3 _crouchScale = new Vector3(1, 0.5f, 1);
        private Vector3 _playerScale;
        public float slideForce = 400;
        public float slideCounterMovement = 0.2f;

        //Jumping
        private bool _readyToJump = true;
        private readonly float _jumpCooldown = 0.25f;
        public float jumpForce = 550f;

        //Input
        float _x, _y;
        bool _jumping, _sprinting, _crouching;

        //Sliding
        private Vector3 _normalVector = Vector3.up;
        private Vector3 _wallNormalVector;

        //Alteruna(multiplayer)
        private Alteruna.Avatar _avatar;
        
        //Body
        public GameObject orientation;
        
        //Universal Force multiplayer
        public float universalForce = 1;

        void Start()
        {
            _rb = GetComponent<RigidbodySynchronizable>();
            _avatar = GetComponent<Alteruna.Avatar>();
            if (!_avatar.IsMe) return;
            _playerScale = transform.localScale;
            _playerCamera = Camera.main;
            if (_playerCamera != null)
            {
                _playerCamera.transform.position = new Vector3(transform.position.x,
                    transform.position.y + cameraYOffset, transform.position.z);
                _playerCamera.transform.SetParent(transform);
            }

            // Lock cursor
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }


        private void FixedUpdate()
        {
            if (!_avatar.IsMe) return;
            Movement();
        }

        private void Update()
        {
            if (!_avatar.IsMe) return;
            MyInput();
            Look();
           // look.transform.rotation = new Quaternion(_playerCamera.transform.rotation.x, 0 ,0,0);
        }

        /// <summary>
        /// Find user input. Should put this in its own class but im lazy
        /// </summary>
        private void MyInput()
        {
            _x = Input.GetAxisRaw("Horizontal");
            _y = Input.GetAxisRaw("Vertical");
            _jumping = Input.GetButton("Jump");
            _crouching = Input.GetKey(KeyCode.LeftControl);

            //Crouching
            if (Input.GetKeyDown(KeyCode.LeftControl))
                StartCrouch();
            if (Input.GetKeyUp(KeyCode.LeftControl))
                StopCrouch();
            
            //Unlock click
            if(Input.GetKey(KeyCode.Escape))
                Cursor.lockState = CursorLockMode.None;
        }

        private void StartCrouch()
        {
            transform.localScale = _crouchScale;
            transform.position = new Vector3(transform.position.x, transform.position.y - 0.5f, transform.position.z);
            if (_rb.velocity.magnitude > 0.5f)
            {
                if (grounded)
                {
                    _rb.AddForce(_playerCamera.transform.forward * slideForce);
                }
            }
        }

        private void StopCrouch()
        {
            transform.localScale = _playerScale;
            transform.position = new Vector3(transform.position.x, transform.position.y + 0.5f, transform.position.z);
        }

        private void Movement()
        {
            //Extra gravity
            _rb.AddForce(Vector3.down * (Time.deltaTime * 10 * universalForce));

            //Find actual velocity relative to where player is looking
            Vector2 mag = FindVelRelativeToLook();
            float xMag = mag.x, yMag = mag.y;

            //Counteract sliding and sloppy movement
            CounterMovement(_x, _y, mag);

            //If holding jump && ready to jump, then jump
            if (_readyToJump && _jumping) Jump();

            //Set max speed
            //float maxSpeed = this.maxSpeed;

            //If sliding down a ramp, add force down so player stays grounded and also builds speed
            if (_crouching && grounded && _readyToJump)
            {
                _rb.AddForce(Vector3.down * (Time.deltaTime * 3000 * universalForce));
                return;
            }

            //If speed is larger than maxspeed, cancel out the input so you don't go over max speed
            if (_x > 0 && xMag > maxSpeed) _x = 0;
            if (_x < 0 && xMag < -maxSpeed) _x = 0;
            if (_y > 0 && yMag > maxSpeed) _y = 0;
            if (_y < 0 && yMag < -maxSpeed) _y = 0;

            //Some multipliers
            float multiplier = 1f, multiplierV = 1f;

            // Movement in air
            if (!grounded)
            {
                multiplier = 0.5f;
                multiplierV = 0.5f;
            }

            // Movement while sliding
            if (grounded && _crouching) multiplierV = 0f;

            //Apply forces to move player
            _rb.AddForce(_playerCamera.transform.forward * (_y * moveSpeed * Time.deltaTime * multiplier * multiplierV * universalForce));
            _rb.AddForce(_playerCamera.transform.right * (_x * moveSpeed * Time.deltaTime * multiplier * universalForce));
        }

        private void Jump()
        {
            if (grounded && _readyToJump)
            {
                _readyToJump = false;

                //Add jump forces
                _rb.AddForce(Vector2.up * (jumpForce * 1.5f));
                _rb.AddForce(_normalVector * (jumpForce * 0.5f));

                //If jumping while falling, reset y velocity.
                Vector3 vel = _rb.velocity;
                if (_rb.velocity.y < 0.5f)
                    _rb.velocity = new Vector3(vel.x, 0, vel.z);
                else if (_rb.velocity.y > 0)
                    _rb.velocity = new Vector3(vel.x, vel.y / 2, vel.z);

                Invoke(nameof(ResetJump), _jumpCooldown);
            }
        }

        private void ResetJump()
        {
            _readyToJump = true;
        }

        private float _desiredX;

        private void Look()
        {
            float mouseX = Input.GetAxis("Mouse X") * _sensitivity * Time.fixedDeltaTime * _sensMultiplier;
            float mouseY = Input.GetAxis("Mouse Y") * _sensitivity * Time.fixedDeltaTime * _sensMultiplier;

            //Find current look rotation
            Vector3 rot = _playerCamera.transform.localRotation.eulerAngles;
            _desiredX = rot.y + mouseX;

            //Rotate, and also make sure we don't over- or under-rotate.
            _xRotation -= mouseY;
            _xRotation = Mathf.Clamp(_xRotation, -90f, 90f);

            //Perform the rotations
            _playerCamera.transform.localRotation = Quaternion.Euler(_xRotation, _desiredX, 0);
            orientation.transform.localRotation = Quaternion.Euler(0, _desiredX, 0);
        }

        private void CounterMovement(float x, float y, Vector2 mag)
        {
            if (!grounded || _jumping) return;

            //Slow down sliding
            if (_crouching)
            {
                _rb.AddForce(-_rb.velocity.normalized * (moveSpeed * Time.deltaTime * slideCounterMovement));
                return;
            }

            //Counter movement
            if (Math.Abs(mag.x) > _threshold && Math.Abs(x) < 0.05f || (mag.x < -_threshold && x > 0) ||
                (mag.x > _threshold && x < 0))
            {
                _rb.AddForce(_playerCamera.transform.right * (moveSpeed * Time.deltaTime * -mag.x * counterMovement));
            }

            if (Math.Abs(mag.y) > _threshold && Math.Abs(y) < 0.05f || (mag.y < -_threshold && y > 0) ||
                (mag.y > _threshold && y < 0))
            {
                _rb.AddForce(_playerCamera.transform.forward * (moveSpeed * Time.deltaTime * -mag.y * counterMovement));
            }

            //Limit diagonal running. This will also cause a full stop if sliding fast and un-crouching, so not optimal.
            if (Mathf.Sqrt((Mathf.Pow(_rb.velocity.x, 2) + Mathf.Pow(_rb.velocity.z, 2))) > maxSpeed)
            {
                float fallSpeed = _rb.velocity.y;
                Vector3 n = _rb.velocity.normalized * maxSpeed;
                _rb.velocity = new Vector3(n.x, fallSpeed, n.z);
            }
        }

        /// <summary>
        /// Find the velocity relative to where the player is looking
        /// Useful for vectors calculations regarding movement and limiting movement
        /// </summary>
        /// <returns></returns>
        private Vector2 FindVelRelativeToLook()
        {
            float lookAngle = _playerCamera.transform.eulerAngles.y;
            float moveAngle = Mathf.Atan2(_rb.velocity.x, _rb.velocity.z) * Mathf.Rad2Deg;

            float u = Mathf.DeltaAngle(lookAngle, moveAngle);
            float v = 90 - u;

            float magnitude = _rb.velocity.magnitude;
            float yMag = magnitude * Mathf.Cos(u * Mathf.Deg2Rad);
            float xMag = magnitude * Mathf.Cos(v * Mathf.Deg2Rad);

            return new Vector2(xMag, yMag);
        }

        private bool IsFloor(Vector3 v)
        {
            float angle = Vector3.Angle(Vector3.up, v);
            return angle < maxSlopeAngle;
        }

        private bool _cancellingGrounded;

        /// <summary>
        /// Handle ground detection
        /// </summary>
        private void OnCollisionStay(Collision other)
        {
            //Make sure we are only checking for walkable layers
            int layer = other.gameObject.layer;
            if (whatIsGround != (whatIsGround | (1 << layer))) return;

            //Iterate through every collision in a physics update
            for (int i = 0; i < other.contactCount; i++)
            {
                Vector3 normal = other.contacts[i].normal;
                //FLOOR
                if (IsFloor(normal))
                {
                    grounded = true;
                    _cancellingGrounded = false;
                    _normalVector = normal;
                    CancelInvoke(nameof(StopGrounded));
                }
            }

            //Invoke ground/wall cancel, since we can't check normals with CollisionExit
            float delay = 3f;
            if (!_cancellingGrounded)
            {
                _cancellingGrounded = true;
                Invoke(nameof(StopGrounded), Time.deltaTime * delay);
            }
        }

        private void StopGrounded()
        {
            grounded = false;
        }


    }
}
