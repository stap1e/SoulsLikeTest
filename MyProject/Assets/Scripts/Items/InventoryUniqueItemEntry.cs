using System;
using UnityEngine;

namespace SoulsLike
{
    [Serializable]
    public class InventoryUniqueItemEntry
    {
        [SerializeField] private string instanceId;
        [SerializeField] private string itemId;
        [SerializeField] private int upgradeLevel;

        public string InstanceId => instanceId;
        public string ItemId => itemId;
        public int UpgradeLevel => Mathf.Max(0, upgradeLevel);

        public InventoryUniqueItemEntry(string itemId)
        {
            instanceId = Guid.NewGuid().ToString("N");
            this.itemId = itemId;
        }

        public InventoryUniqueItemEntry(string instanceId, string itemId, int upgradeLevel)
        {
            this.instanceId = string.IsNullOrWhiteSpace(instanceId) ? Guid.NewGuid().ToString("N") : instanceId;
            this.itemId = itemId;
            this.upgradeLevel = Mathf.Max(0, upgradeLevel);
        }

        public void SetUpgradeLevel(int level) => upgradeLevel = Mathf.Max(0, level);
        public void IncreaseUpgradeLevel(int amount = 1) => upgradeLevel = Mathf.Max(0, upgradeLevel + Mathf.Max(0, amount));
    }
}
