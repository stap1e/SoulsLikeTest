using UnityEngine;

namespace SoulsLike
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private Transform followTarget;
        [SerializeField] private Vector3 offset = new Vector3(0, 1.6f, -4f);
        [SerializeField] private float rotationSpeed = 3f;
        [SerializeField] private float minPitch = -40f, maxPitch = 60f;
        [SerializeField] private LayerMask collisionMask = -1;
        [SerializeField] private float collisionRadius = 0.3f, minDistance = 0.5f;

        private PlayerInput input;
        private LockOnTarget lockOn;
        private float yaw, pitch;

        void Awake()
        {
            if (followTarget) { input = followTarget.GetComponent<PlayerInput>(); lockOn = followTarget.GetComponent<LockOnTarget>(); }
            yaw = transform.eulerAngles.y;
            pitch = transform.eulerAngles.x;
        }

        void LateUpdate()
        {
            if (!followTarget) return;
            if (lockOn && lockOn.HasTarget)
            {
                Vector3 d = (followTarget.position - lockOn.CurrentTarget.position).normalized;
                d.y = 0; d.Normalize();
                yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
                pitch = 8f;
            }
            else if (input)
            {
                yaw += input.LookInput.x * rotationSpeed * 10f;
                pitch -= input.LookInput.y * rotationSpeed * 10f;
                pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            }
            var rot = Quaternion.Euler(pitch, yaw, 0);
            var desired = followTarget.position + rot * offset;
            transform.position = desired;
            transform.LookAt(followTarget.position + Vector3.up * 1.4f);

            Vector3 dir = (transform.position - followTarget.position).normalized;
            if (Physics.SphereCast(followTarget.position + Vector3.up, collisionRadius, dir, out RaycastHit hit, offset.magnitude, collisionMask))
                transform.position = followTarget.position + Vector3.up + dir * Mathf.Max(hit.distance - collisionRadius, minDistance);
        }
    }
}
