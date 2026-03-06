using UnityEngine;

namespace FirstPersonMobileTools.DynamicFirstPerson
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(AudioSource))]
    public class MovementController : MonoBehaviour
    {
        #region Settings
        [Header("Mobile Input")]
        [SerializeField] private Joystick m_Joystick;

        [Header("Speed Settings")]
        [SerializeField] private float m_WalkSpeed = 4.0f;
        [SerializeField] private float m_RunSpeed = 7.0f;
        [SerializeField] private float m_Acceleration = 8.0f; // How fast we reach top speed

        [Header("Physics")]
        [SerializeField] private float m_Gravity = 15.0f;
        [SerializeField] private float m_JumpForce = 5.0f;

        [Header("Audio")]
        [SerializeField] private AudioClip[] m_FootStepSounds;
        #endregion

        #region Private Variables
        private CharacterController m_CharacterController;
        private AudioSource m_AudioSource;
        private Vector3 m_MovementDirection;
        private bool m_IsSprinting = false;
        #endregion

        // Logic to determine speed based on state
        private float CurrentTargetSpeed
        {
            get
            {
                if (m_Joystick == null || m_Joystick.Direction.magnitude == 0) return 0f;
                return m_IsSprinting ? m_RunSpeed : m_WalkSpeed;
            }
        }

        void Start()
        {
            m_CharacterController = GetComponent<CharacterController>();
            m_AudioSource = GetComponent<AudioSource>();
        }

        void Update()
        {
            HandleGroundMovement();
            HandleGravity();

            // Final Move command
            m_CharacterController.Move(m_MovementDirection * Time.deltaTime);
        }

        private void HandleGroundMovement()
        {
            // 1. Get Input from Joystick
            float horizontal = m_Joystick != null ? m_Joystick.Horizontal : 0;
            float vertical = m_Joystick != null ? m_Joystick.Vertical : 0;

            // 2. Calculate Direction relative to where the player is facing
            Vector3 targetMove = (transform.forward * vertical) + (transform.right * horizontal);
            targetMove *= CurrentTargetSpeed;

            // 3. Smoothly accelerate toward the target speed (IT Logic: Linear Interpolation)
            m_MovementDirection.x = Mathf.MoveTowards(m_MovementDirection.x, targetMove.x, m_Acceleration * Time.deltaTime);
            m_MovementDirection.z = Mathf.MoveTowards(m_MovementDirection.z, targetMove.z, m_Acceleration * Time.deltaTime);
        }

        private void HandleGravity()
        {
            if (m_CharacterController.isGrounded)
            {
                // Stick to ground
                if (m_MovementDirection.y < 0) m_MovementDirection.y = -1f;

                // Handle Jump (If you add a UI button, link it to this)
                if (Input.GetButtonDown("Jump"))
                {
                    m_MovementDirection.y = m_JumpForce;
                }
            }
            else
            {
                // Apply gravity when falling
                m_MovementDirection.y -= m_Gravity * Time.deltaTime;
            }
        }

        // Use this function for your UI "Sprint" Button
        public void SetSprint(bool sprinting)
        {
            m_IsSprinting = sprinting;
        }

        public void TriggerJump()
        {
            if (m_CharacterController.isGrounded)
                m_MovementDirection.y = m_JumpForce;
        }
    }
}