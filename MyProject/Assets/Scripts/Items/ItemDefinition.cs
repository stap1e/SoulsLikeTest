using UnityEngine;

namespace SoulsLike
{
    public abstract class ItemDefinition : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] protected string itemId;
        [SerializeField] protected string displayName;
        [SerializeField] protected string description;
        [SerializeField] protected Sprite icon;
        [SerializeField] protected GameObject worldPrefab;
        [SerializeField] protected ItemCategory category = ItemCategory.Misc;

        [Header("Inventory")]
        [SerializeField] protected int maxStack = 1;

        public string ItemId => string.IsNullOrWhiteSpace(itemId) ? name : itemId;
        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;
        public string Description => description;
        public Sprite Icon => icon;
        public GameObject WorldPrefab => worldPrefab;
        public ItemCategory Category => category;
        public int MaxStack => Mathf.Max(1, maxStack);
        public bool IsStackable => MaxStack > 1;

        protected virtual void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(itemId))
                itemId = name;

            if (string.IsNullOrWhiteSpace(displayName))
                displayName = name;

            maxStack = Mathf.Max(1, maxStack);
        }
    }
}
