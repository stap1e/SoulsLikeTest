using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SoulsLike
{
    [DisallowMultipleComponent]
    public class SaveService : MonoBehaviour
    {
        public static SaveService Instance { get; private set; }

        [SerializeField] private SaveSystemConfig config;
        [SerializeField] private bool dontDestroyOnLoad = true;

        JsonSaveRepository repository;
        string activeSlotId;
        bool isInitialized;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            if (dontDestroyOnLoad)
                DontDestroyOnLoad(gameObject);

            repository = new JsonSaveRepository(config);
            activeSlotId = config ? config.DefaultSlotId : "slot_001";
        }

        IEnumerator Start()
        {
            // Wait one frame so scene objects finish Awake/Start before we restore saved state.
            yield return null;
            InitializeSingleSave();
        }

        public string ActiveSlotId => string.IsNullOrWhiteSpace(activeSlotId) ? (config ? config.DefaultSlotId : "slot_001") : activeSlotId;
        public bool IsInitialized => isInitialized;

        public void SetActiveSlot(string slotId)
        {
            if (!string.IsNullOrWhiteSpace(slotId))
                activeSlotId = slotId;
        }

        public void InitializeSingleSave()
        {
            if (isInitialized)
                return;

            if (!TryLoadActiveSlot(out _))
                SaveToActiveSlot();

            isInitialized = true;
        }

        public SaveGameData CaptureCurrentGame()
        {
            var data = new SaveGameData
            {
                dataVersion = config ? config.DataVersion : 1,
                slotId = ActiveSlotId,
                sceneName = SceneManager.GetActiveScene().name,
                savedAtUtc = DateTime.UtcNow.ToString("O")
            };

            var progression = FindObjectOfType<PlayerProgressionController>(true);
            if (progression)
                data.playerProgression = progression.CaptureSaveData();

            var inventory = FindObjectOfType<InventoryController>(true);
            if (inventory)
                data.inventory = inventory.CaptureSaveData();

            var loadout = FindObjectOfType<PlayerInventoryLoadoutController>(true);
            if (loadout)
                data.loadout = loadout.CaptureSaveData();

            var checkpointManager = FindObjectOfType<CheckpointManager>(true);
            if (checkpointManager)
                data.checkpoint = checkpointManager.CaptureSaveData();

            data.world = CaptureWorldState();
            return data;
        }

        public void ApplyGameData(SaveGameData data)
        {
            if (data == null)
                return;

            SetActiveSlot(data.slotId);

            var progression = FindObjectOfType<PlayerProgressionController>(true);
            if (progression)
                progression.RestoreFromSaveData(data.playerProgression);

            var inventory = FindObjectOfType<InventoryController>(true);
            if (inventory)
                inventory.RestoreFromSaveData(data.inventory);

            var loadout = FindObjectOfType<PlayerInventoryLoadoutController>(true);
            if (loadout)
                loadout.RestoreFromSaveData(data.loadout);

            var checkpointManager = FindObjectOfType<CheckpointManager>(true);
            if (checkpointManager)
                checkpointManager.RestoreFromSaveData(data.checkpoint);

            RestoreWorldState(data.world);
        }

        public void SaveToActiveSlot() => repository.Save(ActiveSlotId, CaptureCurrentGame());

        public bool TryLoadActiveSlot(out SaveGameData data)
        {
            if (!repository.TryLoad(ActiveSlotId, out data))
                return false;

            ApplyGameData(data);
            return true;
        }

        WorldSaveData CaptureWorldState()
        {
            var world = new WorldSaveData();
            foreach (var behaviour in FindObjectsOfType<MonoBehaviour>(true))
            {
                if (behaviour is not IPersistentWorldObject persistentObject)
                    continue;

                var persistentId = behaviour.GetComponent<PersistentId>();
                if (!persistentId || string.IsNullOrWhiteSpace(persistentId.Id))
                    continue;

                world.objects.Add(new PersistentObjectRecord
                {
                    persistentId = persistentId.Id,
                    stateJson = persistentObject.CapturePersistentState()
                });
            }

            return world;
        }

        void RestoreWorldState(WorldSaveData world)
        {
            if (world?.objects == null)
                return;

            foreach (var record in world.objects)
            {
                if (record == null || string.IsNullOrWhiteSpace(record.persistentId))
                    continue;

                foreach (var behaviour in FindObjectsOfType<MonoBehaviour>(true))
                {
                    if (behaviour is not IPersistentWorldObject persistentObject)
                        continue;

                    var persistentId = behaviour.GetComponent<PersistentId>();
                    if (!persistentId || persistentId.Id != record.persistentId)
                        continue;

                    persistentObject.RestorePersistentState(record.stateJson);
                    break;
                }
            }
        }
    }
}
