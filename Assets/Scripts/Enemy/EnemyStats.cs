using System;
using UnityEngine;

namespace SoulsLike
{
    public class EnemyStats : MonoBehaviour, IDamageable
    {
        [SerializeField] private float maxHealth = 60f;
        [SerializeField] private float staggerThreshold = 25f;
        public HealthSystem Health { get; private set; }
        public bool IsDead => Health.IsDead;
        public bool IsStaggered { get; private set; }
        public event Action OnDeath;

        private Animator anim;
        private static readonly int hHit = Animator.StringToHash("Hit"), hStagger = Animator.StringToHash("Stagger"), hDead = Animator.StringToHash("IsDead");

        void Awake()
        {
            anim = GetComponent<Animator>();
            Health = new HealthSystem();
            var f = typeof(HealthSystem).GetField("maxHealth", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            f?.SetValue(Health, maxHealth);
            Health.Initialize();
            Health.OnDeath.AddListener(() => { anim?.SetBool(hDead, true); OnDeath?.Invoke(); GetComponent<Collider>().enabled = false; });
        }

        void Update() { if (!IsDead) Health.Tick(Time.deltaTime); }

        public void TakeDamage(float dmg, Vector3 hp, Vector3 hd)
        {
            if (IsDead) return;
            Health.TakeDamage(dmg);
            if (!IsDead)
            {
                if (dmg >= staggerThreshold) { IsStaggered = true; anim?.SetTrigger(hStagger); Invoke(nameof(ResetStagger), 0.6f); }
                else anim?.SetTrigger(hHit);
            }
        }

        public Transform GetTransform() => transform;
        void ResetStagger() => IsStaggered = false;
    }
}
