using System;
using UnityEngine;

namespace SoulsLike
{
    [Serializable]
    public class InventoryStackEntry
    {
        [SerializeField] private string itemId;
        [SerializeField] private int quantity;

        public string ItemId => itemId;
        public int Quantity => quantity;

        public InventoryStackEntry(string itemId, int quantity)
        {
            this.itemId = itemId;
            this.quantity = Mathf.Max(0, quantity);
        }

        public void Add(int amount) => quantity += Mathf.Max(0, amount);
        public void Remove(int amount) => quantity = Mathf.Max(0, quantity - Mathf.Max(0, amount));
        public void SetQuantity(int value) => quantity = Mathf.Max(0, value);
    }
}
