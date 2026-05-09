using System;
using System.Collections.Generic;

namespace SoulsLike
{
    [Serializable]
    public class WorldSaveData
    {
        public List<PersistentObjectRecord> objects = new();
    }
}
