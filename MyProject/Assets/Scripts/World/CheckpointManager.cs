using UnityEngine;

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

        void HandleDeath() => Invoke(nameof(Respawn), 3f);

        void Respawn()
        {
            if (!playerStats || !cc) return;
            cc.enabled = false; cc.transform.position = LastCheckpointPosition; cc.enabled = true;
            playerStats.Revive();
        }

        void OnDestroy() { if (playerStats) playerStats.OnPlayerDeath -= HandleDeath; }
    }
}