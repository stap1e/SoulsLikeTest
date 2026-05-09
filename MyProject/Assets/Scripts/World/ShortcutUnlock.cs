using System;
using UnityEngine;

namespace SoulsLike
{
    public class ShortcutUnlock : MonoBehaviour, IPersistentWorldObject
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
            ApplyUnlockedState();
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

        public string CapturePersistentState() => JsonUtility.ToJson(new ShortcutUnlockPersistentState { isUnlocked = IsUnlocked });

        public void RestorePersistentState(string stateJson)
        {
            if (string.IsNullOrWhiteSpace(stateJson))
                return;

            var state = JsonUtility.FromJson<ShortcutUnlockPersistentState>(stateJson);
            if (state == null)
                return;

            IsUnlocked = state.isUnlocked;
            if (IsUnlocked)
            {
                playerInRange = false;
                ApplyUnlockedState();
            }
        }

        void ApplyUnlockedState()
        {
            foreach (var target in objectsToEnable) if (target) target.SetActive(true);
            foreach (var target in objectsToDisable) if (target) target.SetActive(false);
        }

        [Serializable]
        class ShortcutUnlockPersistentState
        {
            public bool isUnlocked;
        }
    }
}
