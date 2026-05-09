using System.IO;
using UnityEngine;

namespace SoulsLike
{
    public class JsonSaveRepository
    {
        readonly SaveSystemConfig config;

        public JsonSaveRepository(SaveSystemConfig config) => this.config = config;

        public void Save(string slotId, SaveGameData data)
        {
            if (data == null)
                return;

            string path = GetSavePath(slotId);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, JsonUtility.ToJson(data, true));
        }

        public bool TryLoad(string slotId, out SaveGameData data)
        {
            string path = GetSavePath(slotId);
            if (!File.Exists(path))
            {
                data = null;
                return false;
            }

            string json = File.ReadAllText(path);
            data = JsonUtility.FromJson<SaveGameData>(json);
            return data != null;
        }

        public bool Exists(string slotId) => File.Exists(GetSavePath(slotId));

        string GetSavePath(string slotId)
        {
            string resolvedSlotId = string.IsNullOrWhiteSpace(slotId) ? GetDefaultSlotId() : slotId;
            string folder = Path.Combine(Application.persistentDataPath, GetFolderName());
            return Path.Combine(folder, resolvedSlotId + ".json");
        }

        string GetFolderName() => config ? config.FolderName : "Saves";
        string GetDefaultSlotId() => config ? config.DefaultSlotId : "slot_001";
    }
}
