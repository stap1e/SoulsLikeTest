using System;
using UnityEngine;

namespace SoulsLike
{
    [Serializable]
    public class CheckpointSaveData
    {
        public string sceneName;
        public string lastCheckpointPersistentId;
        public Vector3 lastCheckpointPosition;
    }
}
