using UnityEngine;

namespace SoulsLike
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        public enum GameState { Playing, Paused, Dead, Resting }
        public GameState CurrentState { get; private set; } = GameState.Playing;
        [SerializeField] private bool lockCursorOnStart = true;
        private PlayerStats playerStats;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this; DontDestroyOnLoad(gameObject);
        }

        void Start()
        {
            if (lockCursorOnStart) { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
            playerStats = FindObjectOfType<PlayerStats>();
            if (playerStats) { playerStats.OnPlayerDeath += () => SetState(GameState.Dead); playerStats.OnPlayerRevived += () => SetState(GameState.Playing); }
        }

        public void SetState(GameState s)
        {
            CurrentState = s;
            switch (s)
            {
                case GameState.Paused: Time.timeScale = 0f; Cursor.lockState = CursorLockMode.None; Cursor.visible = true; break;
                case GameState.Dead: Time.timeScale = 1f; Cursor.lockState = CursorLockMode.None; Cursor.visible = true; break;
                default: Time.timeScale = 1f; Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; break;
            }
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                SetState(CurrentState == GameState.Playing ? GameState.Paused : GameState.Playing);
        }
    }
}
