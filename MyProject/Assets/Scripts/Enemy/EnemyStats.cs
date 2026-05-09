using System;
using UnityEngine;

namespace SoulsLike
{
    public class EnemyStats : MonoBehaviour, IDamageable, IResettableWorldObject
    {
        [SerializeField] private float maxHealth = 60f;
        [SerializeField] private float staggerThreshold = 25f;
        public HealthSystem Health { get; private set; }
        public bool IsDead => Health.IsDead;
        public bool IsStaggered { get; private set; }
        public event Action OnDeath;

        private Animator anim;
        private EnemyAI enemyAI;
        private EnemyCombat enemyCombat;
        private Collider[] colliders;
        private CharacterController controller;
        private Vector3 spawnPosition;
        private Quaternion spawnRotation;
        private static readonly int hHit = Animator.StringToHash("Hit"), hStagger = Animator.StringToHash("Stagger"), hDead = Animator.StringToHash("IsDead");

        void Awake()
        {
            anim = GetComponent<Animator>();
            enemyAI = GetComponent<EnemyAI>();
            enemyCombat = GetComponent<EnemyCombat>();
            colliders = GetComponentsInChildren<Collider>(true);
            controller = GetComponent<CharacterController>();
            spawnPosition = transform.position;
            spawnRotation = transform.rotation;
            Health = new HealthSystem();
            Health.Configure(maxHealth, 0.5f);
            Health.Initialize();
            Health.OnDeath.AddListener(HandleDeath);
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
        void HandleDeath()
        {
            IsStaggered = false;
            anim?.SetBool(hDead, true);
            SetCollidersEnabled(false);
            if (controller) controller.enabled = false;
            enemyCombat?.ResetCombat();
            OnDeath?.Invoke();
        }

        public void ResetState()
        {
            CancelInvoke();
            transform.SetPositionAndRotation(spawnPosition, spawnRotation);
            Health.Revive();
            IsStaggered = false;
            anim?.SetBool(hDead, false);
            SetCollidersEnabled(true);
            if (controller) controller.enabled = true;
            enemyCombat?.ResetCombat();
            enemyAI?.ResetAI();
        }

        void SetCollidersEnabled(bool enabled)
        {
            if (colliders == null) return;
            foreach (var c in colliders)
                if (c && !(c is CharacterController))
                    c.enabled = enabled;
        }
    }
}
