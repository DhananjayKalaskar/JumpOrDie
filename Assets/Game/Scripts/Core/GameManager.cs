using UnityEngine;

namespace JumpOrDie.Game
{
    public class GameManager : MonoBehaviour
    {
        [System.Serializable]
        private class DifficultySettings
        {
            public string difficultyName = "Low";
            public float startingBreakDelay = 1f;
            public float minimumBreakDelay = 0.55f;
            public float reductionPerPoint = 0.008f;
            public int repairEveryJumps = 6;
        }

        [SerializeField] private DifficultySettings[] difficulties =
        {
            new DifficultySettings(),
            new DifficultySettings
            {
                difficultyName = "Medium",
                startingBreakDelay = 0.8f,
                minimumBreakDelay = 0.4f,
                reductionPerPoint = 0.01f,
                repairEveryJumps = 8
            },
            new DifficultySettings
            {
                difficultyName = "High",
                startingBreakDelay = 0.6f,
                minimumBreakDelay = 0.28f,
                reductionPerPoint = 0.012f,
                repairEveryJumps = 11
            }
        };
        [SerializeField] private int selectedDifficulty;
        [SerializeField] private GridManager grid;
        [SerializeField] private ScoreManager scoreManager;
        [SerializeField] private UIManager uiManager;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private EffectsManager effects;

        public static GameManager Instance { get; private set; }
        public EffectsManager Effects => effects;
        public bool IsGameActive { get; private set; }
        public int SelectedDifficulty => selectedDifficulty;
        private bool celebratedBest;
        public string CurrentDifficultyName => GetDifficulty().difficultyName;
        public float CurrentBreakDelay
        {
            get
            {
                DifficultySettings settings = GetDifficulty();
                return Mathf.Max(settings.minimumBreakDelay,
                    settings.startingBreakDelay - scoreManager.CurrentScore * settings.reductionPerPoint);
            }
        }
        public int RepairEveryJumps => GetDifficulty().repairEveryJumps;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            if (grid == null)
            {
                grid = FindObjectOfType<GridManager>();
            }

            if (scoreManager == null)
            {
                scoreManager = GetComponent<ScoreManager>();
            }

            if (uiManager == null)
            {
                uiManager = GetComponent<UIManager>();
            }

            if (audioManager == null)
            {
                audioManager = GetComponent<AudioManager>();
            }
        }

        private void Start()
        {
            scoreManager.ResetScore();
            IsGameActive = false;
            uiManager.ShowStartScreen();
        }

        public void SetDifficulty(int index)
        {
            if (index < 0 || index >= difficulties.Length)
            {
                return;
            }

            selectedDifficulty = index;
            uiManager.RefreshDifficultyButtons();
            uiManager.RefreshScores();
        }

        public void StartGame()
        {
            IsGameActive = true;
            StartMusic();
            scoreManager.ResetScore();
            grid.RestartGrid();
            uiManager.ShowHud();
            celebratedBest = false;
            effects.PlayConfetti(grid.transform.position + Vector3.up * 2f, 2f);
        }

        public void RestartGame()
        {
            StartGame();
        }

        public void ShowMenu()
        {
            IsGameActive = false;
            scoreManager.ResetScore();
            grid.RestartGrid();
            uiManager.ShowStartScreen();
        }

        public void EndGame()
        {
            if (!IsGameActive)
            {
                return;
            }

            IsGameActive = false;
            effects.PlayConfetti(grid.PlayerPosition, 1.2f);
            PlayGameOverSound();
            uiManager.ShowGameOver();
        }

        public void AddPoint()
        {
            string difficultyName = GetDifficulty().difficultyName;
            int previousBest = scoreManager.GetBestScore(difficultyName);
            scoreManager.AddPoint(difficultyName);
            if (scoreManager.CurrentScore > previousBest)
            {
                if (!celebratedBest)
                {
                    celebratedBest = true;
                    effects.PlayConfetti(grid.PlayerPosition + Vector3.up, 2.5f);
                    PlayNewBestSound();
                }
            }

            uiManager.RefreshScores();
        }

        public void StartMusic()
        {
            if (audioManager != null)
            {
                audioManager.StartMusic();
            }
        }

        public void PlayButtonSound() => audioManager?.PlayButton();
        public void PlayJumpSound() => audioManager?.PlayJump();
        public void PlayLandSound() => audioManager?.PlayLand();
        public void PlayCrackSound() => audioManager?.PlayCrack();
        public void PlayFallSound() => audioManager?.PlayFall();
        public void PlayRepairSound() => audioManager?.PlayRepair();
        public void PlayGameOverSound() => audioManager?.PlayGameOver();
        public void PlayNewBestSound() => audioManager?.PlayNewBest();

        public int CurrentScore => scoreManager.CurrentScore;
        public int BestScore => scoreManager.GetBestScore(GetDifficulty().difficultyName);

        private DifficultySettings GetDifficulty()
        {
            return difficulties[Mathf.Clamp(selectedDifficulty, 0, difficulties.Length - 1)];
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
