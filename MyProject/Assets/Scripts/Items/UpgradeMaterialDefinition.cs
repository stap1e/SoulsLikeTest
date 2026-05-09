using UnityEngine;

namespace SoulsLike
{
    [CreateAssetMenu(fileName = "UpgradeMaterialDefinition", menuName = "SoulsLike/Items/Upgrade Material Definition")]
    public class UpgradeMaterialDefinition : ItemDefinition
    {
        [Header("Upgrade Material")]
        [SerializeField] private int materialTier = 1;
        [SerializeField] private int upgradeValue = 1;
        [SerializeField] private string[] applicableWeaponTags;

        public int MaterialTier => Mathf.Max(1, materialTier);
        public int UpgradeValue => Mathf.Max(1, upgradeValue);
        public string[] ApplicableWeaponTags => applicableWeaponTags;

        protected override void OnValidate()
        {
            base.OnValidate();
            category = ItemCategory.UpgradeMaterial;
            maxStack = Mathf.Max(1, maxStack);
        }
    }
}
