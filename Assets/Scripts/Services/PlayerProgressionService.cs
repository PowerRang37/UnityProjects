namespace OmniumLessons
{
    // Сервис хранит только динамические данные текущей сессии
    // ScriptableObject больше не загрязняется runtime состоянием
    public class PlayerProgressionService
    {
        private readonly PlayerProgressionData _data;

        public int CurrentLevel { get; private set; } = 1;
        public int CurrentExp { get; private set; } = 0;

        public int ExpToNextLevel => _data.GetExpRequired(CurrentLevel);
        public int MaxLevel => _data.MaxLevel;

        public PlayerProgressionService(PlayerProgressionData data)
        {
            _data = data;
            ResetSession();
        }

        public void ResetSession()
        {
            CurrentLevel = 1;
            CurrentExp = 0;
        }

        public bool AddExperience(int amount)
        {
            if (CurrentLevel >= MaxLevel) return false;

            CurrentExp += amount;
            bool leveledUp = false;

            while (CurrentLevel < MaxLevel && CurrentExp >= ExpToNextLevel)
            {
                CurrentExp -= ExpToNextLevel;
                CurrentLevel++;
                leveledUp = true;
            }

            if (CurrentLevel >= MaxLevel)
                CurrentExp = 0;

            return leveledUp;
        }

        public float GetExpNormalized()
        {
            if (CurrentLevel >= MaxLevel) return 1f;
            if (ExpToNextLevel <= 0) return 0f;
            return (float)CurrentExp / ExpToNextLevel;
        }
    }
}