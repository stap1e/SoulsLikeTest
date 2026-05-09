using System;
using System.Collections.Generic;

namespace SoulsLike
{
    [Serializable]
    public class InventorySaveData
    {
        public List<InventoryStackSaveData> stackItems = new();
        public List<InventoryUniqueItemSaveData> uniqueItems = new();

        public static InventorySaveData FromState(InventoryState state)
        {
            var saveData = new InventorySaveData();
            if (state == null)
                return saveData;

            if (state.stackItems != null)
            {
                foreach (var entry in state.stackItems)
                {
                    if (entry == null || string.IsNullOrWhiteSpace(entry.ItemId) || entry.Quantity <= 0)
                        continue;

                    saveData.stackItems.Add(new InventoryStackSaveData
                    {
                        itemId = entry.ItemId,
                        quantity = entry.Quantity
                    });
                }
            }

            if (state.uniqueItems != null)
            {
                foreach (var entry in state.uniqueItems)
                {
                    if (entry == null || string.IsNullOrWhiteSpace(entry.ItemId))
                        continue;

                    saveData.uniqueItems.Add(new InventoryUniqueItemSaveData
                    {
                        instanceId = entry.InstanceId,
                        itemId = entry.ItemId,
                        upgradeLevel = entry.UpgradeLevel
                    });
                }
            }

            return saveData;
        }

        public InventoryState ToState()
        {
            var state = new InventoryState();
            if (stackItems != null)
            {
                foreach (var entry in stackItems)
                {
                    if (entry == null || string.IsNullOrWhiteSpace(entry.itemId) || entry.quantity <= 0)
                        continue;

                    state.stackItems.Add(new InventoryStackEntry(entry.itemId, entry.quantity));
                }
            }

            if (uniqueItems != null)
            {
                foreach (var entry in uniqueItems)
                {
                    if (entry == null || string.IsNullOrWhiteSpace(entry.itemId))
                        continue;

                    state.uniqueItems.Add(new InventoryUniqueItemEntry(entry.instanceId, entry.itemId, entry.upgradeLevel));
                }
            }

            return state;
        }
    }

    [Serializable]
    public class InventoryStackSaveData
    {
        public string itemId;
        public int quantity;
    }

    [Serializable]
    public class InventoryUniqueItemSaveData
    {
        public string instanceId;
        public string itemId;
        public int upgradeLevel;
    }
}
