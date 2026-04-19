using UnityEngine;

namespace OmniumLessons
{
    // —труктура одного уровн€ Ч видна в Inspector как именованна€ запись
    [System.Serializable]
    public class LevelData
    {
        public string LevelName = "Level 1";
        public int ExpRequired = 100;
    }

    // ScriptableObject Ч только статичные настройки, никаких runtime данных
    [CreateAssetMenu(fileName = "PlayerProgressionData", menuName = "ZombieIO/PlayerProgressionData")]
    public class PlayerProgressionData : ScriptableObject
    {
        [Header("Progression Settings")]
        [SerializeField]
        private LevelData[] _levels =
        {
            new LevelData { LevelName = "Level 1", ExpRequired = 100 },
            new LevelData { LevelName = "Level 2", ExpRequired = 150 },
            new LevelData { LevelName = "Level 3", ExpRequired = 200 },
        };

        public int MaxLevel => _levels.Length;

        public int GetExpRequired(int level)
        {
            int index = level - 1;
            if (index < 0 || index >= _levels.Length) return 0;
            return _levels[index].ExpRequired;
        }

        public string GetLevelName(int level)
        {
            int index = level - 1;
            if (index < 0 || index >= _levels.Length) return $"Level {level}";
            return _levels[index].LevelName;
        }
    }
}