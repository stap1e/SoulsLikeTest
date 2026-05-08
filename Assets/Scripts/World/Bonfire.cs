using UnityEngine;

namespace SoulsLike
{
    public class Bonfire : MonoBehaviour
    {
        [SerializeField] private bool isLit = true;
        [SerializeField] private float restDuration = 1.5f;
        [SerializeField] private GameObject fireEffect, unlitModel, litModel;

        public bool IsLit => isLit;
        public bool IsResting { get; private set; }
        private CheckpointManager cpm; private PlayerStats playerStats; private bool inRange;

        void Start() { cpm = FindObjectOfType<CheckpointManager>(); playerStats = FindObjectOfType<PlayerStats>(); UpdateVisuals(); }

        void Update()
        {
            if (!inRange || IsResting) return;
            var input = FindObjectOfType<PlayerInput>();
            if (input && input.InteractPressed) StartRest();
        }

        void StartRest()
        {
            IsResting = true;
            if (!isLit) { isLit = true; UpdateVisuals(); }
            cpm?.SetCheckpoint(transform.position, this);
            playerStats?.RestAtBonfire();
            Invoke(nameof(FinishRest), restDuration);
        }

        void FinishRest()
        {
            IsResting = false;
            foreach (var e in FindObjectsOfType<EnemyAI>())
            {
                var s = e.GetComponent<EnemyStats>();
                if (s && !s.IsDead) s.Health.HealToFull();
            }
        }

        void UpdateVisuals()
        {
            if (fireEffect) fireEffect.SetActive(isLit);
            if (litModel) litModel.SetActive(isLit);
            if (unlitModel) unlitModel.SetActive(!isLit);
        }

        void OnTriggerEnter(Collider o) { if (o.CompareTag("Player")) inRange = true; }
        void OnTriggerExit(Collider o) { if (o.CompareTag("Player")) inRange = false; }
    }
}
