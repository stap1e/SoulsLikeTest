using System;
using UnityEngine;

namespace SoulsLike
{
    [Obsolete("BossArenaController 已废弃，请改用 BossEncounterTrigger。", false)]
    [DisallowMultipleComponent]
    public class BossArenaController : MonoBehaviour, IResettableWorldObject
    {
        [SerializeField] private EnemyStats boss;
        [SerializeField] private GameObject[] arenaBlockers;
        [SerializeField] private GameObject victoryReward;
        [SerializeField] private GameObject postBossBonfire;

        private BossEncounterTrigger encounterTrigger;

        void Awake()
        {
            EnsureEncounterTrigger();
            ApplyLegacyConfiguration();
        }

        void Reset()
        {
            EnsureEncounterTrigger();
            ApplyLegacyConfiguration();
        }

        void OnValidate()
        {
            EnsureEncounterTrigger();
            ApplyLegacyConfiguration();
        }

        public bool EncounterStarted => encounterTrigger && encounterTrigger.EncounterStarted;
        public bool BossDefeated => encounterTrigger && encounterTrigger.BossDefeated;

        public void ResetState()
        {
            if (encounterTrigger)
                encounterTrigger.ResetState();
        }

        void EnsureEncounterTrigger()
        {
            if (!encounterTrigger)
                encounterTrigger = GetComponent<BossEncounterTrigger>();

            if (!encounterTrigger)
                encounterTrigger = gameObject.AddComponent<BossEncounterTrigger>();
        }

        void ApplyLegacyConfiguration()
        {
            if (!encounterTrigger)
                return;

            encounterTrigger.ConfigureLegacyArenaController(
                boss,
                arenaBlockers,
                victoryReward,
                postBossBonfire);
        }
    }
}
