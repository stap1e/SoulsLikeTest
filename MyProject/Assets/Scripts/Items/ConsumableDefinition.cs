using UnityEngine;

namespace SoulsLike
{
    [CreateAssetMenu(fileName = "ConsumableDefinition", menuName = "SoulsLike/Items/Consumable Definition")]
    public class ConsumableDefinition : ItemDefinition
    {
        [Header("Consumable")]
        [SerializeField] private ConsumableEffectType effectType = ConsumableEffectType.RestoreHealth;
        [SerializeField] private float effectValue = 50f;
        [SerializeField] private bool canUseInCombat = true;

        public ConsumableEffectType EffectType => effectType;
        public float EffectValue => effectValue;
        public bool CanUseInCombat => canUseInCombat;

        protected override void OnValidate()
        {
            base.OnValidate();
            category = ItemCategory.Consumable;
            maxStack = Mathf.Max(1, maxStack);
        }
    }
}
