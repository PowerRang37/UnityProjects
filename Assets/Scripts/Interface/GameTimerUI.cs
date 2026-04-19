using UnityEngine;
using TMPro;

namespace OmniumLessons
{
    // Вешается на текстовый объект таймера в HUD.
    // Отображает оставшееся время до конца уровня в формате M:SS
    public class GameTimerUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI timerText;

        private void Awake()
        {
            if (timerText == null)
                timerText = GetComponent<TextMeshProUGUI>();
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || timerText == null) return;

            float remaining = gm.RemainingTime;
            if (remaining < 0f) remaining = 0f;

            int minutes = (int)(remaining / 60f);
            int seconds = (int)(remaining % 60f);
            timerText.text = $"{minutes}:{seconds:D2}";

            // Красный цвет когда меньше 10 секунд
            timerText.color = remaining <= 10f
                ? Color.red
                : Color.white;
        }
    }
}
