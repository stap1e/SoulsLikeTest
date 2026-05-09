using System;
using UnityEngine;
using UnityEngine.Events;

namespace SoulsLike
{
    [Serializable]
    public class StaminaSystem
    {
        [SerializeField] private float maxStamina = 100f;
        [SerializeField] private float regenDelay = 0.8f;
        [SerializeField] private float regenRate = 35f;
        [SerializeField] private float exhaustionPenalty = 1.5f;

        public float CurrentStamina { get; private set; }
        public float MaxStamina => maxStamina;
        public float StaminaPercent => CurrentStamina / maxStamina;
        public bool IsExhausted { get; private set; }
        private float regenTimer;

        public UnityEvent<float> OnStaminaChanged;
        public UnityEvent OnStaminaExhausted;
        public UnityEvent OnStaminaRecovered;

        public void Configure(float newMaxStamina, float newRegenDelay, float newRegenRate, float newExhaustionPenalty = -1f)
        {
            maxStamina = newMaxStamina;
            regenDelay = newRegenDelay;
            regenRate = newRegenRate;
            if (newExhaustionPenalty >= 0f)
                exhaustionPenalty = newExhaustionPenalty;
        }

        public void Initialize() { CurrentStamina = maxStamina; IsExhausted = false; }

        public bool TryConsume(float amount)
        {
            if (CurrentStamina < amount) return false;
            CurrentStamina -= amount;
            regenTimer = regenDelay;
            OnStaminaChanged?.Invoke(CurrentStamina);
            if (CurrentStamina <= 0f) { IsExhausted = true; regenTimer = exhaustionPenalty; OnStaminaExhausted?.Invoke(); }
            return true;
        }

        public void Tick(float deltaTime)
        {
            if (CurrentStamina >= maxStamina) return;
            if (regenTimer > 0f) { regenTimer -= deltaTime; return; }
            CurrentStamina = Mathf.Min(maxStamina, CurrentStamina + regenRate * deltaTime);
            OnStaminaChanged?.Invoke(CurrentStamina);
            if (IsExhausted && CurrentStamina > maxStamina * 0.1f) { IsExhausted = false; OnStaminaRecovered?.Invoke(); }
        }

        public void Restore(float amount)
        {
            if (amount <= 0f)
                return;

            CurrentStamina = Mathf.Min(maxStamina, CurrentStamina + amount);
            OnStaminaChanged?.Invoke(CurrentStamina);
            if (IsExhausted && CurrentStamina > maxStamina * 0.1f) { IsExhausted = false; OnStaminaRecovered?.Invoke(); }
        }

        public void RestoreToFull()
        {
            CurrentStamina = maxStamina;
            IsExhausted = false;
            regenTimer = 0f;
            OnStaminaChanged?.Invoke(CurrentStamina);
            OnStaminaRecovered?.Invoke();
        }

        public void SetMaxStamina(float newMax) { maxStamina = newMax; CurrentStamina = Mathf.Min(CurrentStamina, maxStamina); OnStaminaChanged?.Invoke(CurrentStamina); }
    }
}
