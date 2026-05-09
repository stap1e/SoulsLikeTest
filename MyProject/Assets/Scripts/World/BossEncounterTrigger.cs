using System;
using System.Collections;
using UnityEngine;

namespace SoulsLike
{
    public class BossEncounterTrigger : MonoBehaviour, IResettableWorldObject, IPersistentWorldObject
    {
        [Header("Boss")]
        [SerializeField] private EnemyStats boss;
        [SerializeField] private EnemySpawnPoint bossSpawnPoint;
        [SerializeField] private EnemySpawnGroup[] encounterSpawnGroups;
        [SerializeField] private float triggerDelay;

        [Header("Arena")]
        [SerializeField] private GameObject[] arenaBlockers;
        [SerializeField] private GameObject[] objectsToEnableOnStart;
        [SerializeField] private GameObject[] objectsToDisableOnStart;

        [Header("Victory")]
        [SerializeField] private GameObject victoryReward;
        [SerializeField] private GameObject postBossBonfire;
        [SerializeField] private GameObject[] objectsToEnableOnVictory;
        [SerializeField] private GameObject[] objectsToDisableOnVictory;

        [Header("Reset")]
        [SerializeField] private bool triggerOnce = true;
        [SerializeField] private bool rearmOnRest;

        public bool HasTriggered { get; private set; }
        public bool EncounterStarted { get; private set; }
        public bool BossDefeated { get; private set; }

        private Collider cachedTrigger;
        private EnemyStats registeredBoss;
        private bool hasInitialized;

        void Awake()
        {
            cachedTrigger = GetComponent<Collider>();
            RefreshPresentationState();
            RegisterBoss(boss);
            UpdateTriggerColliderState();
            hasInitialized = true;
        }

        public void ConfigureLegacyArenaController(
            EnemyStats legacyBoss,
            GameObject[] legacyArenaBlockers,
            GameObject legacyVictoryReward,
            GameObject legacyPostBossBonfire)
        {
            boss = legacyBoss;
            bossSpawnPoint = null;
            encounterSpawnGroups = Array.Empty<EnemySpawnGroup>();
            triggerDelay = 0f;

            arenaBlockers = legacyArenaBlockers;
            objectsToEnableOnStart = Array.Empty<GameObject>();
            objectsToDisableOnStart = Array.Empty<GameObject>();

            victoryReward = legacyVictoryReward;
            postBossBonfire = legacyPostBossBonfire;
            objectsToEnableOnVictory = Array.Empty<GameObject>();
            objectsToDisableOnVictory = Array.Empty<GameObject>();

            triggerOnce = true;
            rearmOnRest = false;

            if (!hasInitialized)
                return;

            RefreshPresentationState();
            RegisterBoss(boss);
            UpdateTriggerColliderState();
        }

        void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player") || EncounterStarted || BossDefeated || (triggerOnce && HasTriggered))
                return;

            if (triggerDelay <= 0f)
                TriggerEncounterNow();
            else
                StartCoroutine(TriggerEncounterAfterDelay(triggerDelay));
        }

        IEnumerator TriggerEncounterAfterDelay(float delay)
        {
            HasTriggered = true;
            UpdateTriggerColliderState();
            yield return new WaitForSeconds(delay);
            BeginEncounter();
        }

        [ContextMenu("Trigger Encounter Now")]
        public void TriggerEncounterNow()
        {
            if (EncounterStarted || BossDefeated || (triggerOnce && HasTriggered))
                return;

            HasTriggered = true;
            UpdateTriggerColliderState();
            BeginEncounter();
        }

        void BeginEncounter()
        {
            if (EncounterStarted || BossDefeated)
                return;

            EncounterStarted = true;
            RefreshPresentationState();

            if (encounterSpawnGroups != null)
            {
                foreach (var group in encounterSpawnGroups)
                    group?.SpawnAll();
            }

            if (bossSpawnPoint)
                RegisterBoss(bossSpawnPoint.SpawnEnemy());
            else
                RegisterBoss(boss);
        }

        void HandleBossDeath()
        {
            BossDefeated = true;
            EncounterStarted = false;
            RefreshPresentationState();
            UpdateTriggerColliderState();
        }

        void RegisterBoss(EnemyStats candidate)
        {
            if (registeredBoss)
                registeredBoss.OnDeath -= HandleBossDeath;

            registeredBoss = candidate;
            boss = candidate;

            if (registeredBoss)
                registeredBoss.OnDeath += HandleBossDeath;
        }

        void SetArenaState(bool active)
        {
            if (arenaBlockers == null)
                return;

            foreach (var blocker in arenaBlockers)
                if (blocker) blocker.SetActive(active);
        }

        void SetObjectsActive(GameObject[] targets, bool active)
        {
            if (targets == null)
                return;

            foreach (var target in targets)
                if (target) target.SetActive(active);
        }

        void RefreshPresentationState()
        {
            if (BossDefeated)
            {
                SetArenaState(false);
                SetObjectsActive(objectsToEnableOnStart, true);
                SetObjectsActive(objectsToDisableOnStart, false);
                SetObjectsActive(objectsToEnableOnVictory, true);
                SetObjectsActive(objectsToDisableOnVictory, false);
                if (victoryReward) victoryReward.SetActive(true);
                if (postBossBonfire) postBossBonfire.SetActive(true);
                return;
            }

            if (EncounterStarted)
            {
                SetArenaState(true);
                SetObjectsActive(objectsToEnableOnStart, true);
                SetObjectsActive(objectsToDisableOnStart, false);
                SetObjectsActive(objectsToEnableOnVictory, false);
                SetObjectsActive(objectsToDisableOnVictory, true);
                if (victoryReward) victoryReward.SetActive(false);
                if (postBossBonfire) postBossBonfire.SetActive(false);
                return;
            }

            SetArenaState(false);
            SetObjectsActive(objectsToEnableOnStart, false);
            SetObjectsActive(objectsToDisableOnStart, true);
            SetObjectsActive(objectsToEnableOnVictory, false);
            SetObjectsActive(objectsToDisableOnVictory, true);
            if (victoryReward) victoryReward.SetActive(false);
            if (postBossBonfire) postBossBonfire.SetActive(false);
        }

        void UpdateTriggerColliderState()
        {
            if (!cachedTrigger)
                return;

            cachedTrigger.enabled = !EncounterStarted && !BossDefeated && !(triggerOnce && HasTriggered);
        }

        public void ResetState()
        {
            if (BossDefeated)
                return;

            StopAllCoroutines();
            EncounterStarted = false;

            if (rearmOnRest)
                HasTriggered = false;

            RefreshPresentationState();
            UpdateTriggerColliderState();
        }

        void OnDestroy()
        {
            if (registeredBoss)
                registeredBoss.OnDeath -= HandleBossDeath;
        }

        public string CapturePersistentState()
        {
            return JsonUtility.ToJson(new BossEncounterPersistentState
            {
                hasTriggered = HasTriggered,
                bossDefeated = BossDefeated
            });
        }

        public void RestorePersistentState(string stateJson)
        {
            if (string.IsNullOrWhiteSpace(stateJson))
                return;

            var state = JsonUtility.FromJson<BossEncounterPersistentState>(stateJson);
            if (state == null)
                return;

            StopAllCoroutines();
            HasTriggered = state.hasTriggered;
            EncounterStarted = false;
            BossDefeated = state.bossDefeated;
            RefreshPresentationState();
            UpdateTriggerColliderState();
        }

        [Serializable]
        class BossEncounterPersistentState
        {
            public bool hasTriggered;
            public bool bossDefeated;
        }
    }
}
