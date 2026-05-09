using System.Collections.Generic;
using UnityEngine;

namespace SoulsLike
{
    [CreateAssetMenu(fileName = "ItemDatabase", menuName = "SoulsLike/Items/Item Database")]
    public class ItemDatabase : ScriptableObject
    {
        [SerializeField] private ItemDefinition[] items;

        Dictionary<string, ItemDefinition> lookup;

        public ItemDefinition[] Items => items;

        public ItemDefinition GetItem(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
                return null;

            EnsureLookup();
            lookup.TryGetValue(itemId, out var item);
            return item;
        }

        public T GetItem<T>(string itemId) where T : ItemDefinition => GetItem(itemId) as T;

        void OnEnable() => lookup = null;
        void OnValidate() => lookup = null;

        void EnsureLookup()
        {
            if (lookup != null)
                return;

            lookup = new Dictionary<string, ItemDefinition>();
            if (items == null)
                return;

            foreach (var item in items)
            {
                if (!item || string.IsNullOrWhiteSpace(item.ItemId) || lookup.ContainsKey(item.ItemId))
                    continue;

                lookup.Add(item.ItemId, item);
            }
        }
    }
}
