using UnityEngine;

namespace SoulsLike
{
    [CreateAssetMenu(fileName = "PlayerProgressionConfig", menuName = "SoulsLike/Progression/Player Progression Config")]
    public class PlayerProgressionConfig : ScriptableObject
    {
        [Header("Initial State")]
        [SerializeField] private int initialLevel = 1;
        [SerializeField] private int initialRunes;
        [SerializeField] private int initialUnspentAttributePoints;
        [SerializeField] private int initialVigor = 10;
        [SerializeField] private int initialEndurance = 10;
        [SerializeField] private int initialStrength = 10;
        [SerializeField] private int initialDexterity = 10;

        [Header("Derived Stats")]
        [SerializeField] private float baseMaxHealth;
        [SerializeField] private float maxHealthPerVigor = 10f;
        [SerializeField] private float baseMaxStamina;
        [SerializeField] private float maxStaminaPerEndurance = 10f;

        [Header("Leveling")]
        [SerializeField] private int attributePointsPerLevel = 1;
        [SerializeField] private LevelCostTable levelCostTable;

        public PlayerProgressionState CreateInitialState()
        {
            var state = new PlayerProgressionState
            {
                CurrentLevel = Mathf.Max(1, initialLevel),
                CurrentRunes = Mathf.Max(0, initialRunes),
                UnspentAttributePoints = Mathf.Max(0, initialUnspentAttributePoints)
            };

            state.SetAttributeValue(PlayerAttributeType.Vigor, initialVigor);
            state.SetAttributeValue(PlayerAttributeType.Endurance, initialEndurance);
            state.SetAttributeValue(PlayerAttributeType.Strength, initialStrength);
            state.SetAttributeValue(PlayerAttributeType.Dexterity, initialDexterity);
            return state;
        }

        public PlayerDerivedStats Evaluate(PlayerProgressionState state)
        {
            state ??= CreateInitialState();
            state.EnsureAllAttributes();

            return new PlayerDerivedStats
            {
                MaxHealth = baseMaxHealth + state.GetAttributeValue(PlayerAttributeType.Vigor) * maxHealthPerVigor,
                MaxStamina = baseMaxStamina + state.GetAttributeValue(PlayerAttributeType.Endurance) * maxStaminaPerEndurance,
                Strength = state.GetAttributeValue(PlayerAttributeType.Strength),
                Dexterity = state.GetAttributeValue(PlayerAttributeType.Dexterity)
            };
        }

        public int GetLevelUpCost(int currentLevel)
        {
            if (levelCostTable)
                return levelCostTable.GetCostForLevel(currentLevel);

            return Mathf.Max(1, currentLevel * 100);
        }

        public int AttributePointsPerLevel => Mathf.Max(1, attributePointsPerLevel);
    }
}
