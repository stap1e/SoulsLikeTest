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

        private PlayerStats stats; private LockOnTarget lockOn; private Camera cam;

        void Start()
        {
            stats = FindObjectOfType<PlayerStats>(); lockOn = FindObjectOfType<LockOnTarget>(); cam = Camera.main;
            if (stats)
            {
                stats.Health.OnHealthChanged.AddListener(v => healthBar?.UpdateValue(v, stats.Health.MaxHealth));
                stats.Stamina.OnStaminaChanged.AddListener(v => staminaBar?.UpdateValue(v, stats.Stamina.MaxStamina));
                stats.Stamina.OnStaminaExhausted.AddListener(() => staminaBar?.SetExhausted(true));
                stats.Stamina.OnStaminaRecovered.AddListener(() => staminaBar?.SetExhausted(false));
                stats.OnPlayerDeath += () => { if (deathText) { deathText.SetActive(true); Invoke(nameof(HideDeath), deathTextDuration); } };
            }
            healthBar?.Initialize(stats.Health.CurrentHealth, stats.Health.MaxHealth);
            staminaBar?.Initialize(stats.Stamina.CurrentStamina, stats.Stamina.MaxStamina);
            if (lockOnIndicator) lockOnIndicator.SetActive(false);
            if (deathText) deathText.SetActive(false);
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
