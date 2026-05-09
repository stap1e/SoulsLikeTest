using System;
using UnityEngine;

namespace SoulsLike
{
    [Serializable]
    public class LootDropEntry
    {
        [SerializeField] private ItemDefinition item;
        [SerializeField] private int minQuantity = 1;
        [SerializeField] private int maxQuantity = 1;
        [SerializeField] [Range(0f, 1f)] private float dropChance = 1f;

        public ItemDefinition Item => item;
        public int MinQuantity => Mathf.Max(1, minQuantity);
        public int MaxQuantity => Mathf.Max(MinQuantity, maxQuantity);
        public float DropChance => Mathf.Clamp01(dropChance);

        public int RollQuantity()
        {
            if (!item || UnityEngine.Random.value > DropChance)
                return 0;

            return UnityEngine.Random.Range(MinQuantity, MaxQuantity + 1);
        }
    }
}
