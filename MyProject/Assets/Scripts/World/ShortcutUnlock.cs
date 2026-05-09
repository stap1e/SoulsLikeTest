using UnityEngine;

namespace SoulsLike
{
    public class ShortcutUnlock : MonoBehaviour
    {
        [SerializeField] private string promptText = "Open Shortcut";
        [SerializeField] private GameObject[] objectsToEnable;
        [SerializeField] private GameObject[] objectsToDisable;

        public bool IsUnlocked { get; private set; }

        private PlayerInput playerInput;
        private UIManager uiManager;
        private bool playerInRange;

        void Start()
        {
            playerInput = FindObjectOfType<PlayerInput>();
            uiManager = FindObjectOfType<UIManager>();
        }

        void Update()
        {
            if (!playerInRange || IsUnlocked || !playerInput) return;
            if (playerInput.InteractPressed) Unlock();
        }

        void Unlock()
        {
            IsUnlocked = true;
            foreach (var target in objectsToEnable) if (target) target.SetActive(true);
            foreach (var target in objectsToDisable) if (target) target.SetActive(false);
            uiManager?.HideInteract();
        }

        void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player") || IsUnlocked) return;
            playerInRange = true;
            uiManager?.ShowInteract($"{promptText} [E]");
        }

        void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            playerInRange = false;
            uiManager?.HideInteract();
        }
    }
}