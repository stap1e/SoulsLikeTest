using UnityEngine;

namespace SoulsLike
{
    [RequireComponent(typeof(EnemyStats))]
    public class EnemyCombat : MonoBehaviour
    {
        [SerializeField] private float damage = 20f, attackRange = 2.2f, attackAngle = 80f;
        [SerializeField] private float attackInterval = 2.5f, attackWindup = 0.4f;
        [SerializeField] private Transform attackOrigin;

        private EnemyStats stats; private float lastAttackTime;

        void Awake() { stats = GetComponent<EnemyStats>(); if (!attackOrigin) attackOrigin = transform; }

        public bool TryAttack()
        {
            if (stats.IsDead || stats.IsStaggered || Time.time - lastAttackTime < attackInterval) return false;
            lastAttackTime = Time.time;
            Invoke(nameof(DealDamage), attackWindup);
            return true;
        }

        void DealDamage()
        {
            if (stats.IsDead || stats.IsStaggered) return;
            Vector3 o = attackOrigin ? attackOrigin.position : transform.position + Vector3.up;
            foreach (var c in Physics.OverlapSphere(o, attackRange))
            {
                if (c.transform == transform) continue;
                if (Vector3.Angle(transform.forward, (c.transform.position - transform.position).normalized) < attackAngle * 0.5f)
                    if (c.TryGetComponent<IDamageable>(out var d) && !d.IsDead())
                        d.TakeDamage(damage, c.ClosestPoint(o), (c.transform.position - transform.position).normalized);
            }
        }

        public float GetAttackInterval() => attackInterval;
        public void ResetCombat()
        {
            CancelInvoke(nameof(DealDamage));
            lastAttackTime = float.NegativeInfinity;
        }
        void OnDrawGizmosSelected() { Gizmos.color = Color.red; Gizmos.DrawWireSphere(attackOrigin ? attackOrigin.position : transform.position + Vector3.up, attackRange); }
    }
}
