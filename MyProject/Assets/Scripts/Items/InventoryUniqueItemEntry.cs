using System;
using UnityEngine;

namespace SoulsLike
{
    [Serializable]
    public class InventoryUniqueItemEntry
    {
        [SerializeField] private string instanceId;
        [SerializeField] private string itemId;

        public string InstanceId => instanceId;
        public string ItemId => itemId;

        public InventoryUniqueItemEntry(string itemId)
        {
            instanceId = Guid.NewGuid().ToString("N");
            this.itemId = itemId;
        }
    }
}
