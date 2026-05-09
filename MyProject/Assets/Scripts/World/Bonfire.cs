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
        private CheckpointManager cpm; private PlayerStats playerStats; private PlayerInput playerInput; private bool inRange;

        void Start()
        {
            cpm = FindObjectOfType<CheckpointManager>();
            playerStats = FindObjectOfType<PlayerStats>();
            playerInput = playerStats ? playerStats.GetComponent<PlayerInput>() : FindObjectOfType<PlayerInput>();
            UpdateVisuals();
        }

        void Update()
        {
            if (!inRange || IsResting) return;
            if (playerInput && playerInput.InteractPressed) StartRest();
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
            foreach (var behaviour in FindObjectsOfType<MonoBehaviour>(true))
            {
                if (behaviour is IResettableWorldObject resettable)
                    resettable.ResetState();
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