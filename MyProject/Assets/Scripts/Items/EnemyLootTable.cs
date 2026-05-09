using UnityEngine;

namespace SoulsLike
{
    [CreateAssetMenu(fileName = "EnemyLootTable", menuName = "SoulsLike/Items/Enemy Loot Table")]
    public class EnemyLootTable : ScriptableObject
    {
        [Header("Rune Drop")]
        [SerializeField] private int minRunes;
        [SerializeField] private int maxRunes;

        [Header("Item Drops")]
        [SerializeField] private LootDropEntry[] itemDrops;

        public LootDropEntry[] ItemDrops => itemDrops;

        public int RollRunes()
        {
            int min = Mathf.Max(0, minRunes);
            int max = Mathf.Max(min, maxRunes);
            return Random.Range(min, max + 1);
        }
    }
}
