using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace OmniumLessons
{
    // Инициализируется явно через Initialize() — вызывается из UIWindowsController при старте игры.
    // Больше не использует InvokeRepeating для поиска GameManager.
    public class PlayerProgressUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private Image expFillImage;

        private ScoreManager _scoreManager;

        // Вызвать после того, как ScoreManager создан (из UIWindowsController.StartGame или GameManager)
        public void Initialize(ScoreManager scoreManager)
        {
            if (_scoreManager != null)
            {
                _scoreManager.OnLevelChanged -= UpdateLevel;
                _scoreManager.OnExpChanged  -= UpdateExpBar;
            }

            _scoreManager = scoreManager;
            _scoreManager.OnLevelChanged += UpdateLevel;
            _scoreManager.OnExpChanged  += UpdateExpBar;

            UpdateLevel(_scoreManager.Progression.CurrentLevel);
            UpdateExpBar(_scoreManager.Progression.GetExpNormalized());
        }

        public void UpdateLevel(int level)
        {
            if (levelText != null)
                levelText.text = $"Lv. {level}";
        }

        public void UpdateExpBar(float normalized)
        {
            if (expFillImage != null)
                expFillImage.fillAmount = normalized;
        }

        private void OnDisable()
        {
            if (_scoreManager == null) return;
            _scoreManager.OnLevelChanged -= UpdateLevel;
            _scoreManager.OnExpChanged  -= UpdateExpBar;
        }
    }
}
