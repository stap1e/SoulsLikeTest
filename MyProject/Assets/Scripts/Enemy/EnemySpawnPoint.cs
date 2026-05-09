using System.Collections;
using System.Linq;
using UnityEngine;

namespace SoulsLike
{
    public class EnemySpawnPoint : MonoBehaviour, IResettableWorldObject
    {
        [SerializeField] private EnemySpawnProfile profile;
        [SerializeField] private GameObject enemyPrefabOverride;
        [SerializeField] private Transform[] patrolPoints;
        [SerializeField] private bool useProfileSettings = true;
        [SerializeField] private bool autoCollectPatrolPointsFromChildren = true;
        [SerializeField] private EnemySpawnStartMode startModeOverride = EnemySpawnStartMode.SpawnOnStart;
        [SerializeField] private EnemyRestResetMode restResetModeOverride = EnemyRestResetMode.RespawnIfDead;
        [SerializeField] private bool parentSpawnedEnemyToPointOverride = true;
        [SerializeField] private bool destroyPreviousEnemyOnSpawnOverride = true;
        [SerializeField] private float initialSpawnDelayOverride;
        [SerializeField] private Vector3 localPositionOffsetOverride = Vector3.zero;
        [SerializeField] private Vector3 localEulerOffsetOverride = Vector3.zero;

        public EnemyStats CurrentEnemy { get; private set; }
        public bool HasLiveEnemy => CurrentEnemy && !CurrentEnemy.IsDead;

        void Awake() => RefreshPatrolPoints();

        void Start()
        {
            if (GetStartMode() != EnemySpawnStartMode.SpawnOnStart)
                return;

            float delay = GetInitialSpawnDelay();
            if (delay <= 0f)
                SpawnEnemy();
            else
                StartCoroutine(SpawnAfterDelay(delay));
        }

        IEnumerator SpawnAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            SpawnEnemy();
        }

        [ContextMenu("Spawn Enemy")]
        public EnemyStats SpawnEnemy()
        {
            RefreshPatrolPoints();

            var prefab = GetEnemyPrefab();
            if (!prefab) return null;

            if (HasLiveEnemy && !ShouldDestroyPreviousEnemyOnSpawn())
                return CurrentEnemy;

            if (CurrentEnemy)
                Destroy(CurrentEnemy.gameObject);

            Transform parent = ShouldParentToPoint() ? transform : null;
            GameObject instance = Instantiate(prefab, GetSpawnPosition(), GetSpawnRotation(), parent);
            CurrentEnemy = instance.GetComponent<EnemyStats>();
            if (CurrentEnemy)
            {
                var ai = CurrentEnemy.GetComponent<EnemyAI>();
                ai?.ConfigurePatrolPoints(patrolPoints);
            }

            return CurrentEnemy;
        }

        public void ResetState()
        {
            switch (GetRestResetMode())
            {
                case EnemyRestResetMode.None:
                    return;
                case EnemyRestResetMode.RespawnIfDead:
                    if (!HasLiveEnemy) SpawnEnemy();
                    return;
                case EnemyRestResetMode.ResetOrRespawn:
                    if (HasLiveEnemy) CurrentEnemy.ResetState();
                    else SpawnEnemy();
                    return;
            }
        }

        [ContextMenu("Refresh Patrol Points")]
        public void RefreshPatrolPoints()
        {
            if (!ShouldAutoCollectPatrolPoints())
                return;

            patrolPoints = GetComponentsInChildren<EnemyPatrolPoint>(true)
                .Where(point => point && point.transform != transform)
                .OrderBy(point => point.Order)
                .Select(point => point.transform)
                .ToArray();
        }

        public Vector3 GetSpawnPosition() => transform.TransformPoint(GetLocalPositionOffset());
        public Quaternion GetSpawnRotation() => transform.rotation * Quaternion.Euler(GetLocalEulerOffset());

        GameObject GetEnemyPrefab() => enemyPrefabOverride ? enemyPrefabOverride : profile ? profile.EnemyPrefab : null;
        EnemySpawnStartMode GetStartMode() => useProfileSettings && profile ? profile.StartMode : startModeOverride;
        EnemyRestResetMode GetRestResetMode() => useProfileSettings && profile ? profile.RestResetMode : restResetModeOverride;
        bool ShouldParentToPoint() => useProfileSettings && profile ? profile.ParentSpawnedEnemyToPoint : parentSpawnedEnemyToPointOverride;
        bool ShouldDestroyPreviousEnemyOnSpawn() => useProfileSettings && profile ? profile.DestroyPreviousEnemyOnSpawn : destroyPreviousEnemyOnSpawnOverride;
        bool ShouldAutoCollectPatrolPoints() => useProfileSettings && profile ? profile.AutoCollectPatrolPointsFromChildren : autoCollectPatrolPointsFromChildren;
        float GetInitialSpawnDelay() => useProfileSettings && profile ? profile.InitialSpawnDelay : Mathf.Max(0f, initialSpawnDelayOverride);
        Vector3 GetLocalPositionOffset() => useProfileSettings && profile ? profile.LocalPositionOffset : localPositionOffsetOverride;
        Vector3 GetLocalEulerOffset() => useProfileSettings && profile ? profile.LocalEulerOffset : localEulerOffsetOverride;

        void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.8f, 0.2f, 1f, 0.7f);
            Gizmos.DrawWireSphere(GetSpawnPosition() + Vector3.up, 0.45f);
            Gizmos.DrawLine(GetSpawnPosition(), GetSpawnPosition() + GetSpawnRotation() * Vector3.forward * 1.2f);
        }
    }
}
