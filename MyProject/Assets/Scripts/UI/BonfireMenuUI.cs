using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SoulsLike
{
    public class BonfireMenuUI : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI runesText;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private TextMeshProUGUI levelCostText;
        [SerializeField] private TextMeshProUGUI pointsText;
        [SerializeField] private TextMeshProUGUI vigorText;
        [SerializeField] private TextMeshProUGUI enduranceText;
        [SerializeField] private TextMeshProUGUI strengthText;
        [SerializeField] private TextMeshProUGUI dexterityText;
        [SerializeField] private TextMeshProUGUI equippedWeaponText;
        [SerializeField] private TextMeshProUGUI rightHandSelectionText;
        [SerializeField] private TextMeshProUGUI quickConsumableText;
        [SerializeField] private TextMeshProUGUI quickConsumableSelectionText;
        [SerializeField] private TextMeshProUGUI upgradeInfoText;
        [SerializeField] private Button levelUpButton;
        [SerializeField] private Button vigorButton;
        [SerializeField] private Button enduranceButton;
        [SerializeField] private Button strengthButton;
        [SerializeField] private Button dexterityButton;
        [SerializeField] private Button previousRightHandButton;
        [SerializeField] private Button nextRightHandButton;
        [SerializeField] private Button equipRightHandButton;
        [SerializeField] private Button previousQuickConsumableButton;
        [SerializeField] private Button nextQuickConsumableButton;
        [SerializeField] private Button assignQuickConsumableButton;
        [SerializeField] private Button upgradeWeaponButton;
        [SerializeField] private Button closeButton;
        string[] rightHandOptions = System.Array.Empty<string>();
        string[] quickConsumableOptions = System.Array.Empty<string>();
        int selectedRightHandIndex;
        int selectedQuickConsumableIndex;

        public bool IsOpen => CurrentBonfire != null && root && root.activeSelf;
        public Bonfire CurrentBonfire { get; private set; }

        void Awake()
        {
            if (root)
                root.SetActive(false);

            levelUpButton?.onClick.AddListener(LevelUp);
            vigorButton?.onClick.AddListener(() => IncreaseAttribute(PlayerAttributeType.Vigor));
            enduranceButton?.onClick.AddListener(() => IncreaseAttribute(PlayerAttributeType.Endurance));
            strengthButton?.onClick.AddListener(() => IncreaseAttribute(PlayerAttributeType.Strength));
            dexterityButton?.onClick.AddListener(() => IncreaseAttribute(PlayerAttributeType.Dexterity));
            previousRightHandButton?.onClick.AddListener(() => StepRightHandOption(-1));
            nextRightHandButton?.onClick.AddListener(() => StepRightHandOption(1));
            equipRightHandButton?.onClick.AddListener(EquipRightHandWeapon);
            previousQuickConsumableButton?.onClick.AddListener(() => StepQuickConsumableOption(-1));
            nextQuickConsumableButton?.onClick.AddListener(() => StepQuickConsumableOption(1));
            assignQuickConsumableButton?.onClick.AddListener(AssignQuickConsumable);
            upgradeWeaponButton?.onClick.AddListener(UpgradeWeapon);
            closeButton?.onClick.AddListener(RequestClose);
        }

        void Update()
        {
            if (!IsOpen)
                return;

            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.E))
                RequestClose();
        }

        public void Open(Bonfire bonfire)
        {
            if (!bonfire || !root)
                return;

            CurrentBonfire = bonfire;
            root.SetActive(true);
            Refresh();
        }

        public void Close()
        {
            CurrentBonfire = null;
            if (root)
                root.SetActive(false);
        }

        public void RequestClose() => FindObjectOfType<UIManager>()?.CloseBonfireMenu();

        public void Refresh()
        {
            if (!CurrentBonfire)
                return;

            if (titleText) titleText.text = "Bonfire";
            if (runesText) runesText.text = $"Runes: {CurrentBonfire.GetCurrentRunes()}";
            if (levelText) levelText.text = $"Level: {CurrentBonfire.GetCurrentLevel()}";
            if (levelCostText) levelCostText.text = $"Level Up Cost: {CurrentBonfire.GetLevelUpCost()}";
            if (pointsText) pointsText.text = $"Unspent Points: {CurrentBonfire.GetUnspentAttributePoints()}";
            if (vigorText) vigorText.text = $"Vigor: {CurrentBonfire.GetCurrentAttributeValue(PlayerAttributeType.Vigor)}";
            if (enduranceText) enduranceText.text = $"Endurance: {CurrentBonfire.GetCurrentAttributeValue(PlayerAttributeType.Endurance)}";
            if (strengthText) strengthText.text = $"Strength: {CurrentBonfire.GetCurrentAttributeValue(PlayerAttributeType.Strength)}";
            if (dexterityText) dexterityText.text = $"Dexterity: {CurrentBonfire.GetCurrentAttributeValue(PlayerAttributeType.Dexterity)}";
            if (equippedWeaponText) equippedWeaponText.text = CurrentBonfire.GetEquippedRightHandSummary();
            if (quickConsumableText) quickConsumableText.text = CurrentBonfire.GetQuickConsumableSummary();
            if (upgradeInfoText) upgradeInfoText.text = CurrentBonfire.GetUpgradeSummary();
            rightHandOptions = CurrentBonfire.GetRightHandWeaponOptions();
            quickConsumableOptions = CurrentBonfire.GetQuickConsumableOptions();
            selectedRightHandIndex = ClampSelectionIndex(selectedRightHandIndex, rightHandOptions);
            selectedQuickConsumableIndex = ClampSelectionIndex(selectedQuickConsumableIndex, quickConsumableOptions);
            UpdateSelectionTexts();

            if (levelUpButton) levelUpButton.interactable = CurrentBonfire.CanLevelUpPlayer();
            bool hasPoints = CurrentBonfire.GetUnspentAttributePoints() > 0;
            if (vigorButton) vigorButton.interactable = hasPoints;
            if (enduranceButton) enduranceButton.interactable = hasPoints;
            if (strengthButton) strengthButton.interactable = hasPoints;
            if (dexterityButton) dexterityButton.interactable = hasPoints;
            bool hasWeaponOptions = rightHandOptions != null && rightHandOptions.Length > 0;
            bool hasConsumableOptions = quickConsumableOptions != null && quickConsumableOptions.Length > 0;
            if (previousRightHandButton) previousRightHandButton.interactable = hasWeaponOptions;
            if (nextRightHandButton) nextRightHandButton.interactable = hasWeaponOptions;
            if (equipRightHandButton) equipRightHandButton.interactable = hasWeaponOptions;
            if (previousQuickConsumableButton) previousQuickConsumableButton.interactable = hasConsumableOptions;
            if (nextQuickConsumableButton) nextQuickConsumableButton.interactable = hasConsumableOptions;
            if (assignQuickConsumableButton) assignQuickConsumableButton.interactable = hasConsumableOptions;
            if (upgradeWeaponButton) upgradeWeaponButton.interactable = CurrentBonfire.CanUpgradeEquippedWeapon();
        }

        void LevelUp()
        {
            if (CurrentBonfire && CurrentBonfire.TryLevelUpPlayer())
                Refresh();
        }

        void IncreaseAttribute(PlayerAttributeType attribute)
        {
            if (CurrentBonfire && CurrentBonfire.TryIncreaseAttribute(attribute))
                Refresh();
        }

        void EquipRightHandWeapon()
        {
            if (CurrentBonfire && rightHandOptions.Length > 0 && CurrentBonfire.TryEquipRightHandWeaponByIndex(selectedRightHandIndex))
                Refresh();
        }

        void AssignQuickConsumable()
        {
            if (CurrentBonfire && quickConsumableOptions.Length > 0 && CurrentBonfire.TryAssignQuickConsumableByIndex(selectedQuickConsumableIndex))
                Refresh();
        }

        void UpgradeWeapon()
        {
            if (CurrentBonfire && CurrentBonfire.TryUpgradeEquippedWeapon())
                Refresh();
        }

        void StepRightHandOption(int direction)
        {
            if (rightHandOptions == null || rightHandOptions.Length == 0)
                return;

            selectedRightHandIndex = WrapSelectionIndex(selectedRightHandIndex + direction, rightHandOptions);
            UpdateSelectionTexts();
        }

        void StepQuickConsumableOption(int direction)
        {
            if (quickConsumableOptions == null || quickConsumableOptions.Length == 0)
                return;

            selectedQuickConsumableIndex = WrapSelectionIndex(selectedQuickConsumableIndex + direction, quickConsumableOptions);
            UpdateSelectionTexts();
        }

        void UpdateSelectionTexts()
        {
            if (rightHandSelectionText)
                rightHandSelectionText.text = rightHandOptions != null && rightHandOptions.Length > 0
                    ? $"Selected Weapon: {rightHandOptions[selectedRightHandIndex]}"
                    : "Selected Weapon: None";

            if (quickConsumableSelectionText)
                quickConsumableSelectionText.text = quickConsumableOptions != null && quickConsumableOptions.Length > 0
                    ? $"Selected Quick Item: {quickConsumableOptions[selectedQuickConsumableIndex]}"
                    : "Selected Quick Item: None";
        }

        static int ClampSelectionIndex(int currentIndex, string[] options)
        {
            if (options == null || options.Length == 0)
                return 0;

            return Mathf.Clamp(currentIndex, 0, options.Length - 1);
        }

        static int WrapSelectionIndex(int currentIndex, string[] options)
        {
            if (options == null || options.Length == 0)
                return 0;

            if (currentIndex < 0)
                return options.Length - 1;

            if (currentIndex >= options.Length)
                return 0;

            return currentIndex;
        }
    }
}
