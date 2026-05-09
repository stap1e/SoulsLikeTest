using UnityEngine;

namespace SoulsLike
{
    [DisallowMultipleComponent]
    public class WorldPickup : MonoBehaviour
    {
        [SerializeField] private string promptFormat = "Pick Up {0} [E]";
        [SerializeField] private float triggerRadius = 1.35f;
        [SerializeField] private float bobHeight = 0.1f;
        [SerializeField] private float bobSpeed = 2f;
        [SerializeField] private float rotateSpeed = 90f;

        ItemDefinition itemDefinition;
        int itemQuantity;
        int runeAmount;
        string displayName;
        Vector3 visualBaseLocalPosition;
        Transform visualRoot;
        PlayerInput playerInput;
        UIManager uiManager;
        InventoryController inventory;
        PlayerProgressionController progression;
        bool playerInRange;

        public static WorldPickup SpawnItem(ItemDefinition item, int quantity, Vector3 position)
        {
            if (!item || quantity <= 0)
                return null;

            return CreatePickup(position, item, quantity, 0, item.DisplayName);
        }

        public static WorldPickup SpawnRunes(int amount, Vector3 position)
        {
            if (amount <= 0)
                return null;

            return CreatePickup(position, null, 0, amount, amount + " Runes");
        }

        static WorldPickup CreatePickup(Vector3 position, ItemDefinition item, int quantity, int runes, string label)
        {
            var go = new GameObject(string.IsNullOrWhiteSpace(label) ? "WorldPickup" : label + " Pickup");
            go.transform.position = position;

            var collider = go.AddComponent<SphereCollider>();
            collider.isTrigger = true;
            collider.radius = 1.35f;

            var pickup = go.AddComponent<WorldPickup>();
            pickup.Configure(item, quantity, runes, label);
            return pickup;
        }

        void Awake()
        {
            playerInput = FindObjectOfType<PlayerInput>();
            uiManager = FindObjectOfType<UIManager>();
            inventory = FindObjectOfType<InventoryController>();
            progression = FindObjectOfType<PlayerProgressionController>();
        }

        void Start()
        {
            if (!visualRoot)
                EnsureVisual();
        }

        void Update()
        {
            if (visualRoot)
            {
                visualRoot.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
                visualRoot.localPosition = visualBaseLocalPosition + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);
            }

            if (playerInRange && playerInput && playerInput.InteractPressed)
                TryCollect();
        }

        public void Configure(ItemDefinition definition, int quantity, int runes, string label)
        {
            itemDefinition = definition;
            itemQuantity = Mathf.Max(0, quantity);
            runeAmount = Mathf.Max(0, runes);
            displayName = string.IsNullOrWhiteSpace(label) ? (definition ? definition.DisplayName : "Pickup") : label;

            if (isActiveAndEnabled && !visualRoot)
                EnsureVisual();
        }

        void EnsureVisual()
        {
            if (visualRoot)
            {
                Destroy(visualRoot.gameObject);
                visualRoot = null;
            }

            if (itemDefinition && itemDefinition.WorldPrefab)
            {
                var instance = Instantiate(itemDefinition.WorldPrefab, transform);
                visualRoot = instance.transform;
            }
            else
            {
                var visual = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                visual.name = "Visual";
                visual.transform.SetParent(transform, false);
                visual.transform.localScale = Vector3.one * 0.45f;
                if (visual.TryGetComponent<Collider>(out var visualCollider))
                    Destroy(visualCollider);

                if (visual.TryGetComponent<Renderer>(out var renderer))
                    renderer.material.color = itemDefinition ? new Color(0.9f, 0.75f, 0.2f) : new Color(0.4f, 0.8f, 1f);

                visualRoot = visual.transform;
            }

            visualBaseLocalPosition = visualRoot.localPosition + Vector3.up * 0.45f;
            var trigger = GetComponent<SphereCollider>();
            if (trigger)
                trigger.radius = Mathf.Max(0.1f, triggerRadius);
        }

        bool TryCollect()
        {
            bool collectedAnything = false;

            if (runeAmount > 0 && progression)
            {
                progression.GainRunes(runeAmount);
                collectedAnything = true;
            }

            if (itemDefinition && inventory)
            {
                collectedAnything |= inventory.AddItem(itemDefinition, itemQuantity <= 0 ? 1 : itemQuantity);
            }

            if (!collectedAnything)
                return false;

            uiManager?.HideInteract();
            Destroy(gameObject);
            return true;
        }

        void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player"))
                return;

            playerInRange = true;
            uiManager?.ShowInteract(string.Format(promptFormat, displayName));
        }

        void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Player"))
                return;

            playerInRange = false;
            uiManager?.HideInteract();
        }

        void OnDestroy()
        {
            if (playerInRange)
                uiManager?.HideInteract();
        }
    }
}
