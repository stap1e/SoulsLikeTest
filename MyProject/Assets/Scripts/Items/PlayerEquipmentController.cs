using UnityEngine;

namespace SoulsLike
{
    [DisallowMultipleComponent]
    public class PlayerEquipmentController : MonoBehaviour
    {
        [Header("Defaults")]
        [SerializeField] private WeaponDefinition defaultUnarmedWeapon;

        [Header("Loadout")]
        [SerializeField] private WeaponDefinition rightHandWeapon;
        [SerializeField] private WeaponDefinition leftHandWeapon;

        [Header("Heavy Attack Multipliers")]
        [SerializeField] private float heavyDamageMultiplier = 1.8f;
        [SerializeField] private float heavyStaminaMultiplier = 1.9f;
        [SerializeField] private float heavyRangeMultiplier = 1.15f;
        [SerializeField] private float heavyAngleMultiplier = 0.7f;

        PlayerProgressionController progression;
        PlayerInventoryLoadoutController loadout;

        void Awake()
        {
            progression = GetComponent<PlayerProgressionController>();
            loadout = GetComponent<PlayerInventoryLoadoutController>();
        }

        public WeaponDefinition RightHandWeapon => rightHandWeapon ? rightHandWeapon : defaultUnarmedWeapon;
        public WeaponDefinition LeftHandWeapon => leftHandWeapon;

        public void EquipRightHandWeapon(WeaponDefinition weapon) => rightHandWeapon = weapon;
        public void EquipLeftHandWeapon(WeaponDefinition weapon) => leftHandWeapon = weapon;
        public void UnequipRightHandWeapon() => rightHandWeapon = null;
        public void UnequipLeftHandWeapon() => leftHandWeapon = null;

        public WeaponRuntimeStats GetRightHandWeaponStats() => BuildStats(RightHandWeapon, loadout ? loadout.GetEquippedRightHandUpgradeLevel() : 0);
        public WeaponRuntimeStats GetLeftHandWeaponStats() => BuildStats(LeftHandWeapon, 0);

        WeaponRuntimeStats BuildStats(WeaponDefinition definition, int upgradeLevel)
        {
            if (!progression)
                progression = GetComponent<PlayerProgressionController>();

            if (!loadout)
                loadout = GetComponent<PlayerInventoryLoadoutController>();

            int strength = progression ? progression.GetAttributeValue(PlayerAttributeType.Strength) : 0;
            int dexterity = progression ? progression.GetAttributeValue(PlayerAttributeType.Dexterity) : 0;

            float baseDamage = definition ? definition.GetDamageAtUpgradeLevel(upgradeLevel) : 25f;
            float staminaCost = definition ? definition.StaminaCost : 18f;
            float range = definition ? definition.AttackRange : 1.8f;
            float angle = definition ? definition.AttackAngle : 70f;
            int requiredStrength = definition ? definition.RequiredStrength : 0;
            int requiredDexterity = definition ? definition.RequiredDexterity : 0;
            bool meetsRequirements = strength >= requiredStrength && dexterity >= requiredDexterity;

            float scalingBonus = 0f;
            if (definition)
                scalingBonus = strength * definition.StrengthScaling + dexterity * definition.DexterityScaling;

            float effectiveDamage = Mathf.Max(0f, baseDamage + scalingBonus);
            if (!meetsRequirements)
                effectiveDamage *= 0.7f;

            return new WeaponRuntimeStats
            {
                Definition = definition,
                UpgradeLevel = Mathf.Max(0, upgradeLevel),
                LightDamage = effectiveDamage,
                LightStaminaCost = Mathf.Max(0f, staminaCost),
                LightRange = Mathf.Max(0f, range),
                LightAngle = Mathf.Max(0f, angle),
                HeavyDamage = Mathf.Max(0f, effectiveDamage * heavyDamageMultiplier),
                HeavyStaminaCost = Mathf.Max(0f, staminaCost * heavyStaminaMultiplier),
                HeavyRange = Mathf.Max(0f, range * heavyRangeMultiplier),
                HeavyAngle = Mathf.Max(0f, angle * heavyAngleMultiplier),
                StrengthRequirement = requiredStrength,
                DexterityRequirement = requiredDexterity,
                MeetsRequirements = meetsRequirements
            };
        }
    }
}
