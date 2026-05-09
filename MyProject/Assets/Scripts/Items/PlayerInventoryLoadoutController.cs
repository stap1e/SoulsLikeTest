using System.Collections.Generic;
using UnityEngine;

namespace SoulsLike
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(InventoryController), typeof(PlayerEquipmentController), typeof(PlayerStats))]
    public class PlayerInventoryLoadoutController : MonoBehaviour
    {
        [SerializeField] private ItemDatabase itemDatabase;
        [SerializeField] private ConsumableDefinition quickConsumable;
        [SerializeField] private string equippedRightHandInstanceId;

        InventoryController inventory;
        PlayerEquipmentController equipment;
        PlayerStats playerStats;
        PlayerProgressionController progression;
        PlayerInput playerInput;
        readonly List<string> cachedWeaponInstanceIds = new();
        readonly List<string> cachedConsumableItemIds = new();

        public ConsumableDefinition QuickConsumable => quickConsumable;
        public string EquippedRightHandInstanceId => equippedRightHandInstanceId;
        public ItemDatabase ItemDatabase => itemDatabase;

        void Awake()
        {
            inventory = GetComponent<InventoryController>();
            equipment = GetComponent<PlayerEquipmentController>();
            playerStats = GetComponent<PlayerStats>();
            progression = GetComponent<PlayerProgressionController>();
            playerInput = GetComponent<PlayerInput>();
        }

        void Update()
        {
            if (playerInput && playerInput.QuickItemPressed)
                TryUseQuickConsumable();
        }

        public string[] GetRightHandWeaponOptionLabels()
        {
            cachedWeaponInstanceIds.Clear();
            var labels = new List<string>();
            if (!inventory || !itemDatabase)
                return labels.ToArray();

            foreach (var entry in inventory.UniqueItems)
            {
                if (entry == null)
                    continue;

                var definition = itemDatabase.GetItem<WeaponDefinition>(entry.ItemId);
                if (!definition)
                    continue;

                cachedWeaponInstanceIds.Add(entry.InstanceId);
                labels.Add($"{definition.DisplayName} +{entry.UpgradeLevel}");
            }

            return labels.ToArray();
        }

        public string[] GetQuickConsumableOptionLabels()
        {
            cachedConsumableItemIds.Clear();
            var labels = new List<string>();
            if (!inventory || !itemDatabase)
                return labels.ToArray();

            foreach (var entry in inventory.StackItems)
            {
                if (entry == null || entry.Quantity <= 0)
                    continue;

                var definition = itemDatabase.GetItem<ConsumableDefinition>(entry.ItemId);
                if (!definition)
                    continue;

                cachedConsumableItemIds.Add(definition.ItemId);
                labels.Add($"{definition.DisplayName} x{entry.Quantity}");
            }

            return labels.ToArray();
        }

        public bool TryEquipRightHandByOptionIndex(int index)
        {
            if (index < 0 || index >= cachedWeaponInstanceIds.Count || !itemDatabase)
                return false;

            string instanceId = cachedWeaponInstanceIds[index];
            var entry = inventory ? inventory.GetUniqueEntry(instanceId) : null;
            var definition = itemDatabase.GetItem<WeaponDefinition>(entry?.ItemId);
            return definition && TryEquipRightHandFromInventory(definition, instanceId);
        }

        public bool TryEquipRightHandFromInventory(WeaponDefinition definition, string instanceId = null)
        {
            if (!definition || !inventory || !equipment)
                return false;

            if (!inventory.HasUniqueItem(definition.ItemId))
                return false;

            if (!string.IsNullOrWhiteSpace(instanceId) && !inventory.HasUniqueInstance(instanceId, definition.ItemId))
                return false;

            if (string.IsNullOrWhiteSpace(instanceId))
                instanceId = inventory.GetFirstUniqueInstanceId(definition.ItemId);

            if (string.IsNullOrWhiteSpace(instanceId))
                return false;

            equipment.EquipRightHandWeapon(definition);
            equippedRightHandInstanceId = instanceId;
            return true;
        }

        public PlayerLoadoutSaveData CaptureSaveData()
        {
            return new PlayerLoadoutSaveData
            {
                equippedRightHandInstanceId = equippedRightHandInstanceId,
                quickConsumableItemId = quickConsumable ? quickConsumable.ItemId : null
            };
        }

        public void RestoreFromSaveData(PlayerLoadoutSaveData saveData)
        {
            equippedRightHandInstanceId = null;
            quickConsumable = null;
            equipment?.UnequipRightHandWeapon();

            if (saveData == null || !inventory || !itemDatabase)
                return;

            if (!string.IsNullOrWhiteSpace(saveData.equippedRightHandInstanceId))
            {
                var uniqueEntry = inventory.GetUniqueEntry(saveData.equippedRightHandInstanceId);
                var weaponDefinition = itemDatabase.GetItem<WeaponDefinition>(uniqueEntry?.ItemId);
                if (weaponDefinition)
                    TryEquipRightHandFromInventory(weaponDefinition, saveData.equippedRightHandInstanceId);
            }

            if (!string.IsNullOrWhiteSpace(saveData.quickConsumableItemId))
            {
                var consumableDefinition = itemDatabase.GetItem<ConsumableDefinition>(saveData.quickConsumableItemId);
                if (consumableDefinition && inventory.HasItem(consumableDefinition, 1))
                    quickConsumable = consumableDefinition;
            }
        }

        public void UnequipRightHandWeapon()
        {
            equipment?.UnequipRightHandWeapon();
            equippedRightHandInstanceId = null;
        }

        public bool TryAssignQuickConsumableByOptionIndex(int index)
        {
            if (index < 0 || index >= cachedConsumableItemIds.Count || !itemDatabase)
                return false;

            var definition = itemDatabase.GetItem<ConsumableDefinition>(cachedConsumableItemIds[index]);
            return TryAssignQuickConsumable(definition);
        }

        public bool TryAssignQuickConsumable(ConsumableDefinition definition)
        {
            if (!definition || !inventory || !inventory.HasItem(definition, 1))
                return false;

            quickConsumable = definition;
            return true;
        }

        public void ClearQuickConsumable() => quickConsumable = null;

        public bool TryUseQuickConsumable()
        {
            if (!quickConsumable || !inventory || !playerStats)
                return false;

            bool success = inventory.TryUseConsumable(quickConsumable, playerStats, progression);
            if (success && !inventory.HasItem(quickConsumable, 1))
                quickConsumable = null;

            return success;
        }

        public WeaponDefinition GetEquippedRightHandDefinition()
        {
            if (!itemDatabase || string.IsNullOrWhiteSpace(equippedRightHandInstanceId) || !inventory)
                return null;

            var entry = inventory.GetUniqueEntry(equippedRightHandInstanceId);
            return itemDatabase.GetItem<WeaponDefinition>(entry?.ItemId);
        }

        public int GetEquippedRightHandUpgradeLevel() => inventory ? inventory.GetUniqueItemUpgradeLevel(equippedRightHandInstanceId) : 0;

        public string GetEquippedRightHandSummary()
        {
            var definition = GetEquippedRightHandDefinition();
            if (!definition)
                return "Right Hand: Unarmed";

            return $"Right Hand: {definition.DisplayName} +{GetEquippedRightHandUpgradeLevel()}";
        }

        public string GetQuickConsumableSummary()
        {
            if (!quickConsumable || !inventory || !inventory.HasItem(quickConsumable, 1))
                return "Quick Item: None";

            return $"Quick Item: {quickConsumable.DisplayName} x{inventory.GetItemCount(quickConsumable)}";
        }

        public string GetEquippedWeaponUpgradeSummary()
        {
            var definition = GetEquippedRightHandDefinition();
            if (!definition)
                return "Upgrade: No weapon equipped";

            int currentLevel = GetEquippedRightHandUpgradeLevel();
            float currentDamage = definition.GetDamageAtUpgradeLevel(currentLevel);
            if (!definition.CanUpgradeFromLevel(currentLevel))
                return $"Upgrade: {definition.DisplayName} +{currentLevel} is maxed";

            if (!definition.RequiredUpgradeMaterial)
                return $"Upgrade: {definition.DisplayName} is missing upgrade material setup";

            int runeCost = definition.GetRuneCostForNextLevel(currentLevel);
            int materialCost = definition.GetMaterialCostForNextLevel(currentLevel);
            float nextDamage = definition.GetDamageAtUpgradeLevel(currentLevel + 1);
            string materialName = definition.RequiredUpgradeMaterial.DisplayName;
            return $"Upgrade: +{currentLevel} -> +{currentLevel + 1} | Damage {currentDamage:0.#} -> {nextDamage:0.#} | Runes {runeCost} | {materialName} x{materialCost}";
        }

        public bool CanUpgradeEquippedRightHand()
        {
            var definition = GetEquippedRightHandDefinition();
            if (!definition || !inventory || !progression)
                return false;

            int currentLevel = GetEquippedRightHandUpgradeLevel();
            if (!definition.CanUpgradeFromLevel(currentLevel))
                return false;

            if (!definition.RequiredUpgradeMaterial)
                return false;

            int runeCost = definition.GetRuneCostForNextLevel(currentLevel);
            int materialCost = definition.GetMaterialCostForNextLevel(currentLevel);
            if (progression.CurrentRunes < runeCost)
                return false;

            if (definition.RequiredUpgradeMaterial && materialCost > 0 && !inventory.HasItem(definition.RequiredUpgradeMaterial, materialCost))
                return false;

            return true;
        }

        public bool TryUpgradeEquippedRightHand()
        {
            var definition = GetEquippedRightHandDefinition();
            if (!definition || !inventory || !progression || string.IsNullOrWhiteSpace(equippedRightHandInstanceId))
                return false;

            int currentLevel = GetEquippedRightHandUpgradeLevel();
            if (!definition.CanUpgradeFromLevel(currentLevel))
                return false;

            if (!definition.RequiredUpgradeMaterial)
                return false;

            int runeCost = definition.GetRuneCostForNextLevel(currentLevel);
            int materialCost = definition.GetMaterialCostForNextLevel(currentLevel);
            if (progression.CurrentRunes < runeCost)
                return false;

            if (definition.RequiredUpgradeMaterial && materialCost > 0 && !inventory.HasItem(definition.RequiredUpgradeMaterial, materialCost))
                return false;

            if (definition.RequiredUpgradeMaterial && materialCost > 0 && !inventory.ConsumeItem(definition.RequiredUpgradeMaterial, materialCost))
                return false;

            if (!progression.TrySpendRunes(runeCost))
                return false;

            return inventory.TryUpgradeUniqueItem(equippedRightHandInstanceId, 1);
        }
    }
}
