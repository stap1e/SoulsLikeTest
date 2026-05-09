using System.Collections;
using UnityEngine;

namespace SoulsLike
{
    public class EnemySpawnTrigger : MonoBehaviour, IResettableWorldObject
    {
        [Header("Spawn")]
        [SerializeField] private EnemySpawnGroup[] spawnGroups;
        [SerializeField] private float triggerDelay;
        [SerializeField] private bool triggerOnce = true;
        [SerializeField] private bool rearmOnRest = false;

        [Header("Visual Or Arena")]
        [SerializeField] private GameObject[] objectsToEnable;
        [SerializeField] private GameObject[] objectsToDisable;

        public bool HasTriggered { get; private set; }

        private Collider cachedTrigger;

        void Awake()
        {
            cachedTrigger = GetComponent<Collider>();
            UpdateTriggerColliderState();
        }

        void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player") || (triggerOnce && HasTriggered))
                return;

            if (triggerDelay <= 0f)
                TriggerNow();
            else
                StartCoroutine(TriggerAfterDelay(triggerDelay));
        }

        IEnumerator TriggerAfterDelay(float delay)
        {
            HasTriggered = true;
            UpdateTriggerColliderState();
            yield return new WaitForSeconds(delay);
            TriggerSpawnGroups();
        }

        [ContextMenu("Trigger Now")]
        public void TriggerNow()
        {
            if (triggerOnce && HasTriggered)
                return;

            HasTriggered = true;
            UpdateTriggerColliderState();
            TriggerSpawnGroups();
        }

        void TriggerSpawnGroups()
        {
            foreach (var target in objectsToEnable)
                if (target) target.SetActive(true);

            foreach (var target in objectsToDisable)
                if (target) target.SetActive(false);

            foreach (var group in spawnGroups)
                group?.SpawnAll();
        }

        void UpdateTriggerColliderState()
        {
            if (!cachedTrigger)
                return;

            cachedTrigger.enabled = !(triggerOnce && HasTriggered);
        }

        public void ResetState()
        {
            if (!rearmOnRest)
                return;

            StopAllCoroutines();
            HasTriggered = false;
            UpdateTriggerColliderState();
        }
    }
}
