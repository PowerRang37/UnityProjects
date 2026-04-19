using UnityEngine;

namespace OmniumLessons
{
    public enum UpgradeType
    {
        HealthBoost     = 0,   // +HP через декоратор
        DamageBoost     = 1,   // +урон в CharacterData
        AttackRadius    = 2,   // +радиус конуса
    }

    // Один апгрейд — все настройки в Inspector
    [CreateAssetMenu(fileName = "UpgradeData", menuName = "ZombieIO/UpgradeData")]
    public class UpgradeData : ScriptableObject
    {
        [Header("Основное")]
        public string       UpgradeName    = "Upgrade";
        public string       Description    = "Описание апгрейда";
        public UpgradeType  Type;
        public Sprite       Icon;

        [Header("Стоимость и прокачка")]
        [Tooltip("Базовая цена первой покупки")]
        public int  BaseCost        = 100;
        [Tooltip("На сколько дорожает каждая следующая покупка")]
        public int  CostIncrement   = 50;
        [Tooltip("Максимальное количество покупок (0 = безлимит)")]
        public int  MaxLevel        = 5;

        [Header("Значение апгрейда за один уровень")]
        [Tooltip("+HP, +урон или +радиус за одну покупку")]
        public float ValuePerLevel  = 25f;

        // Цена с учётом уже купленных уровней
        public int GetCost(int currentLevel)
        {
            return BaseCost + CostIncrement * currentLevel;
        }

        public bool CanBuy(int currentLevel)
        {
            if (MaxLevel <= 0) return true;
            return currentLevel < MaxLevel;
        }
    }
}
