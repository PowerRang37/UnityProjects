using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace OmniumLessons
{
    // Вешается на корневой объект окна магазина апгрейдов (upgradesWindow).
    // Создаёт карточки из списка UpgradeData, показывает текущий баланс очков.
    public class UpgradeShopUI : MonoBehaviour
    {
        [Header("Карточки")]
        [SerializeField] private UpgradeCardUI cardPrefab;    // префаб одной карточки
        [SerializeField] private Transform     cardsContainer; // Grid/Vertical Layout

        [Header("Данные апгрейдов (назначить в Inspector)")]
        [SerializeField] private UpgradeData[] upgrades;

        [Header("Баланс")]
        [SerializeField] private TextMeshProUGUI scoreText;   // "Очки: 350"

        [Header("Кнопка продолжить")]
        [SerializeField] private Button continueButton;

        private void Start()
        {
            if (continueButton != null)
                continueButton.onClick.AddListener(OnContinueClicked);
        }

        private void OnEnable()
        {
            BuildCards();
            RefreshScore();

            // Подписываемся на изменения очков пока окно открыто
            var sm = GameManager.Instance?.ScoreManager;
            if (sm != null) sm.OnScoreChanged += OnScoreChanged;
        }

        private void OnDisable()
        {
            var sm = GameManager.Instance?.ScoreManager;
            if (sm != null) sm.OnScoreChanged -= OnScoreChanged;
        }

        private void BuildCards()
        {
            // Чистим старые карточки (на случай повторного открытия)
            foreach (Transform child in cardsContainer)
                Destroy(child.gameObject);

            var gm = GameManager.Instance;
            if (gm == null || upgrades == null) return;

            foreach (var upgradeData in upgrades)
            {
                if (upgradeData == null) continue;
                var card = Instantiate(cardPrefab, cardsContainer);
                card.Setup(upgradeData, gm.UpgradeService);
            }
        }

        private void RefreshScore()
        {
            var gm = GameManager.Instance;
            if (scoreText != null && gm != null)
                scoreText.text = $"Очки: {gm.ScoreManager.GameScore}";
        }

        private void OnScoreChanged(int newScore)
        {
            if (scoreText != null)
                scoreText.text = $"Очки: {newScore}";
        }

        private void OnContinueClicked()
        {
            GameManager.Instance?.ResumeAfterUpgrades();
            // UIWindowsController закрывает окно через CloseUpgrades
            FindObjectOfType<UIWindowsController>()?.CloseUpgrades();
        }
    }
}
