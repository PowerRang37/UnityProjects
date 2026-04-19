using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace OmniumLessons
{
    // Вешается на префаб одной карточки апгрейда в магазине.
    // Настраивается автоматически через UpgradeShopUI.
    public class UpgradeCardUI : MonoBehaviour
    {
        [Header("UI элементы карточки")]
        [SerializeField] private Image            iconImage;
        [SerializeField] private TextMeshProUGUI  nameText;
        [SerializeField] private TextMeshProUGUI  descriptionText;
        [SerializeField] private TextMeshProUGUI  costText;
        [SerializeField] private TextMeshProUGUI  levelText;      // "Ур. 2 / 5"
        [SerializeField] private Button           buyButton;
        [SerializeField] private Image            buttonBackground; // серый если недоступно

        [Header("Цвета кнопки")]
        [SerializeField] private Color colorAffordable   = new Color(0.2f, 0.8f, 0.3f);
        [SerializeField] private Color colorCannotAfford = new Color(0.5f, 0.5f, 0.5f);
        [SerializeField] private Color colorMaxLevel     = new Color(0.7f, 0.6f, 0.2f);

        private UpgradeData    _data;
        private UpgradeService _service;

        public void Setup(UpgradeData data, UpgradeService service)
        {
            _data    = data;
            _service = service;

            if (iconImage       != null) iconImage.sprite     = data.Icon;
            if (nameText        != null) nameText.text        = data.UpgradeName;
            if (descriptionText != null) descriptionText.text = data.Description;

            buyButton?.onClick.RemoveAllListeners();
            buyButton?.onClick.AddListener(OnBuyClicked);

            // Подписываемся на покупки чтобы обновить состояние карточки
            _service.OnUpgradePurchased += Refresh;

            Refresh();
        }

        private void Refresh()
        {
            if (_data == null || _service == null) return;

            int currentLevel = _service.GetLevel(_data);
            bool maxed       = !_data.CanBuy(currentLevel);
            bool canAfford   = _service.CanAfford(_data);

            // Уровень
            if (levelText != null)
            {
                string maxStr = _data.MaxLevel > 0 ? $"/ {_data.MaxLevel}" : "";
                levelText.text = $"Ур. {currentLevel} {maxStr}";
            }

            // Цена
            if (costText != null)
                costText.text = maxed ? "МАКС" : $"{_service.GetNextCost(_data)} очков";

            // Кнопка
            if (buyButton != null)
                buyButton.interactable = !maxed && canAfford;

            if (buttonBackground != null)
            {
                if (maxed)         buttonBackground.color = colorMaxLevel;
                else if (canAfford) buttonBackground.color = colorAffordable;
                else               buttonBackground.color = colorCannotAfford;
            }
        }

        private void OnBuyClicked()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;

            var player = gm.CharacterFactory.Player as PlayerCharacter;
            if (player == null) return;

            _service.TryPurchase(_data, player);
        }

        private void OnDestroy()
        {
            if (_service != null)
                _service.OnUpgradePurchased -= Refresh;
        }
    }
}
