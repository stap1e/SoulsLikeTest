using UnityEngine;

namespace SoulsLike
{
    public class BossArenaController : MonoBehaviour, IResettableWorldObject
    {
        [SerializeField] private EnemyStats boss;
        [SerializeField] private GameObject[] arenaBlockers;
        [SerializeField] private GameObject victoryReward;
        [SerializeField] private GameObject postBossBonfire;

        public bool EncounterStarted { get; private set; }
        public bool BossDefeated { get; private set; }

        void Awake()
        {
            if (boss) boss.OnDeath += HandleBossDeath;
            SetBlockersActive(false);
            if (victoryReward) victoryReward.SetActive(false);
            if (postBossBonfire) postBossBonfire.SetActive(false);
        }

        void OnTriggerEnter(Collider other)
        {
            if (EncounterStarted || BossDefeated || !other.CompareTag("Player")) return;
            EncounterStarted = true;
            SetBlockersActive(true);
        }

        void HandleBossDeath()
        {
            BossDefeated = true;
            EncounterStarted = false;
            SetBlockersActive(false);
            if (victoryReward) victoryReward.SetActive(true);
            if (postBossBonfire) postBossBonfire.SetActive(true);
        }

        public void ResetState()
        {
            if (BossDefeated) return;
            EncounterStarted = false;
            SetBlockersActive(false);
            if (victoryReward) victoryReward.SetActive(false);
            if (postBossBonfire) postBossBonfire.SetActive(false);
        }

        void SetBlockersActive(bool active)
        {
            foreach (var blocker in arenaBlockers)
                if (blocker) blocker.SetActive(active);
        }

        void OnDestroy() { if (boss) boss.OnDeath -= HandleBossDeath; }
    }
}