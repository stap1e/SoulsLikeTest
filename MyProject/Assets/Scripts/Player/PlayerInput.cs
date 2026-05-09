using UnityEngine;

namespace SoulsLike
{
    public class PlayerInput : MonoBehaviour
    {
        [SerializeField] private float lookSensitivity = 1.5f;
        public Vector2 MoveInput { get; private set; }
        public Vector2 LookInput { get; private set; }
        public bool LightAttackPressed { get; private set; }
        public bool HeavyAttackPressed { get; private set; }
        public bool DodgePressed { get; private set; }
        public bool BlockHeld { get; private set; }
        public bool LockOnPressed { get; private set; }
        public bool InteractPressed { get; private set; }
        public bool RunHeld { get; private set; }
        public bool SwitchTargetLeft { get; private set; }
        public bool SwitchTargetRight { get; private set; }

        void Update()
        {
            MoveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
            LookInput = new Vector2(Input.GetAxis("Mouse X") * lookSensitivity, Input.GetAxis("Mouse Y") * lookSensitivity);
            bool attackPressed = Input.GetMouseButtonDown(0);
            HeavyAttackPressed = Input.GetKey(KeyCode.LeftShift) && attackPressed;
            LightAttackPressed = attackPressed && !HeavyAttackPressed;
            DodgePressed = Input.GetKeyDown(KeyCode.Space);
            BlockHeld = Input.GetMouseButton(1);
            LockOnPressed = Input.GetMouseButtonDown(2);
            InteractPressed = Input.GetKeyDown(KeyCode.E);
            RunHeld = Input.GetKey(KeyCode.LeftShift);
            SwitchTargetLeft = Input.GetKeyDown(KeyCode.Q);
            SwitchTargetRight = Input.GetKeyDown(KeyCode.R);
            if (HeavyAttackPressed) RunHeld = false;
        }
    }
}
