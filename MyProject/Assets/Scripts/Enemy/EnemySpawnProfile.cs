using UnityEngine;

namespace SoulsLike
{
    public enum EnemySpawnStartMode
    {
        Disabled,
        SpawnOnStart,
        ManualOnly
    }

    public enum EnemyRestResetMode
    {
        None,
        RespawnIfDead,
        ResetOrRespawn
    }

    [CreateAssetMenu(fileName = "EnemySpawnProfile", menuName = "SoulsLike/Enemy Spawn Profile")]
    public class EnemySpawnProfile : ScriptableObject
    {
        [SerializeField] private GameObject enemyPrefab;
        [SerializeField] private EnemySpawnStartMode startMode = EnemySpawnStartMode.SpawnOnStart;
        [SerializeField] private EnemyRestResetMode restResetMode = EnemyRestResetMode.RespawnIfDead;
        [SerializeField] private bool parentSpawnedEnemyToPoint = true;
        [SerializeField] private bool destroyPreviousEnemyOnSpawn = true;
        [SerializeField] private bool autoCollectPatrolPointsFromChildren = true;
        [SerializeField] private float initialSpawnDelay;
        [SerializeField] private Vector3 localPositionOffset = Vector3.zero;
        [SerializeField] private Vector3 localEulerOffset = Vector3.zero;

        public GameObject EnemyPrefab => enemyPrefab;
        public EnemySpawnStartMode StartMode => startMode;
        public EnemyRestResetMode RestResetMode => restResetMode;
        public bool ParentSpawnedEnemyToPoint => parentSpawnedEnemyToPoint;
        public bool DestroyPreviousEnemyOnSpawn => destroyPreviousEnemyOnSpawn;
        public bool AutoCollectPatrolPointsFromChildren => autoCollectPatrolPointsFromChildren;
        public float InitialSpawnDelay => Mathf.Max(0f, initialSpawnDelay);
        public Vector3 LocalPositionOffset => localPositionOffset;
        public Vector3 LocalEulerOffset => localEulerOffset;
    }
}
