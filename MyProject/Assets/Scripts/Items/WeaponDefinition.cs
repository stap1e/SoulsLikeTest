using UnityEngine;

namespace SoulsLike
{
    [CreateAssetMenu(fileName = "WeaponDefinition", menuName = "SoulsLike/Items/Weapon Definition")]
    public class WeaponDefinition : ItemDefinition
    {
        [Header("Weapon")]
        [SerializeField] private WeaponType weaponType = WeaponType.Sword;
        [SerializeField] private float baseDamage = 25f;
        [SerializeField] private float staminaCost = 18f;
        [SerializeField] private float attackRange = 1.8f;
        [SerializeField] private float attackAngle = 70f;
        [SerializeField] private float weight = 5f;

        [Header("Attribute Scaling")]
        [SerializeField] private float strengthScaling = 0.5f;
        [SerializeField] private float dexterityScaling = 0.3f;
        [SerializeField] private int requiredStrength = 10;
        [SerializeField] private int requiredDexterity = 10;

        [Header("Upgrade")]
        [SerializeField] private int maxUpgradeLevel = 5;
        [SerializeField] private float damagePerUpgradeLevel = 5f;
        [SerializeField] private UpgradeMaterialDefinition requiredUpgradeMaterial;
        [SerializeField] private int baseMaterialCost = 1;
        [SerializeField] private int materialCostPerLevel = 1;
        [SerializeField] private int baseRuneCost = 100;
        [SerializeField] private int runeCostPerLevel = 100;

        public WeaponType WeaponType => weaponType;
        public float BaseDamage => Mathf.Max(0f, baseDamage);
        public float StaminaCost => Mathf.Max(0f, staminaCost);
        public float AttackRange => Mathf.Max(0f, attackRange);
        public float AttackAngle => Mathf.Max(0f, attackAngle);
        public float Weight => Mathf.Max(0f, weight);
        public float StrengthScaling => Mathf.Max(0f, strengthScaling);
        public float DexterityScaling => Mathf.Max(0f, dexterityScaling);
        public int RequiredStrength => Mathf.Max(0, requiredStrength);
        public int RequiredDexterity => Mathf.Max(0, requiredDexterity);
        public int MaxUpgradeLevel => Mathf.Max(0, maxUpgradeLevel);
        public float DamagePerUpgradeLevel => Mathf.Max(0f, damagePerUpgradeLevel);
        public UpgradeMaterialDefinition RequiredUpgradeMaterial => requiredUpgradeMaterial;
        public int BaseMaterialCost => Mathf.Max(0, baseMaterialCost);
        public int MaterialCostPerLevel => Mathf.Max(0, materialCostPerLevel);
        public int BaseRuneCost => Mathf.Max(0, baseRuneCost);
        public int RuneCostPerLevel => Mathf.Max(0, runeCostPerLevel);

        public float GetDamageAtUpgradeLevel(int upgradeLevel)
        {
            upgradeLevel = Mathf.Clamp(upgradeLevel, 0, MaxUpgradeLevel);
            return Mathf.Max(0f, BaseDamage + DamagePerUpgradeLevel * upgradeLevel);
        }

        public bool CanUpgradeFromLevel(int currentLevel) => Mathf.Max(0, currentLevel) < MaxUpgradeLevel;

        public int GetMaterialCostForNextLevel(int currentLevel)
        {
            if (!CanUpgradeFromLevel(currentLevel))
                return 0;

            int nextLevel = Mathf.Max(0, currentLevel) + 1;
            return Mathf.Max(0, BaseMaterialCost + MaterialCostPerLevel * (nextLevel - 1));
        }

        public int GetRuneCostForNextLevel(int currentLevel)
        {
            if (!CanUpgradeFromLevel(currentLevel))
                return 0;

            int nextLevel = Mathf.Max(0, currentLevel) + 1;
            return Mathf.Max(0, BaseRuneCost + RuneCostPerLevel * (nextLevel - 1));
        }

        protected override void OnValidate()
        {
            base.OnValidate();
            category = ItemCategory.Weapon;
            maxStack = 1;
        }
    }
}
