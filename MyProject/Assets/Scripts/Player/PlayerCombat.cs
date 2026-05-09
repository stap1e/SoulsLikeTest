using System.Collections;
using UnityEngine;

namespace SoulsLike
{
    [RequireComponent(typeof(PlayerStats), typeof(PlayerInput), typeof(Animator))]
    public class PlayerCombat : MonoBehaviour
    {
        [Header("Legacy Fallback Light Attack")] [SerializeField] private float lightDmg = 25f, lightStam = 18f, lightRange = 1.8f, lightAngle = 70f;
        [Header("Legacy Fallback Heavy Attack")] [SerializeField] private float heavyDmg = 45f, heavyStam = 35f, heavyRange = 2.2f, heavyAngle = 50f;
        [Header("Dodge")] [SerializeField] private float dodgeDist = 4f, dodgeDur = 0.4f, dodgeStam = 25f, dodgeIFrame = 0.2f;
        [Header("Block")] [SerializeField] private float blockDrain = 15f, blockReduction = 0.8f;
        [Header("Combo")] [SerializeField] private float comboWindow = 1.2f;

        public bool IsAttacking { get; private set; }
        public bool IsDodging { get; private set; }
        public bool IsBlocking { get; private set; }

        private PlayerStats stats; private PlayerInput input; private LockOnTarget lockOn;
        private PlayerEquipmentController equipment;
        private Animator anim; private CharacterController cc;
        private int comboCount; private float comboTimer;
        private static readonly int hLA = Animator.StringToHash("LightAttack"), hHA = Animator.StringToHash("HeavyAttack");
        private static readonly int hCI = Animator.StringToHash("ComboIndex"), hD = Animator.StringToHash("Dodge"), hB = Animator.StringToHash("Block");

        void Awake()
        {
            stats = GetComponent<PlayerStats>(); input = GetComponent<PlayerInput>(); lockOn = GetComponent<LockOnTarget>();
            equipment = GetComponent<PlayerEquipmentController>();
            anim = GetComponent<Animator>(); cc = GetComponent<CharacterController>();
        }

        void Update()
        {
            if (stats.IsDead) return;
            comboTimer -= Time.deltaTime;
            if (IsAttacking || IsDodging) return;
            HandleBlock(); HandleDodge(); HandleAttack();
        }

        void HandleAttack()
        {
            var weapon = GetWeaponStats();
            if (input.HeavyAttackPressed && stats.TryConsumeStamina(weapon.HeavyStaminaCost)) StartCoroutine(DoHeavy(weapon));
            else if (input.LightAttackPressed && stats.TryConsumeStamina(weapon.LightStaminaCost)) StartCoroutine(DoLight(weapon));
        }

        IEnumerator DoLight(WeaponRuntimeStats weapon)
        {
            IsAttacking = true;
            comboCount = comboTimer > 0 ? Mathf.Min(comboCount + 1, 3) : 1;
            comboTimer = comboWindow;
            anim.SetInteger(hCI, comboCount); anim.SetTrigger(hLA);
            yield return new WaitForSeconds(0.25f);
            Hit(weapon.LightDamage, weapon.LightRange, weapon.LightAngle);
            yield return new WaitForSeconds(0.3f);
            IsAttacking = false;
        }

        IEnumerator DoHeavy(WeaponRuntimeStats weapon)
        {
            IsAttacking = true; comboTimer = 0;
            anim.SetTrigger(hHA);
            yield return new WaitForSeconds(0.45f);
            Hit(weapon.HeavyDamage, weapon.HeavyRange, weapon.HeavyAngle);
            yield return new WaitForSeconds(0.5f);
            IsAttacking = false;
        }

        void Hit(float dmg, float range, float angle)
        {
            Vector3 o = transform.position + Vector3.up * 1.2f;
            Vector3 dir = (lockOn && lockOn.HasTarget) ? (lockOn.CurrentTarget.position - transform.position).normalized : transform.forward;
            foreach (var c in Physics.OverlapSphere(o, range))
            {
                if (c.transform == transform) continue;
                if (Vector3.Angle(dir, (c.transform.position - transform.position).normalized) < angle * 0.5f)
                    if (c.TryGetComponent<IDamageable>(out var d) && !d.IsDead())
                        d.TakeDamage(dmg, c.ClosestPoint(o), (c.transform.position - transform.position).normalized);
            }
        }

        WeaponRuntimeStats GetWeaponStats()
        {
            if (equipment)
            {
                var equippedStats = equipment.GetRightHandWeaponStats();
                if (equippedStats != null)
                    return equippedStats;
            }

            return new WeaponRuntimeStats
            {
                LightDamage = lightDmg,
                LightStaminaCost = lightStam,
                LightRange = lightRange,
                LightAngle = lightAngle,
                HeavyDamage = heavyDmg,
                HeavyStaminaCost = heavyStam,
                HeavyRange = heavyRange,
                HeavyAngle = heavyAngle,
                MeetsRequirements = true
            };
        }

        void HandleDodge()
        {
            if (!input.DodgePressed || input.MoveInput.magnitude < 0.1f || !stats.TryConsumeStamina(dodgeStam)) return;
            StartCoroutine(DoDodge());
        }

        IEnumerator DoDodge()
        {
            IsDodging = true; anim.SetTrigger(hD);
            stats.SetInvincible(true);
            Vector3 dir = (lockOn && lockOn.HasTarget) ? (transform.right * input.MoveInput.x + transform.forward * input.MoveInput.y).normalized : transform.forward;
            float t = 0;
            bool invincible = true;
            while (t < dodgeDur)
            {
                if (invincible && t >= dodgeIFrame) { stats.SetInvincible(false); invincible = false; }
                cc.Move(dir * (dodgeDist / dodgeDur) * Time.deltaTime);
                t += Time.deltaTime;
                yield return null;
            }
            if (invincible) stats.SetInvincible(false);
            IsDodging = false;
        }

        void HandleBlock()
        {
            IsBlocking = input.BlockHeld && !IsAttacking && !IsDodging;
            anim.SetBool(hB, IsBlocking);
            if (IsBlocking) stats.DrainStamina(blockDrain * Time.deltaTime);
        }

        public float GetBlockReduction() => IsBlocking ? blockReduction : 0f;
    }
}
