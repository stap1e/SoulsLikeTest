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
        [SerializeField] private Button levelUpButton;
        [SerializeField] private Button vigorButton;
        [SerializeField] private Button enduranceButton;
        [SerializeField] private Button strengthButton;
        [SerializeField] private Button dexterityButton;
        [SerializeField] private Button closeButton;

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

            if (levelUpButton) levelUpButton.interactable = CurrentBonfire.CanLevelUpPlayer();
            bool hasPoints = CurrentBonfire.GetUnspentAttributePoints() > 0;
            if (vigorButton) vigorButton.interactable = hasPoints;
            if (enduranceButton) enduranceButton.interactable = hasPoints;
            if (strengthButton) strengthButton.interactable = hasPoints;
            if (dexterityButton) dexterityButton.interactable = hasPoints;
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
    }
}
