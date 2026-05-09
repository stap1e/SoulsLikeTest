using System;
using System.Collections.Generic;
using UnityEngine;

namespace SoulsLike
{
    [DisallowMultipleComponent]
    public class InventoryController : MonoBehaviour
    {
        [SerializeField] private InventoryState inventory = new();

        public InventoryState Inventory => inventory;
        public IReadOnlyList<InventoryStackEntry> StackItems => inventory.stackItems;
        public IReadOnlyList<InventoryUniqueItemEntry> UniqueItems => inventory.uniqueItems;

        public event Action OnInventoryChanged;

        public int GetItemCount(ItemDefinition definition) => definition ? GetItemCount(definition.ItemId) : 0;

        public int GetItemCount(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
                return 0;

            int total = 0;
            foreach (var entry in inventory.stackItems)
            {
                if (entry != null && entry.ItemId == itemId)
                    total += entry.Quantity;
            }

            foreach (var entry in inventory.uniqueItems)
            {
                if (entry != null && entry.ItemId == itemId)
                    total += 1;
            }

            return total;
        }

        public bool HasItem(ItemDefinition definition, int amount = 1) => definition && HasItem(definition.ItemId, amount);
        public bool HasItem(string itemId, int amount = 1) => GetItemCount(itemId) >= Mathf.Max(1, amount);
        public bool HasUniqueItem(ItemDefinition definition) => definition && HasUniqueItem(definition.ItemId);

        public bool HasUniqueItem(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
                return false;

            foreach (var entry in inventory.uniqueItems)
            {
                if (entry != null && entry.ItemId == itemId)
                    return true;
            }

            return false;
        }

        public bool HasUniqueInstance(string instanceId, string expectedItemId = null)
        {
            if (string.IsNullOrWhiteSpace(instanceId))
                return false;

            foreach (var entry in inventory.uniqueItems)
            {
                if (entry == null || entry.InstanceId != instanceId)
                    continue;

                return string.IsNullOrWhiteSpace(expectedItemId) || entry.ItemId == expectedItemId;
            }

            return false;
        }

        public string GetFirstUniqueInstanceId(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
                return null;

            foreach (var entry in inventory.uniqueItems)
            {
                if (entry != null && entry.ItemId == itemId)
                    return entry.InstanceId;
            }

            return null;
        }

        public InventoryUniqueItemEntry GetUniqueEntry(string instanceId)
        {
            if (string.IsNullOrWhiteSpace(instanceId))
                return null;

            foreach (var entry in inventory.uniqueItems)
            {
                if (entry != null && entry.InstanceId == instanceId)
                    return entry;
            }

            return null;
        }

        public int GetUniqueItemUpgradeLevel(string instanceId) => GetUniqueEntry(instanceId)?.UpgradeLevel ?? 0;

        public bool TryUpgradeUniqueItem(string instanceId, int levels = 1)
        {
            var entry = GetUniqueEntry(instanceId);
            if (entry == null || levels <= 0)
                return false;

            entry.IncreaseUpgradeLevel(levels);
            NotifyInventoryChanged();
            return true;
        }

        public bool AddItem(ItemDefinition definition, int amount = 1)
        {
            if (!definition || amount <= 0)
                return false;

            if (definition.IsStackable)
                AddStackableItem(definition, amount);
            else
                AddUniqueItem(definition, amount);

            NotifyInventoryChanged();
            return true;
        }

        public bool RemoveItem(ItemDefinition definition, int amount = 1) => definition && RemoveItem(definition.ItemId, amount);

        public bool RemoveItem(string itemId, int amount = 1)
        {
            amount = Mathf.Max(1, amount);
            if (!HasItem(itemId, amount))
                return false;

            int remaining = amount;
            for (int i = inventory.stackItems.Count - 1; i >= 0 && remaining > 0; i--)
            {
                var entry = inventory.stackItems[i];
                if (entry == null || entry.ItemId != itemId)
                    continue;

                int used = Mathf.Min(entry.Quantity, remaining);
                entry.Remove(used);
                remaining -= used;
                if (entry.Quantity <= 0)
                    inventory.stackItems.RemoveAt(i);
            }

            for (int i = inventory.uniqueItems.Count - 1; i >= 0 && remaining > 0; i--)
            {
                var entry = inventory.uniqueItems[i];
                if (entry == null || entry.ItemId != itemId)
                    continue;

                inventory.uniqueItems.RemoveAt(i);
                remaining -= 1;
            }

            NotifyInventoryChanged();
            return true;
        }

        public bool ConsumeItem(ItemDefinition definition, int amount = 1) => RemoveItem(definition, amount);
        public bool ConsumeItem(string itemId, int amount = 1) => RemoveItem(itemId, amount);

        public bool TryUseConsumable(ConsumableDefinition definition, PlayerStats targetStats, PlayerProgressionController progression = null)
        {
            if (!definition || !targetStats || !HasItem(definition, 1))
                return false;

            if (!targetStats.TryApplyConsumable(definition, progression))
                return false;

            return ConsumeItem(definition, 1);
        }

        public InventorySaveData CaptureSaveData() => InventorySaveData.FromState(inventory);

        public void RestoreFromSaveData(InventorySaveData saveData)
        {
            inventory = saveData != null ? saveData.ToState() : new InventoryState();
            NotifyInventoryChanged();
        }

        public void Clear()
        {
            inventory.stackItems.Clear();
            inventory.uniqueItems.Clear();
            NotifyInventoryChanged();
        }

        void AddStackableItem(ItemDefinition definition, int amount)
        {
            int remaining = amount;
            foreach (var entry in inventory.stackItems)
            {
                if (entry == null || entry.ItemId != definition.ItemId)
                    continue;

                int space = definition.MaxStack - entry.Quantity;
                if (space <= 0)
                    continue;

                int toAdd = Mathf.Min(space, remaining);
                entry.Add(toAdd);
                remaining -= toAdd;
                if (remaining <= 0)
                    return;
            }

            while (remaining > 0)
            {
                int toAdd = Mathf.Min(definition.MaxStack, remaining);
                inventory.stackItems.Add(new InventoryStackEntry(definition.ItemId, toAdd));
                remaining -= toAdd;
            }
        }

        void AddUniqueItem(ItemDefinition definition, int amount)
        {
            for (int i = 0; i < amount; i++)
                inventory.uniqueItems.Add(new InventoryUniqueItemEntry(definition.ItemId));
        }

        void NotifyInventoryChanged() => OnInventoryChanged?.Invoke();
    }
}
