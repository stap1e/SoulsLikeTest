using UnityEngine;

namespace SoulsLike
{
    [CreateAssetMenu(fileName = "SaveSystemConfig", menuName = "SoulsLike/Save System Config")]
    public class SaveSystemConfig : ScriptableObject
    {
        [SerializeField] private string folderName = "Saves";
        [SerializeField] private string defaultSlotId = "slot_001";
        [SerializeField] private int dataVersion = 1;

        public string FolderName => string.IsNullOrWhiteSpace(folderName) ? "Saves" : folderName;
        public string DefaultSlotId => string.IsNullOrWhiteSpace(defaultSlotId) ? "slot_001" : defaultSlotId;
        public int DataVersion => Mathf.Max(1, dataVersion);
    }
}
