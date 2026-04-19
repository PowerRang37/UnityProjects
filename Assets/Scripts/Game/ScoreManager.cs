using System;
using UnityEngine;

namespace OmniumLessons
{
    public class ScoreManager
    {
        private const string SESSION_SCORE_MAX = "save_score_max";

        public event Action<int>   OnScoreChanged;
        public event Action<int>   OnLevelChanged;
        public event Action<float> OnExpChanged;

        private int _gameScore;
        private int _scoreMax;
        private readonly GameData _gameData;

        public int  GameScore        => _gameScore;
        public int  GlobalGameScore  { get; private set; }
        public int  ScoreMax         => _scoreMax;
        public bool IsNewScoreRecord { get; private set; }

        public PlayerProgressionService Progression { get; private set; }

        public ScoreManager(GameData gameData)
        {
            _gameData  = gameData;
            _gameScore = 0;
            _scoreMax  = PlayerPrefs.GetInt(SESSION_SCORE_MAX, 0);
            IsNewScoreRecord = false;

            Progression = new PlayerProgressionService(gameData.ProgressionData);
        }

        public void StartGame()
        {
            _gameScore = 0;
            IsNewScoreRecord = false;
            Progression?.ResetSession();

            OnLevelChanged?.Invoke(Progression?.CurrentLevel ?? 1);
            OnExpChanged?.Invoke(Progression?.GetExpNormalized() ?? 0f);
            OnScoreChanged?.Invoke(_gameScore);
        }

        public void AddScore(int scoreCost)
        {
            _gameScore += scoreCost;
            OnScoreChanged?.Invoke(_gameScore);

            if (_gameData != null && Progression != null)
            {
                bool leveledUp = Progression.AddExperience(_gameData.BaseExperience);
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

        // Траты очков на апгрейды
        public void SpendScore(int amount)
        {
            _gameScore = Math.Max(0, _gameScore - amount);
            OnScoreChanged?.Invoke(_gameScore);
        }

        public void CompleteMatch()
        {
            GlobalGameScore += _gameScore;
        }
    }
}
