using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace OmniumLessons
{
    public class PlayerProgressUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private Image expFillImage;

        private void Start()
        {
            // Пробуем подписаться с задержкой
            InvokeRepeating(nameof(TryInitialize), 0.2f, 0.3f);
        }

        private void TryInitialize()
        {
            var gm = GameManager.Instance;

            if (gm == null)
            {
                Debug.LogWarning("PlayerProgressUI: GameManager.Instance == null");
                return;
            }

            if (gm.ScoreManager == null)
            {
                Debug.LogWarning("PlayerProgressUI: gm.ScoreManager == null");
                return;
            }

            if (gm.ScoreManager.Progression == null)
            {
                Debug.LogWarning("PlayerProgressUI: gm.ScoreManager.Progression == null");
                return;
            }

            // Если дошли сюда — всё хорошо
            CancelInvoke(nameof(TryInitialize));

            var sm = gm.ScoreManager;

            sm.OnLevelChanged += UpdateLevel;
            sm.OnExpChanged += UpdateExpBar;

            UpdateLevel(sm.Progression.CurrentLevel);
            UpdateExpBar(sm.Progression.GetExpNormalized());

            Debug.Log("✅ PlayerProgressUI успешно подключился к прогрессии!");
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
            var sm = GameManager.Instance?.ScoreManager;
            if (sm == null) return;

            sm.OnLevelChanged -= UpdateLevel;
            sm.OnExpChanged -= UpdateExpBar;
        }
    }
}