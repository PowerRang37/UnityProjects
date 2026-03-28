using System;
using UnityEngine;

namespace OmniumLessons
{
    public class ScoreManager
    {
        private const string SESSION_SCORE_MAX = "save_score_max";
        private const string CURRENT_SCORE = "save_current_score";

        public event Action<int> OnScoreChanged;
        public event Action<int> OnLevelChanged;     // новый
        public event Action<float> OnExpChanged;     // новый

        private int _gameScore;
        private int _globalGameScore;
        private int _scoreMax;

        public int GameScore => _gameScore;
        public int GlobalGameScore { get; private set; }
        public int ScoreMax => _scoreMax;
        public bool IsNewScoreRecord { get; private set; }

        // Прогрессия
        public PlayerProgressionData Progression { get; private set; }

        public ScoreManager(PlayerProgressionData progressionData)
        {
            _gameScore = 0;
            _scoreMax = PlayerPrefs.GetInt(SESSION_SCORE_MAX, 0);
            _globalGameScore = PlayerPrefs.GetInt(CURRENT_SCORE, 0);
            IsNewScoreRecord = false;

            Progression = progressionData;
            if (Progression != null)
                Progression.ResetSession();
        }

        public void StartGame()
        {
            _gameScore = 0;
            IsNewScoreRecord = false;
            Progression?.ResetSession();

            OnLevelChanged?.Invoke(Progression?.CurrentLevel ?? 1);
            OnExpChanged?.Invoke(Progression?.GetExpNormalized() ?? 0f);
        }

        public void AddScore(int scoreCost)
        {
            _gameScore += scoreCost;
            OnScoreChanged?.Invoke(_gameScore);

            // Добавляем опыт
            if (GameManager.Instance?.GameData?.ProgressionData != null)
            {
                int expGained = GameManager.Instance.GameData.BaseExperience;
                bool leveledUp = Progression.AddExperience(expGained);

                if (leveledUp)
                    OnLevelChanged?.Invoke(Progression.CurrentLevel);

                OnExpChanged?.Invoke(Progression.GetExpNormalized());
            }

            if (_gameScore > _scoreMax)
            {
                _scoreMax = _gameScore;
                PlayerPrefs.SetInt(SESSION_SCORE_MAX, _scoreMax);
                IsNewScoreRecord = true;
            }
        }

        public void CompleteMatch()
        {
            GlobalGameScore += _gameScore;
        }
    }
}