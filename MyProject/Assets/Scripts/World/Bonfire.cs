using System;
using UnityEngine;

namespace SoulsLike
{
    public class Bonfire : MonoBehaviour, IPersistentWorldObject
    {
        [SerializeField] private bool isLit = true;
        [SerializeField] private float restDuration = 1.5f;
        [SerializeField] private GameObject fireEffect, unlitModel, litModel;

        public bool IsLit => isLit;
        public bool IsResting { get; private set; }
        private CheckpointManager cpm; private PlayerStats playerStats; private PlayerInput playerInput; private PlayerProgressionController progression; private PlayerInventoryLoadoutController loadout; private UIManager uiManager; private bool inRange;

        void Start()
        {
            cpm = FindObjectOfType<CheckpointManager>();
            playerStats = FindObjectOfType<PlayerStats>();
            playerInput = playerStats ? playerStats.GetComponent<PlayerInput>() : FindObjectOfType<PlayerInput>();
            progression = playerStats ? playerStats.GetComponent<PlayerProgressionController>() : FindObjectOfType<PlayerProgressionController>();
            loadout = playerStats ? playerStats.GetComponent<PlayerInventoryLoadoutController>() : FindObjectOfType<PlayerInventoryLoadoutController>();
            uiManager = FindObjectOfType<UIManager>();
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

            SaveService.Instance?.SaveToActiveSlot();
            if (inRange)
                uiManager?.OpenBonfireMenu(this);
        }

        void UpdateVisuals()
        {
            if (fireEffect) fireEffect.SetActive(isLit);
            if (litModel) litModel.SetActive(isLit);
            if (unlitModel) unlitModel.SetActive(!isLit);
        }

        void OnTriggerEnter(Collider o) { if (o.CompareTag("Player")) inRange = true; }
        void OnTriggerExit(Collider o)
        {
            if (!o.CompareTag("Player"))
                return;

            inRange = false;
            if (uiManager && uiManager.IsBonfireMenuOpen)
                uiManager.CloseBonfireMenu();
        }

        public bool CanUseBonfireServices() => inRange && !IsResting && progression != null;

        public int GetLevelUpCost() => progression ? progression.GetLevelUpCost() : 0;

        public bool CanLevelUpPlayer() => CanUseBonfireServices() && progression.CanLevelUp();

        public bool TryLevelUpPlayer()
        {
            if (!CanUseBonfireServices())
                return false;

            bool success = progression.TryLevelUp();
            if (success)
                SaveService.Instance?.SaveToActiveSlot();

            return success;
        }

        public bool TryIncreaseAttribute(PlayerAttributeType attribute)
        {
            if (!CanUseBonfireServices())
                return false;

            bool success = progression.TryIncreaseAttribute(attribute);
            if (success)
                SaveService.Instance?.SaveToActiveSlot();

            return success;
        }

        public int GetCurrentRunes() => progression ? progression.CurrentRunes : 0;
        public int GetCurrentLevel() => progression ? progression.CurrentLevel : 1;
        public int GetUnspentAttributePoints() => progression ? progression.UnspentAttributePoints : 0;
        public int GetCurrentAttributeValue(PlayerAttributeType attribute) => progression ? progression.GetAttributeValue(attribute) : 0;
        public string[] GetRightHandWeaponOptions() => loadout ? loadout.GetRightHandWeaponOptionLabels() : Array.Empty<string>();
        public string[] GetQuickConsumableOptions() => loadout ? loadout.GetQuickConsumableOptionLabels() : Array.Empty<string>();
        public string GetEquippedRightHandSummary() => loadout ? loadout.GetEquippedRightHandSummary() : "Right Hand: Unavailable";
        public string GetQuickConsumableSummary() => loadout ? loadout.GetQuickConsumableSummary() : "Quick Item: Unavailable";
        public string GetUpgradeSummary() => loadout ? loadout.GetEquippedWeaponUpgradeSummary() : "Upgrade: Unavailable";
        public bool CanUpgradeEquippedWeapon() => CanUseBonfireServices() && loadout != null && loadout.CanUpgradeEquippedRightHand();

        public bool TryEquipRightHandWeaponByIndex(int index)
        {
            if (!CanUseBonfireServices() || !loadout)
                return false;

            bool success = loadout.TryEquipRightHandByOptionIndex(index);
            if (success)
                SaveService.Instance?.SaveToActiveSlot();

            return success;
        }

        public bool TryAssignQuickConsumableByIndex(int index)
        {
            if (!CanUseBonfireServices() || !loadout)
                return false;

            bool success = loadout.TryAssignQuickConsumableByOptionIndex(index);
            if (success)
                SaveService.Instance?.SaveToActiveSlot();

            return success;
        }

        public bool TryUpgradeEquippedWeapon()
        {
            if (!CanUseBonfireServices() || !loadout)
                return false;

            bool success = loadout.TryUpgradeEquippedRightHand();
            if (success)
                SaveService.Instance?.SaveToActiveSlot();

            return success;
        }

        public string CapturePersistentState() => JsonUtility.ToJson(new BonfirePersistentState { isLit = isLit });

        public void RestorePersistentState(string stateJson)
        {
            if (string.IsNullOrWhiteSpace(stateJson))
                return;

            var state = JsonUtility.FromJson<BonfirePersistentState>(stateJson);
            if (state == null)
                return;

            isLit = state.isLit;
            UpdateVisuals();
        }

        [Serializable]
        class BonfirePersistentState
        {
            public bool isLit;
        }
    }
}
