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

        [Header("Death Menu")]
        [SerializeField] private TextMeshProUGUI deathScoreText;

        [Header("Settings UI")]
        [SerializeField] private Slider masterVolumeSlider;
        [SerializeField] private Slider musicVolumeSlider; // если будет отдельная музыка
        [SerializeField] private TMP_Dropdown graphicsDropdown;
        [SerializeField] private TextMeshProUGUI graphicsFeedbackText;

        private void Start()
        {
            // Загружаем громкость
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
            if (mainMenuWindow) mainMenuWindow.SetActive(false);
            if (hudWindow) hudWindow.SetActive(false);
            if (pauseWindow) pauseWindow.SetActive(false);
            if (upgradesWindow) upgradesWindow.SetActive(false);
            if (settingsWindow) settingsWindow.SetActive(false);
            if (deathWindow) deathWindow.SetActive(false);
        }

        public void ShowMainMenu()
        {
            Time.timeScale = 1f;
            SetAllWindowsInactive();
            if (mainMenuWindow) mainMenuWindow.SetActive(true);
        }

        public void StartGame()
        {
            Time.timeScale = 1f;
            SetAllWindowsInactive();
            if (hudWindow) hudWindow.SetActive(true);
            GameManager.Instance.StartGame();
        }

        public void Pause()
        {
            if (GameManager.Instance == null || !GameManager.Instance.CharacterFactory.Player.LiveComponent.IsAlive) return;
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

        public void OpenUpgrades()
        {
            if (upgradesWindow == null) return;
            SetAllWindowsInactive();
            upgradesWindow.SetActive(true);
        }

        public void CloseUpgrades()
        {
            if (upgradesWindow == null) return;
            upgradesWindow.SetActive(false);
            if (GameManager.Instance.CharacterFactory.Player.LiveComponent.IsAlive)
                if (hudWindow) hudWindow.SetActive(true);
        }

        public void ShowSettings()
        {
            SetAllWindowsInactive();
            if (settingsWindow) settingsWindow.SetActive(true);
        }

        public void CloseSettings()
        {
            if (settingsWindow) settingsWindow.SetActive(false);
        }

        public void ApplyGraphicsSettings()
        {
            if (graphicsDropdown == null) return;
            int level = graphicsDropdown.value;

            // Фейк (можно QualitySettings.SetQualityLevel(level), но не обязательно)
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

        public void ShowDeathMenu(int score)
        {
            Time.timeScale = 0f;
            SetAllWindowsInactive();
            if (deathWindow) deathWindow.SetActive(true);
            if (deathScoreText) deathScoreText.text = $"ТВОЙ СЧЁТ: {score}\n\nНе сдавайся, воин!";
        }

        public void RestartGame() => GameManager.Instance.RestartLevel();

        public void ExitToMainMenu()
        {
            Time.timeScale = 1f;
            GameManager.Instance.ReturnToMainMenu();
            ShowMainMenu();
        }

        public void QuitGame() => Application.Quit();
    }
}