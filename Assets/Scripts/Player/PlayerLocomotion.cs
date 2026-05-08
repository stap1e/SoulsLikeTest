using UnityEngine;

namespace SoulsLike
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerLocomotion : MonoBehaviour
    {
        [SerializeField] private float walkSpeed = 2.5f;
        [SerializeField] private float runSpeed = 5.5f;
        [SerializeField] private float rotationSpeed = 10f;
        [SerializeField] private float gravity = -15f;

        public bool IsGrounded { get; private set; }
        public bool IsRunning { get; private set; }
        private CharacterController controller;
        private PlayerInput input;
        private CameraController cam;
        private LockOnTarget lockOn;
        private Vector3 velocity;
        private float speed;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            input = GetComponent<PlayerInput>();
            cam = FindObjectOfType<CameraController>();
            lockOn = GetComponent<LockOnTarget>();
        }

        void Update() { HandleGravity(); HandleMovement(); }

        void HandleMovement()
        {
            Vector3 d = (lockOn && lockOn.HasTarget) ? GetDir(cam.transform.forward, cam.transform.right) : GetDir(cam.transform.forward, cam.transform.right);
            IsRunning = input.RunHeld && input.MoveInput.y > 0.1f;
            speed = IsRunning ? runSpeed : walkSpeed;
            controller.Move(d * speed * Time.deltaTime);
            if (d.magnitude > 0.1f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(d), rotationSpeed * Time.deltaTime);
        }

        Vector3 GetDir(Vector3 f, Vector3 r) { f.y = 0; r.y = 0; f.Normalize(); r.Normalize(); return f * input.MoveInput.y + r * input.MoveInput.x; }

        void HandleGravity()
        {
            IsGrounded = controller.isGrounded;
            if (IsGrounded && velocity.y < 0f) velocity.y = -2f;
            velocity.y += gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);
        }
    }
}
