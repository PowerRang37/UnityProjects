using UnityEngine;

namespace OmniumLessons
{
    [CreateAssetMenu(fileName = "PlayerProgressionData", menuName = "ZombieIO/PlayerProgressionData")]
    public class PlayerProgressionData : ScriptableObject
    {
        [Header("Progression Settings")]
        [SerializeField]
        private int[] _expPerLevel =
        {
            100, 150, 200, 275, 375,
            500, 650, 850, 1100, 1400
        };

        // Максимальный уровень = длина массива
        public int MaxLevel => _expPerLevel.Length;

        [Header("Current Session (Runtime — не сохраняется)")]
        public int CurrentLevel = 1;
        public int CurrentExp = 0;

        // Сколько опыта нужно до следующего уровня
        public int ExpToNextLevel => CurrentLevel <= MaxLevel
            ? _expPerLevel[CurrentLevel - 1]
            : 0;

        // Вызывается при старте новой игры — сбрасывает сессию
        public void ResetSession()
        {
            CurrentLevel = 1;
            CurrentExp = 0;
        }

        // Возвращает true если был левел-ап
        public bool AddExperience(int amount)
        {
            // Если достигли макс уровня — опыт не даём
            if (CurrentLevel >= MaxLevel) return false;

            CurrentExp += amount;
            bool leveledUp = false;

            // Проверяем левел-ап в цикле (вдруг сразу несколько уровней)
            while (CurrentLevel < MaxLevel && CurrentExp >= ExpToNextLevel)
            {
                CurrentExp -= ExpToNextLevel;
                CurrentLevel++;
                leveledUp = true;
            }

            // На максимальном уровне обнуляем лишний опыт
            if (CurrentLevel >= MaxLevel)
                CurrentExp = 0;

            return leveledUp;
        }

        // Нормализованное значение для UI бара (0f — 1f)
        public float GetExpNormalized()
        {
            if (CurrentLevel >= MaxLevel) return 1f;
            if (ExpToNextLevel <= 0) return 0f;
            return (float)CurrentExp / ExpToNextLevel;
        }
    }
}