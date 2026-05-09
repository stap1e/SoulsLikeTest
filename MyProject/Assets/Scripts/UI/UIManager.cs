using UnityEngine;
using TMPro;

namespace SoulsLike
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private StatBarUI healthBar, staminaBar;
        [SerializeField] private GameObject lockOnIndicator, deathText;
        [SerializeField] private RectTransform lockOnDot;
        [SerializeField] private float deathTextDuration = 2f;
        [SerializeField] private TextMeshProUGUI interactPrompt;
        [SerializeField] private BonfireMenuUI bonfireMenu;

        private PlayerStats stats; private LockOnTarget lockOn; private Camera cam; private PlayerInput playerInput;

        void Start()
        {
            stats = FindObjectOfType<PlayerStats>(); lockOn = FindObjectOfType<LockOnTarget>(); cam = Camera.main;
            playerInput = stats ? stats.GetComponent<PlayerInput>() : FindObjectOfType<PlayerInput>();
            if (stats)
            {
                stats.Health.OnHealthChanged.AddListener(v => healthBar?.UpdateValue(v, stats.Health.MaxHealth));
                stats.Stamina.OnStaminaChanged.AddListener(v => staminaBar?.UpdateValue(v, stats.Stamina.MaxStamina));
                stats.Stamina.OnStaminaExhausted.AddListener(() => staminaBar?.SetExhausted(true));
                stats.Stamina.OnStaminaRecovered.AddListener(() => staminaBar?.SetExhausted(false));
                stats.OnPlayerDeath += () => { if (deathText) { deathText.SetActive(true); Invoke(nameof(HideDeath), deathTextDuration); } };
                healthBar?.Initialize(stats.Health.CurrentHealth, stats.Health.MaxHealth);
                staminaBar?.Initialize(stats.Stamina.CurrentStamina, stats.Stamina.MaxStamina);
            }
            if (lockOnIndicator) lockOnIndicator.SetActive(false);
            if (deathText) deathText.SetActive(false);
            if (bonfireMenu) bonfireMenu.Close();
        }

        void Update()
        {
            if (!lockOn || !lockOnIndicator) return;
            bool active = lockOn.HasTarget;
            lockOnIndicator.SetActive(active);
            if (active && lockOnDot && cam) { var sp = cam.WorldToScreenPoint(lockOn.CurrentTarget.position); if (sp.z > 0) lockOnDot.position = sp; }
        }

        void HideDeath() { if (deathText) deathText.SetActive(false); }

        public void ShowInteract(string t) { if (interactPrompt) { interactPrompt.text = t; interactPrompt.gameObject.SetActive(true); } }
        public void HideInteract() { if (interactPrompt) interactPrompt.gameObject.SetActive(false); }
        public bool IsBonfireMenuOpen => bonfireMenu && bonfireMenu.IsOpen;

        public void OpenBonfireMenu(Bonfire bonfire)
        {
            if (!bonfireMenu || !bonfire)
                return;

            bonfireMenu.Open(bonfire);
            SetBonfireMenuActive(true);
            HideInteract();
        }

        public void CloseBonfireMenu()
        {
            if (!bonfireMenu)
                return;

            bonfireMenu.Close();
            SetBonfireMenuActive(false);
        }

        void SetBonfireMenuActive(bool active)
        {
            playerInput?.SetInputBlocked(active);
            Cursor.lockState = active ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = active;
        }

        void OnDestroy()
        {
            if (stats)
            {
                stats.Health.OnHealthChanged.RemoveAllListeners();
                stats.Stamina.OnStaminaChanged.RemoveAllListeners();
            }
        }
    }
}
