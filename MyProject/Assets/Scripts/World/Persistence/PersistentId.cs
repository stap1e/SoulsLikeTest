using System;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace SoulsLike
{
    [DisallowMultipleComponent]
    public class PersistentId : MonoBehaviour
    {
        [SerializeField] private string persistentId;

        public string Id => persistentId;

        void Reset() => EnsureId();

        void Awake()
        {
            if (string.IsNullOrWhiteSpace(persistentId))
                EnsureId();
        }

#if UNITY_EDITOR
        void OnValidate()
        {
            if (!Application.isPlaying)
                EnsureId();
        }
#endif

        [ContextMenu("Generate New Persistent ID")]
        public void GenerateNewId()
        {
            persistentId = Guid.NewGuid().ToString("N");
#if UNITY_EDITOR
            EditorUtility.SetDirty(this);
#endif
        }

        void EnsureId()
        {
            if (!string.IsNullOrWhiteSpace(persistentId))
                return;

            persistentId = Guid.NewGuid().ToString("N");
#if UNITY_EDITOR
            EditorUtility.SetDirty(this);
#endif
        }
    }
}
