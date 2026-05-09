using UnityEngine;

namespace SoulsLike
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(EnemyStats))]
    public class EnemyLootDropper : MonoBehaviour
    {
        [SerializeField] private EnemyLootTable lootTable;
        [SerializeField] private Transform dropOrigin;
        [SerializeField] private Vector3 dropOffset = Vector3.up * 0.5f;

        EnemyStats enemyStats;
        bool hasDroppedThisLife;

        void Awake()
        {
            enemyStats = GetComponent<EnemyStats>();
            if (enemyStats)
                enemyStats.OnDeath += HandleDeath;
        }

        void OnDestroy()
        {
            if (enemyStats)
                enemyStats.OnDeath -= HandleDeath;
        }

        void HandleDeath()
        {
            if (hasDroppedThisLife || !lootTable)
                return;

            hasDroppedThisLife = true;
            Vector3 origin = dropOrigin ? dropOrigin.position : transform.position + dropOffset;

            int runes = lootTable.RollRunes();
            if (runes > 0)
                WorldPickup.SpawnRunes(runes, origin + GetRandomHorizontalOffset(0.35f));

            var entries = lootTable.ItemDrops;
            if (entries == null)
                return;

            foreach (var entry in entries)
            {
                if (entry == null || !entry.Item)
                    continue;

                int quantity = entry.RollQuantity();
                if (quantity <= 0)
                    continue;

                WorldPickup.SpawnItem(entry.Item, quantity, origin + GetRandomHorizontalOffset(0.45f));
            }
        }

        static Vector3 GetRandomHorizontalOffset(float radius)
        {
            Vector2 offset = Random.insideUnitCircle * radius;
            return new Vector3(offset.x, 0f, offset.y);
        }
    }
}
