using UnityEngine;

namespace SoulsLike
{
    public class EnemySpawnGroup : MonoBehaviour, IResettableWorldObject
    {
        [SerializeField] private bool autoCollectChildSpawnPoints = true;
        [SerializeField] private bool spawnAllOnStart;
        [SerializeField] private EnemySpawnPoint[] spawnPoints;

        void Awake() { RefreshSpawnPoints(); }

        void Start() { if (spawnAllOnStart) SpawnAll(); }

        [ContextMenu("Spawn All")]
        public void SpawnAll()
        {
            RefreshSpawnPoints();
            foreach (var point in spawnPoints) point?.SpawnEnemy();
        }

        public void ResetState()
        {
            RefreshSpawnPoints();
            foreach (var point in spawnPoints) point?.ResetState();
        }

        [ContextMenu("Refresh Spawn Points")]
        public void RefreshSpawnPoints()
        {
            if (autoCollectChildSpawnPoints)
                spawnPoints = GetComponentsInChildren<EnemySpawnPoint>(true);
        }
    }
}
