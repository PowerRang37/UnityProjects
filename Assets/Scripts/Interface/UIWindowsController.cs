using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace OmniumLessons
{
    public class UIWindowsController : MonoBehaviour
    {
        [Header("Windows")]
        [SerializeField] private GameObject mainMenuWindow;
        [SerializeField] private GameObject hudWindow;
        [SerializeField] private GameObject pauseWindow;
        [SerializeField] private GameObject upgradesWindow;
        [SerializeField] private GameObject settingsWindow;
        [SerializeField] private GameObject deathWindow;
        [SerializeField] private GameObject levelCompleteWindow;   // НОВОЕ

        [Header("Hero Display")]
        [SerializeField] private MenuHeroDisplay heroDisplay;

        [Header("HUD")]
        [SerializeField] private PlayerProgressUI playerProgressUI;

        [Header("Level Complete Menu")]
        [SerializeField] private TextMeshProUGUI levelCompleteTitle;    // "УРОВЕНЬ 1 ПРОЙДЕН!"
        [SerializeField] private TextMeshProUGUI levelCompleteScore;    // "Очки: 350"
        [SerializeField] private TextMeshProUGUI levelCompleteKills;    // "Убито: 5"

        [Header("Death Menu")]
        [SerializeField] private TextMeshProUGUI killCountText;
        [SerializeField] private TextMeshProUGUI killScriptText;
        [SerializeField] private TextMeshProUGUI levelCountText;
        [SerializeField] private TextMeshProUGUI levelScriptText;
        [SerializeField] private TextMeshProUGUI deathScoreText;

        [Header("Settings UI")]
        [SerializeField] private Slider          masterVolumeSlider;
        [SerializeField] private TMP_Dropdown    graphicsDropdown;
        [SerializeField] private TextMeshProUGUI graphicsFeedbackText;

        private void Start()
        {
            if (masterVolumeSlider != null)
            {
                float savedVol = PlayerPrefs.GetFloat("MasterVolume", 1f);
                masterVolumeSlider.value = savedVol;
                AudioListener.volume = savedVol;
            }
            ShowMainMenu();
        }

        private void SetAllWindowsInactive()
        {
            if (mainMenuWindow)      mainMenuWindow.SetActive(false);
            if (hudWindow)           hudWindow.SetActive(false);
            if (pauseWindow)         pauseWindow.SetActive(false);
            if (upgradesWindow)      upgradesWindow.SetActive(false);
            if (settingsWindow)      settingsWindow.SetActive(false);
            if (deathWindow)         deathWindow.SetActive(false);
            if (levelCompleteWindow) levelCompleteWindow.SetActive(false);
        }

        public void ShowMainMenu()
        {
            Time.timeScale = 1f;
            SetAllWindowsInactive();
            if (mainMenuWindow) mainMenuWindow.SetActive(true);
            heroDisplay?.SetVisible(true);
        }

        public void StartGame()
        {
            Time.timeScale = 1f;
            SetAllWindowsInactive();
            if (hudWindow) hudWindow.SetActive(true);
            heroDisplay?.SetVisible(false);
            GameManager.Instance.StartGame();
            playerProgressUI?.Initialize(GameManager.Instance.ScoreManager);
        }

        public void Pause()
        {
            var gm = GameManager.Instance;
            if (gm == null || !gm.CharacterFactory.Player.LiveComponent.IsAlive) return;
            Time.timeScale = 0f;
            SetAllWindowsInactive();
            if (pauseWindow) pauseWindow.SetActive(true);
        }

        public void Resume()
        {
            Time.timeScale = 1f;
            SetAllWindowsInactive();
            if (hudWindow) hudWindow.SetActive(true);
        }

        // Экран "Уровень пройден" — показывается после победы, перед магазином
        public void ShowLevelCompleteMenu(int level, int score, int kills)
        {
            Time.timeScale = 0f;
            SetAllWindowsInactive();
            if (levelCompleteWindow) levelCompleteWindow.SetActive(true);

            if (levelCompleteTitle)  levelCompleteTitle.text  = $"УРОВЕНЬ {level} ПРОЙДЕН!";
            if (levelCompleteScore)  levelCompleteScore.text  = $"Очки: {score}";
            if (levelCompleteKills)  levelCompleteKills.text  = $"Убито: {kills}";
        }

        // Кнопка "Следующий уровень" на экране победы
        public void GoToNextLevel()
        {
            Time.timeScale = 1f;
            SetAllWindowsInactive();
            if (hudWindow) hudWindow.SetActive(true);
            GameManager.Instance.GoToNextLevel();
        }

        // Кнопка "Выбрать апгрейды" на экране победы — открывает магазин
        public void GoToUpgradesFromVictory()
        {
            Time.timeScale = 1f;
            SetAllWindowsInactive();
            if (hudWindow)      hudWindow.SetActive(true);
            if (upgradesWindow) upgradesWindow.SetActive(true);
            // Игра НЕ возобновляется — ResumeAfterUpgrades вызовется после выбора
        }

        public void OpenUpgrades()
        {
            if (upgradesWindow == null) return;
            if (hudWindow) hudWindow.SetActive(true);
            upgradesWindow.SetActive(true);
        }

        public void CloseUpgrades()
        {
            if (upgradesWindow) upgradesWindow.SetActive(false);
        }

        public void ShowSettings()
        {
            SetAllWindowsInactive();
            if (settingsWindow) settingsWindow.SetActive(true);
        }

        public void CloseSettings()
        {
            if (settingsWindow) settingsWindow.SetActive(false);
            heroDisplay?.SetVisible(true);
            if (mainMenuWindow) mainMenuWindow.SetActive(true);
        }

        public void ApplyGraphicsSettings()
        {
            if (graphicsFeedbackText != null)
            {
                graphicsFeedbackText.text = "Графика поставлена на УЛЬТРА ЭПИК РЕЖИМ!\nЗомби теперь в 8K и с RTX... шутка 😂";
                graphicsFeedbackText.gameObject.SetActive(true);
                Invoke(nameof(HideGraphicsFeedback), 4f);
            }
        }

        private void HideGraphicsFeedback() => graphicsFeedbackText?.gameObject.SetActive(false);

        public void SetMasterVolume(float value)
        {
            AudioListener.volume = value;
            PlayerPrefs.SetFloat("MasterVolume", value);
        }

        public void ShowDeathMenu(int score) => ShowDeathMenu(score, 0, 1);

        public void ShowDeathMenu(int score, int kills, int level)
        {
            Time.timeScale = 0f;
            SetAllWindowsInactive();
            if (deathWindow) deathWindow.SetActive(true);

            if (killCountText)  killCountText.text  = "KILLED ENEMIES";
            if (levelCountText) levelCountText.text = "LEVEL";
            if (killScriptText)  killScriptText.text  = kills.ToString();
            if (levelScriptText) levelScriptText.text = level.ToString();
            if (deathScoreText)  deathScoreText.text  = $"СЧЁТ: {score}";
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;
            SetAllWindowsInactive();
            if (hudWindow) hudWindow.SetActive(true);
            GameManager.Instance.RestartLevel();
            playerProgressUI?.Initialize(GameManager.Instance.ScoreManager);
        }

        public void ExitToMainMenu()
        {
            Time.timeScale = 1f;
            GameManager.Instance.ReturnToMainMenu();
            ShowMainMenu();
        }

        public void QuitGame() => Application.Quit();
    }
}
