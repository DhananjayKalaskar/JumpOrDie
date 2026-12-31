using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace JumpOrDie.Game
{
    public class UIManager : MonoBehaviour
    {
        private static readonly Color32 Dark = new Color32(7, 24, 29, 224);
        private static readonly Color32 Panel = new Color32(10, 35, 40, 235);
        private static readonly Color32 Muted = new Color32(31, 62, 66, 255);
        private static readonly Color32 Mint = new Color32(108, 228, 183, 255);
        private static readonly Color32 Coral = new Color32(255, 112, 78, 255);
        private static readonly Color32 Paper = new Color32(245, 246, 232, 255);

        [SerializeField] private GameManager gameManager;

        private RectTransform safeArea;
        private GameObject startScreen;
        private GameObject hud;
        private GameObject gameOverScreen;
        private Button[] difficultyButtons;
        private Image[] difficultyImages;
        private TMP_Text[] difficultyLabels;
        private TMP_Text startBestText;
        private TMP_Text scoreText;
        private TMP_Text bestText;
        private TMP_Text gameOverScoreText;
        private TMP_Text gameOverBestText;
        private TMP_Text muteText;
        private Button muteButton;
        private bool isMuted;
        private int lastScreenWidth;
        private int lastScreenHeight;

        private void Awake()
        {
            if (gameManager == null)
            {
                gameManager = FindObjectOfType<GameManager>();
            }

            BuildInterface();
            EnsureEventSystem();
        }

        private void Start()
        {
            isMuted = PlayerPrefs.GetInt("JumpOrDie_Muted", 0) == 1;
            ApplyMute();
            ApplySafeArea();
            ShowStartScreen();
        }

        private void Update()
        {
            if (Screen.width != lastScreenWidth || Screen.height != lastScreenHeight)
            {
                ApplySafeArea();
            }
        }

        public void ShowStartScreen()
        {
            startScreen.SetActive(true);
            hud.SetActive(false);
            gameOverScreen.SetActive(false);
            RefreshDifficultyButtons();
            RefreshScores();
        }

        public void ShowHud()
        {
            startScreen.SetActive(false);
            hud.SetActive(true);
            gameOverScreen.SetActive(false);
            RefreshScores();
        }

        public void ShowGameOver()
        {
            startScreen.SetActive(false);
            hud.SetActive(false);
            gameOverScreen.SetActive(true);
            RefreshScores();
        }

        public void RefreshDifficultyButtons()
        {
            if (difficultyButtons == null || gameManager == null)
            {
                return;
            }

            for (int buttonIndex = 0; buttonIndex < difficultyButtons.Length; buttonIndex++)
            {
                bool selected = buttonIndex == gameManager.SelectedDifficulty;
                difficultyImages[buttonIndex].color = selected ? Mint : Muted;
                difficultyLabels[buttonIndex].color = selected ? Dark : Paper;
            }
        }

        public void RefreshScores()
        {
            if (gameManager == null || scoreText == null)
            {
                return;
            }

            string score = gameManager.CurrentScore.ToString("00");
            string best = gameManager.BestScore.ToString("00");
            scoreText.text = score;
            bestText.text = best;
            gameOverScoreText.text = score;
            gameOverBestText.text = best;
            startBestText.text = "BEST " + gameManager.CurrentDifficultyName.ToUpper() + "  " + best;
        }

        private void BuildInterface()
        {
            GameObject canvasObject = new GameObject("Game UI",
                typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.layer = 5;
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            safeArea = CreateRect("Safe Area", canvasObject.transform, Vector2.zero, Vector2.one);
            BuildStartScreen();
            BuildHud();
            BuildGameOverScreen();
        }

        private void BuildStartScreen()
        {
            startScreen = CreatePanel("Start Screen", safeArea, Dark).gameObject;
            CreateText("Title", startScreen.transform, "JUMP OR DIE", 96, Paper,
                new Vector2(0.06f, 0.69f), new Vector2(0.94f, 0.84f), TextAlignmentOptions.Center, FontStyles.Bold);
            CreateText("Tagline", startScreen.transform, "EVERY LANDING COUNTS", 28, Mint,
                new Vector2(0.08f, 0.64f), new Vector2(0.92f, 0.70f), TextAlignmentOptions.Center, FontStyles.Bold);

            string[] names = { "LOW", "MEDIUM", "HIGH" };
            difficultyButtons = new Button[names.Length];
            difficultyImages = new Image[names.Length];
            difficultyLabels = new TMP_Text[names.Length];
            for (int difficultyIndex = 0; difficultyIndex < names.Length; difficultyIndex++)
            {
                int selectedDifficultyIndex = difficultyIndex;
                float left = 0.06f + difficultyIndex * 0.30f;
                difficultyButtons[difficultyIndex] = CreateButton("Difficulty " + names[difficultyIndex], startScreen.transform,
                    names[difficultyIndex], new Vector2(left, 0.43f), new Vector2(left + 0.28f, 0.52f), Muted, Paper,
                    () => gameManager.SetDifficulty(selectedDifficultyIndex));
                difficultyImages[difficultyIndex] = difficultyButtons[difficultyIndex].GetComponent<Image>();
                difficultyLabels[difficultyIndex] = difficultyButtons[difficultyIndex].GetComponentInChildren<TMP_Text>();
            }

            CreateButton("Play", startScreen.transform, "PLAY", new Vector2(0.22f, 0.31f),
                new Vector2(0.78f, 0.41f), Coral, Dark, gameManager.StartGame);
            startBestText = CreateText("Start Best", startScreen.transform, "BEST LOW  00", 26, Paper,
                new Vector2(0.08f, 0.08f), new Vector2(0.92f, 0.15f), TextAlignmentOptions.Center, FontStyles.Bold);
        }

        private void BuildHud()
        {
            RectTransform panel = CreatePanel("HUD", safeArea, Panel);
            hud = panel.gameObject;
            SetAnchors(panel, new Vector2(0.025f, 0.89f), new Vector2(0.975f, 0.985f));
            CreateText("Score Caption", panel, "SCORE", 22, Mint,
                new Vector2(0.035f, 0.53f), new Vector2(0.30f, 0.93f), TextAlignmentOptions.Left, FontStyles.Bold);
            scoreText = CreateText("Score Value", panel, "00", 38, Paper,
                new Vector2(0.035f, 0.06f), new Vector2(0.30f, 0.64f), TextAlignmentOptions.Left, FontStyles.Bold);
            CreateText("Best Caption", panel, "BEST", 22, Mint,
                new Vector2(0.40f, 0.53f), new Vector2(0.67f, 0.93f), TextAlignmentOptions.Center, FontStyles.Bold);
            bestText = CreateText("Best Value", panel, "00", 38, Paper,
                new Vector2(0.40f, 0.06f), new Vector2(0.67f, 0.64f), TextAlignmentOptions.Center, FontStyles.Bold);
            muteButton = CreateButton("Mute", panel, "SOUND ON", new Vector2(0.75f, 0.13f),
                new Vector2(0.97f, 0.87f), Muted, Paper, ToggleMute);
            muteText = muteButton.GetComponentInChildren<TMP_Text>();
        }

        private void BuildGameOverScreen()
        {
            gameOverScreen = CreatePanel("Game Over Screen", safeArea, Dark).gameObject;
            CreateText("Game Over Title", gameOverScreen.transform, "RUN ENDED", 84, Coral,
                new Vector2(0.08f, 0.68f), new Vector2(0.92f, 0.82f), TextAlignmentOptions.Center, FontStyles.Bold);
            CreateText("Result Caption", gameOverScreen.transform, "SCORE         BEST", 26, Mint,
                new Vector2(0.12f, 0.56f), new Vector2(0.88f, 0.64f), TextAlignmentOptions.Center, FontStyles.Bold);
            gameOverScoreText = CreateText("Result Score", gameOverScreen.transform, "00", 56, Paper,
                new Vector2(0.14f, 0.47f), new Vector2(0.46f, 0.57f), TextAlignmentOptions.Center, FontStyles.Bold);
            gameOverBestText = CreateText("Result Best", gameOverScreen.transform, "00", 56, Paper,
                new Vector2(0.54f, 0.47f), new Vector2(0.86f, 0.57f), TextAlignmentOptions.Center, FontStyles.Bold);
            CreateButton("Retry", gameOverScreen.transform, "RETRY", new Vector2(0.12f, 0.31f),
                new Vector2(0.48f, 0.41f), Mint, Dark, gameManager.RestartGame);
            CreateButton("Menu", gameOverScreen.transform, "MENU", new Vector2(0.52f, 0.31f),
                new Vector2(0.88f, 0.41f), Muted, Paper, gameManager.ShowMenu);
        }

        private void ToggleMute()
        {
            isMuted = !isMuted;
            PlayerPrefs.SetInt("JumpOrDie_Muted", isMuted ? 1 : 0);
            PlayerPrefs.Save();
            ApplyMute();
        }

        private void ApplyMute()
        {
            AudioListener.volume = isMuted ? 0f : 1f;
            if (muteText != null)
            {
                muteText.text = isMuted ? "SOUND OFF" : "SOUND ON";
            }
        }

        private void ApplySafeArea()
        {
            if (safeArea == null || Screen.width == 0 || Screen.height == 0)
            {
                return;
            }

            Rect screenSafeArea = Screen.safeArea;
            safeArea.anchorMin = new Vector2(screenSafeArea.xMin / Screen.width, screenSafeArea.yMin / Screen.height);
            safeArea.anchorMax = new Vector2(screenSafeArea.xMax / Screen.width, screenSafeArea.yMax / Screen.height);
            safeArea.offsetMin = Vector2.zero;
            safeArea.offsetMax = Vector2.zero;
            lastScreenWidth = Screen.width;
            lastScreenHeight = Screen.height;
        }

        private void EnsureEventSystem()
        {
            if (EventSystem.current == null)
            {
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            }
        }

        private static RectTransform CreatePanel(string name, Transform parent, Color color)
        {
            RectTransform rect = CreateRect(name, parent, Vector2.zero, Vector2.one);
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return rect;
        }

        private Button CreateButton(string name, Transform parent, string label, Vector2 min, Vector2 max,
            Color color, Color textColor, UnityAction action)
        {
            RectTransform rect = CreateRect(name, parent, min, max);
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(() =>
            {
                if (gameManager != null)
                {
                    gameManager.StartMusic();
                    gameManager.PlayButtonSound();
                }

                action.Invoke();
            });
            ColorBlock colors = button.colors;
            colors.normalColor = color;
            colors.highlightedColor = Color.Lerp(color, Paper, 0.16f);
            colors.pressedColor = Color.Lerp(color, Dark, 0.2f);
            colors.selectedColor = colors.highlightedColor;
            button.colors = colors;
            TMP_Text text = CreateText(name + " Label", rect, label, 30, textColor,
                Vector2.zero, Vector2.one, TextAlignmentOptions.Center, FontStyles.Bold);
            text.raycastTarget = false;
            return button;
        }

        private static TMP_Text CreateText(string name, Transform parent, string value, float size, Color color,
            Vector2 min, Vector2 max, TextAlignmentOptions alignment, FontStyles style)
        {
            RectTransform rect = CreateRect(name, parent, min, max);
            TMP_Text text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.text = value;
            text.font = TMP_Settings.defaultFontAsset;
            text.fontSize = size;
            text.color = color;
            text.fontStyle = style;
            text.alignment = alignment;
            text.enableWordWrapping = false;
            text.raycastTarget = false;
            return text;
        }

        private static RectTransform CreateRect(string name, Transform parent, Vector2 min, Vector2 max)
        {
            GameObject item = new GameObject(name, typeof(RectTransform));
            item.layer = 5;
            RectTransform rect = item.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            SetAnchors(rect, min, max);
            return rect;
        }

        private static void SetAnchors(RectTransform rect, Vector2 min, Vector2 max)
        {
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}