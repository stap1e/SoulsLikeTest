using System;
using UnityEngine;
using UnityEngine.Events;

namespace SoulsLike
{
    [Serializable]
    public class HealthSystem
    {
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float invincibilityDuration = 0.5f;

        public float CurrentHealth { get; private set; }
        public float MaxHealth => maxHealth;
        public float HealthPercent => CurrentHealth / maxHealth;
        public bool IsInvincible { get; private set; }
        public bool IsDead => CurrentHealth <= 0f;

        private float invincibilityTimer;

        public UnityEvent<float> OnHealthChanged;
        public UnityEvent<float> OnDamaged;
        public UnityEvent OnDeath;

        public void Configure(float newMaxHealth, float newInvincibilityDuration)
        {
            maxHealth = newMaxHealth;
            invincibilityDuration = newInvincibilityDuration;
        }

        public void Initialize() => CurrentHealth = maxHealth;

        public void TakeDamage(float damage)
        {
            if (IsDead || IsInvincible || damage <= 0f) return;
            CurrentHealth = Mathf.Max(0f, CurrentHealth - damage);
            OnHealthChanged?.Invoke(CurrentHealth);
            OnDamaged?.Invoke(damage);
            if (CurrentHealth <= 0f) OnDeath?.Invoke();
            else StartInvincibility();
        }

        public void Heal(float amount) { if (!IsDead) { CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount); OnHealthChanged?.Invoke(CurrentHealth); } }
        public void HealToFull() => Heal(maxHealth);

        public void Revive(float healthPercent = 1f)
        {
            CurrentHealth = maxHealth * healthPercent;
            IsInvincible = false;
            invincibilityTimer = 0f;
            OnHealthChanged?.Invoke(CurrentHealth);
        }

        public void SetMaxHealth(float newMax) { maxHealth = newMax; CurrentHealth = Mathf.Min(CurrentHealth, maxHealth); OnHealthChanged?.Invoke(CurrentHealth); }
        public void ForceInvincibility(bool value, float duration = 0f)
        {
            IsInvincible = value;
            invincibilityTimer = value ? duration : 0f;
        }
        private void StartInvincibility() { IsInvincible = true; invincibilityTimer = invincibilityDuration; }
        public void Tick(float deltaTime) { if (IsInvincible) { invincibilityTimer -= deltaTime; if (invincibilityTimer <= 0f) IsInvincible = false; } }
    }
}