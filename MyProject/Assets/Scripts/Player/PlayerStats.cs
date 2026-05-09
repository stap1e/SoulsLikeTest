using System;
using UnityEngine;

namespace SoulsLike
{
    public class PlayerStats : MonoBehaviour, IDamageable
    {
        [Header("Health")] [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float invincibilityAfterHit = 0.5f;
        [Header("Stamina")] [SerializeField] private float maxStamina = 100f;
        [SerializeField] private float staminaRegenDelay = 0.8f, staminaRegenRate = 35f;

        public HealthSystem Health { get; private set; }
        public StaminaSystem Stamina { get; private set; }
        public bool IsDead => Health.IsDead;

        public event Action OnPlayerDeath, OnPlayerRevived;
        private Animator anim; private PlayerCombat combat;
        private static readonly int hashDead = Animator.StringToHash("IsDead");

        void Awake()
        {
            anim = GetComponent<Animator>(); combat = GetComponent<PlayerCombat>();
            Health = new HealthSystem(); Stamina = new StaminaSystem();
            Health.Configure(maxHealth, invincibilityAfterHit);
            Stamina.Configure(maxStamina, staminaRegenDelay, staminaRegenRate);

            Health.Initialize(); Stamina.Initialize();
            Health.OnDeath.AddListener(() => { anim?.SetBool(hashDead, true); OnPlayerDeath?.Invoke(); });
        }

        void Update() { if (!IsDead) { Health.Tick(Time.deltaTime); Stamina.Tick(Time.deltaTime); } }

        static void SetPrivateField(object obj, string name, float val)
        {
            var f = obj.GetType().GetField(name, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            f?.SetValue(obj, val);
        }

        public void TakeDamage(float damage, Vector3 hp, Vector3 hd)
        {
            if (IsDead) return;
            float d = damage;
            if (combat && combat.GetBlockReduction() > 0) { d *= (1 - combat.GetBlockReduction()); Stamina.TryConsume(damage * 0.3f); }
            Health.TakeDamage(d);
        }

        public Transform GetTransform() => transform;
        public bool TryConsumeStamina(float a) => Stamina.TryConsume(a);
        public void DrainStamina(float a) => Stamina.TryConsume(a);
        public void SetInvincible(bool v, float duration = 0f) => Health.ForceInvincibility(v, duration);

        public bool TryApplyConsumable(ConsumableDefinition definition, PlayerProgressionController progression = null)
        {
            if (!definition)
                return false;

            switch (definition.EffectType)
            {
                case ConsumableEffectType.RestoreHealth:
                    Health.Heal(definition.EffectValue);
                    return true;
                case ConsumableEffectType.RestoreStamina:
                    Stamina.Restore(definition.EffectValue);
                    return true;
                case ConsumableEffectType.GainRunes:
                    progression?.GainRunes(Mathf.RoundToInt(definition.EffectValue));
                    return progression != null;
                case ConsumableEffectType.Buff:
                default:
                    return false;
            }
        }

        public void ApplyProgressionStats(PlayerDerivedStats derivedStats, bool refillResources = true)
        {
            if (derivedStats == null)
                return;

            maxHealth = derivedStats.MaxHealth;
            maxStamina = derivedStats.MaxStamina;

            if (Health != null)
            {
                Health.Configure(maxHealth, invincibilityAfterHit);
                if (refillResources) Health.Revive();
                else Health.SetMaxHealth(maxHealth);
            }

            if (Stamina != null)
            {
                Stamina.Configure(maxStamina, staminaRegenDelay, staminaRegenRate);
                if (refillResources) Stamina.Initialize();
                else Stamina.SetMaxStamina(maxStamina);
            }
        }

        public void Revive()
        {
            Health.Revive(); Stamina.Initialize();
            anim?.SetBool(hashDead, false); OnPlayerRevived?.Invoke();
        }

        public void RestAtBonfire() { Health.HealToFull(); Stamina.Initialize(); }
    }
}
