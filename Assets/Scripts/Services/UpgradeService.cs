using System;
using System.Collections.Generic;

namespace OmniumLessons
{
    // Хранит состояние купленных апгрейдов и применяет их к персонажу.
    // Не MonoBehaviour — чистая логика, как PlayerProgressionService.
    public class UpgradeService
    {
        // Сколько раз куплен каждый апгрейд в текущей сессии
        private readonly Dictionary<UpgradeData, int> _purchasedLevels
            = new Dictionary<UpgradeData, int>();

        private readonly ScoreManager _scoreManager;

        public event Action OnUpgradePurchased;

        public UpgradeService(ScoreManager scoreManager)
        {
            _scoreManager = scoreManager;
        }

        // Сколько раз уже куплен этот апгрейд
        public int GetLevel(UpgradeData upgrade)
        {
            return _purchasedLevels.TryGetValue(upgrade, out int lvl) ? lvl : 0;
        }

        // Цена следующей покупки
        public int GetNextCost(UpgradeData upgrade)
        {
            return upgrade.GetCost(GetLevel(upgrade));
        }

        // Можно ли купить (очки + лимит уровней)
        public bool CanAfford(UpgradeData upgrade)
        {
            if (!upgrade.CanBuy(GetLevel(upgrade))) return false;
            return _scoreManager.GameScore >= GetNextCost(upgrade);
        }

        // Покупка: списывает очки и применяет апгрейд к игроку
        public bool TryPurchase(UpgradeData upgrade, PlayerCharacter player)
        {
            if (!CanAfford(upgrade)) return false;

            int cost = GetNextCost(upgrade);
            _scoreManager.SpendScore(cost);

            // Увеличиваем уровень апгрейда
            _purchasedLevels[upgrade] = GetLevel(upgrade) + 1;

            // Применяем эффект
            ApplyUpgrade(upgrade, player);

            OnUpgradePurchased?.Invoke();
            return true;
        }

        private void ApplyUpgrade(UpgradeData upgrade, PlayerCharacter player)
        {
            int value = (int)upgrade.ValuePerLevel;

            switch (upgrade.Type)
            {
                case UpgradeType.HealthBoost:
                    player.ApplySkill_HealthBoost(value);
                    break;

                case UpgradeType.DamageBoost:
                    player.CharacterData.ApplyDamageBoost(value);
                    break;

                case UpgradeType.AttackRadius:
                    player.CharacterData.ApplyRadiusBoost(upgrade.ValuePerLevel);
                    break;
            }
        }

        // Сброс при рестарте
        public void Reset()
        {
            _purchasedLevels.Clear();
        }
    }
}
