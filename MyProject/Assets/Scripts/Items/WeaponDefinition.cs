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

        protected override void OnValidate()
        {
            base.OnValidate();
            category = ItemCategory.Weapon;
            maxStack = 1;
        }
    }
}
