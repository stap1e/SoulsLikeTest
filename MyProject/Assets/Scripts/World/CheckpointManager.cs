using UnityEngine;
using UnityEngine.SceneManagement;

namespace SoulsLike
{
    public class CheckpointManager : MonoBehaviour
    {
        public Vector3 LastCheckpointPosition { get; private set; }
        public Bonfire LastBonfire { get; private set; }
        private PlayerStats playerStats; private CharacterController cc;

        void Awake()
        {
            playerStats = FindObjectOfType<PlayerStats>();
            cc = playerStats ? playerStats.GetComponent<CharacterController>() : null;
            if (cc) LastCheckpointPosition = cc.transform.position;
            if (playerStats) playerStats.OnPlayerDeath += HandleDeath;
        }

        public void SetCheckpoint(Vector3 pos, Bonfire bf) { LastCheckpointPosition = pos; LastBonfire = bf; Debug.Log($"Checkpoint set at {pos}"); }

        public CheckpointSaveData CaptureSaveData()
        {
            string checkpointId = string.Empty;
            if (LastBonfire && LastBonfire.TryGetComponent(out PersistentId persistentId))
                checkpointId = persistentId.Id;

            return new CheckpointSaveData
            {
                sceneName = SceneManager.GetActiveScene().name,
                lastCheckpointPersistentId = checkpointId,
                lastCheckpointPosition = LastCheckpointPosition
            };
        }

        public void RestoreFromSaveData(CheckpointSaveData saveData)
        {
            if (saveData == null)
                return;

            LastCheckpointPosition = saveData.lastCheckpointPosition;
            LastBonfire = FindBonfireByPersistentId(saveData.lastCheckpointPersistentId);
            MovePlayerToCheckpoint();
        }

        void HandleDeath() => Invoke(nameof(Respawn), 3f);

        void Respawn()
        {
            if (!playerStats || !cc) return;
            cc.enabled = false; cc.transform.position = LastCheckpointPosition; cc.enabled = true;
            playerStats.Revive();
        }

        void MovePlayerToCheckpoint()
        {
            if (!cc)
                return;

            cc.enabled = false;
            cc.transform.position = LastCheckpointPosition;
            cc.enabled = true;
        }

        Bonfire FindBonfireByPersistentId(string persistentId)
        {
            if (string.IsNullOrWhiteSpace(persistentId))
                return null;

            foreach (var bonfire in FindObjectsOfType<Bonfire>(true))
            {
                if (bonfire.TryGetComponent(out PersistentId candidateId) && candidateId.Id == persistentId)
                    return bonfire;
            }

            return null;
        }

        void OnDestroy() { if (playerStats) playerStats.OnPlayerDeath -= HandleDeath; }
    }
}
