using JJN.ScriptableObjects;
using UnityEngine;

namespace JJN.PlayerSystem.Movement
{
    public class PlayerMovementController : MonoBehaviour
    {
        [Header("Ground Check")]
        [SerializeField]
        private float groundDistance = 0.4f;
        private bool _isGrounded;

        [Header("Movement Settings")]
        [SerializeField]
        private float maxSpeed = 5f;
        [SerializeField]
        private float sprintMultiplier = 1.6f;
        [SerializeField]
        private float drag = 6f;

        [Header("Mouse Settings")]
        [SerializeField]
        private float mouseSensitivity = 100f;
        [SerializeField]
        private Transform playerCamera;

        [Header("Jump Settings")]
        [SerializeField] 
        private float jumpForce = 7f;
        private bool _jumpRequested = false;

        [Header("Footstep Audio")]
        [SerializeField]
        private AudioSource footstepSource;
        [SerializeField] 
        private AudioClip[] footstepClips;
        [SerializeField]
        private float stepInterval = 0.5f;
        private float _stepTimer = 0f;

        [Header("Buffs")]
        [SerializeField]
        private IntValueWithAction speedUpBuff;

        [Space(10)]
        [SerializeField]
        private PlayerInventoryController inventoryController;

        private Rigidbody _rb;
        private float _xRotation;

        private bool _isDefending;
        private float _defendingSlowdown = 1;


        private void Start()
        {
            _rb = GetComponent<Rigidbody>();
            // Prevent player from tipping over
            _rb.freezeRotation = true;
            // Locks mouse
            _isGrounded = true;
        }

        private void Update()
        {
            if (PlayerDeathController.IsDead) return;
            // Ground Check
            _isGrounded = Physics.Raycast(transform.position, Vector3.down, groundDistance);
            Debug.DrawLine(transform.position, transform.position + Vector3.down * groundDistance, Color.darkRed);

            if (!inventoryController.inInventory)
            {
                // Mouse Look
                CameraFunctions();

                // Jump Input
                if (Input.GetKeyDown(KeyCode.Space) && _isGrounded)
                    _jumpRequested = true;

                // Footsteps
                Vector3 horizontalVelocity = new Vector3(_rb.linearVelocity.x, 0, _rb.linearVelocity.z);
                bool isMoving = horizontalVelocity.magnitude > 0.2f && _isGrounded;

                float currentStepInterval = Input.GetKey(KeyCode.LeftShift) ? stepInterval * 0.6f : stepInterval;

                if (isMoving)
                {
                    _stepTimer += Time.deltaTime;
                    if (_stepTimer >= currentStepInterval)
                    {
                        PlayFootstep();
                        _stepTimer = 0f;
                    }
                }
                else
                {
                    _stepTimer = 0f;
                }
            }
        }

        private void FixedUpdate()
        {
            if (!inventoryController.inInventory && !PlayerDeathController.IsDead)
            {
                // Input
                float moveX = Input.GetAxisRaw("Horizontal");
                float moveZ = Input.GetAxisRaw("Vertical");

                Vector3 moveDir = (transform.right * moveX + transform.forward * moveZ).normalized;

                bool isSprinting = Input.GetKey(KeyCode.LeftShift) && _isGrounded && !_isDefending;
                float currentMaxSpeed = isSprinting ? (maxSpeed + speedUpBuff.value) * sprintMultiplier : (maxSpeed + speedUpBuff.value) * _defendingSlowdown;

                // Calculate target velocity
                Vector3 targetVelocity = moveDir * currentMaxSpeed;
                Vector3 currentVelocity = _rb.linearVelocity;

                // Keep vertical velocity untouched
                Vector3 velocityChange = (targetVelocity - new Vector3(currentVelocity.x, 0, currentVelocity.z));

                // Apply snappy movement by directly setting velocity
                _rb.linearVelocity = new Vector3(targetVelocity.x, currentVelocity.y, targetVelocity.z);

                _rb.linearDamping = _isGrounded ? drag : 0f;

                // Jumping
                if (_jumpRequested)
                {
                    _rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                    _jumpRequested = false;
                }
            }
        }

        void PlayFootstep()
        {
            if (footstepClips.Length == 0 || footstepSource == null)
                return;

            int randomIndex = Random.Range(0, footstepClips.Length);
            footstepSource.clip = footstepClips[randomIndex];
            footstepSource.Play();
        }

        public void CameraFunctions()
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity /* * Time.deltaTime */;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity /* * Time.deltaTime */;

            _xRotation -= mouseY;
            _xRotation = Mathf.Clamp(_xRotation, -90f, 90f);

            playerCamera.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);
            transform.Rotate(Vector3.up * mouseX);
        }

        public void SlowDown(EventData eventData)
        {
            DefendEventData defendEventData = (DefendEventData)eventData;
            if (defendEventData.shieldUser.CompareTag("Player"))
            {
                if (defendEventData.isBlocking)
                {
                    _defendingSlowdown = .5f;
                    _isDefending = true;
                }
                else
                {
                    _defendingSlowdown = 1;
                    _isDefending = false;
                }
            }
        }

        private void OnEnable()
        {
            EventBus<DefendEventData>.OnEventPublished += SlowDown;
        }

        private void OnDisable()
        {
            EventBus<DefendEventData>.OnEventPublished += SlowDown;
        }
    }
}