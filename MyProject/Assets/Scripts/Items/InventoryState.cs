using System;
using System.Collections.Generic;

namespace SoulsLike
{
    [Serializable]
    public class InventoryState
    {
        public List<InventoryStackEntry> stackItems = new();
        public List<InventoryUniqueItemEntry> uniqueItems = new();
    }
}
