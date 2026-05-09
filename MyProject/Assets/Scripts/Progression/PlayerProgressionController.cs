using System;
using UnityEngine;

namespace SoulsLike
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerStats))]
    public class PlayerProgressionController : MonoBehaviour
    {
        [SerializeField] private PlayerProgressionConfig progressionConfig;

        public PlayerProgressionState State { get; private set; }
        public PlayerDerivedStats DerivedStats { get; private set; }
        public int CurrentRunes => State?.CurrentRunes ?? 0;
        public int CurrentLevel => State?.CurrentLevel ?? 1;
        public int UnspentAttributePoints => State?.UnspentAttributePoints ?? 0;

        public event Action<int> OnRunesChanged;
        public event Action<int> OnLevelChanged;
        public event Action OnAttributesChanged;

        PlayerStats playerStats;

        void Awake()
        {
            playerStats = GetComponent<PlayerStats>();
            State = progressionConfig ? progressionConfig.CreateInitialState() : CreateFallbackState();
            RecalculateDerivedStats();
        }

        void Start() => ApplyDerivedStatsToPlayer(true);

        public int GetAttributeValue(PlayerAttributeType attribute)
        {
            EnsureState();
            return State.GetAttributeValue(attribute);
        }

        public int GetLevelUpCost() => GetLevelUpCostFor(CurrentLevel);

        public int GetLevelUpCostFor(int level)
        {
            if (progressionConfig)
                return progressionConfig.GetLevelUpCost(level);

            return Mathf.Max(1, level * 100);
        }

        public void GainRunes(int amount)
        {
            if (amount <= 0)
                return;

            EnsureState();
            State.CurrentRunes += amount;
            OnRunesChanged?.Invoke(State.CurrentRunes);
        }

        public bool TrySpendRunes(int amount)
        {
            if (amount <= 0)
                return true;

            EnsureState();
            if (State.CurrentRunes < amount)
                return false;

            State.CurrentRunes -= amount;
            OnRunesChanged?.Invoke(State.CurrentRunes);
            return true;
        }

        public bool CanLevelUp() => CurrentRunes >= GetLevelUpCost();

        public bool TryLevelUp()
        {
            EnsureState();
            int cost = GetLevelUpCost();
            if (!TrySpendRunes(cost))
                return false;

            State.CurrentLevel += 1;
            State.UnspentAttributePoints += progressionConfig ? progressionConfig.AttributePointsPerLevel : 1;
            OnLevelChanged?.Invoke(State.CurrentLevel);
            return true;
        }

        public bool TryIncreaseAttribute(PlayerAttributeType attribute)
        {
            EnsureState();
            if (State.UnspentAttributePoints <= 0)
                return false;

            State.SetAttributeValue(attribute, State.GetAttributeValue(attribute) + 1);
            State.UnspentAttributePoints -= 1;
            RecalculateDerivedStats();
            ApplyDerivedStatsToPlayer(false);
            OnAttributesChanged?.Invoke();
            return true;
        }

        public PlayerProgressionSaveData CaptureSaveData()
        {
            EnsureState();
            return PlayerProgressionSaveData.FromState(State);
        }

        public void RestoreFromSaveData(PlayerProgressionSaveData saveData)
        {
            State = saveData != null ? saveData.ToState() : (progressionConfig ? progressionConfig.CreateInitialState() : CreateFallbackState());
            RecalculateDerivedStats();
            ApplyDerivedStatsToPlayer(true);
            OnRunesChanged?.Invoke(State.CurrentRunes);
            OnLevelChanged?.Invoke(State.CurrentLevel);
            OnAttributesChanged?.Invoke();
        }

        void RecalculateDerivedStats()
        {
            if (State == null)
                State = progressionConfig ? progressionConfig.CreateInitialState() : CreateFallbackState();

            State.EnsureAllAttributes();
            DerivedStats = progressionConfig ? progressionConfig.Evaluate(State) : EvaluateFallback(State);
        }

        void ApplyDerivedStatsToPlayer(bool refillResources)
        {
            if (!playerStats)
                playerStats = GetComponent<PlayerStats>();

            if (!playerStats || DerivedStats == null)
                return;

            playerStats.ApplyProgressionStats(DerivedStats, refillResources);
        }

        void EnsureState()
        {
            if (State == null)
                State = progressionConfig ? progressionConfig.CreateInitialState() : CreateFallbackState();

            State.EnsureAllAttributes();
        }

        PlayerProgressionState CreateFallbackState()
        {
            var state = new PlayerProgressionState();
            state.SetAttributeValue(PlayerAttributeType.Vigor, 10);
            state.SetAttributeValue(PlayerAttributeType.Endurance, 10);
            state.SetAttributeValue(PlayerAttributeType.Strength, 10);
            state.SetAttributeValue(PlayerAttributeType.Dexterity, 10);
            return state;
        }

        PlayerDerivedStats EvaluateFallback(PlayerProgressionState state)
        {
            return new PlayerDerivedStats
            {
                MaxHealth = state.GetAttributeValue(PlayerAttributeType.Vigor) * 10f,
                MaxStamina = state.GetAttributeValue(PlayerAttributeType.Endurance) * 10f,
                Strength = state.GetAttributeValue(PlayerAttributeType.Strength),
                Dexterity = state.GetAttributeValue(PlayerAttributeType.Dexterity)
            };
        }
    }
}
