using System;

namespace SoulsLike
{
    [Serializable]
    public class SaveGameData
    {
        public int dataVersion = 1;
        public string slotId = "slot_001";
        public string sceneName;
        public string savedAtUtc;
        public PlayerProgressionSaveData playerProgression = new();
        public InventorySaveData inventory = new();
        public PlayerLoadoutSaveData loadout = new();
        public CheckpointSaveData checkpoint = new();
        public WorldSaveData world = new();
    }
}
