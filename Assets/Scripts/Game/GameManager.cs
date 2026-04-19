using System.Collections;
using UnityEngine;

namespace OmniumLessons
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private CharacterFactory _characterFactory;
        [SerializeField] private GameData _gameData;
        [SerializeField] private CharacterSpawnController _spawnController;
        [SerializeField] private UIWindowsController uiController;

        private int _currentLevel = 1;
        private const int MaxLevels = 3;

        private bool _isGameActive = false;
        private float _gameTimeSec = 0f;
        private int _killCount = 0;

        public static GameManager Instance { get; private set; }

        public ScoreManager   ScoreManager   { get; private set; }
        public UpgradeService UpgradeService { get; private set; }
        public CharacterFactory CharacterFactory => _characterFactory;
        public GameData GameData => _gameData;
        public int KillCount => _killCount;

        // Сколько секунд осталось до конца уровня — читается GameTimerUI
        public float RemainingTime => Mathf.Max(0f, _gameData.GameTimeSecondsMax - _gameTimeSec);

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(this.gameObject);
                Initialize();
                uiController?.ShowMainMenu();
            }
            else
            {
                Destroy(this.gameObject);
            }
        }

        private void Initialize()
        {
            if (_gameData == null) { Debug.LogError("GameData не назначен!"); return; }
            if (_gameData.ProgressionData == null) Debug.LogError("ProgressionData не назначен!");

            ScoreManager   = new ScoreManager(_gameData);
            UpgradeService = new UpgradeService(ScoreManager);

            if (_spawnController != null)
                _spawnController.Initialize(_characterFactory, _gameData, OnEnemyDeathHandler);
        }

        public void StartGame()
        {
            _currentLevel = 1;
            _killCount = 0;
            if (_isGameActive) return;

            var player = CharacterFactory.CreateCharacter(CharacterType.DefaultPlayer);
            player.transform.position = Vector3.zero;
            player.gameObject.SetActive(true);
            player.LiveComponent.OnCharacterDeath += OnPlayerDeathHandler;

            _gameTimeSec = 0f;
            ScoreManager.StartGame();
            UpgradeService.Reset();
            _isGameActive = true;

            _spawnController?.StartSpawning();
        }

        private void Update()
        {
            if (_isGameActive && Input.GetKeyDown(KeyCode.Escape))
                uiController?.Pause();

            if (!_isGameActive) return;

            _gameTimeSec += Time.deltaTime;

            if (_gameTimeSec >= _gameData.GameTimeSecondsMax)
                GameVictory();
        }

        private void OnPlayerDeathHandler(Character deathCharacter)
        {
            Debug.Log("=== PLAYER DIED ===");
            _isGameActive = false;
            _spawnController?.StopSpawning();
            StartCoroutine(GameOverDelayed(3.5f));
        }

        private IEnumerator GameOverDelayed(float delay)
        {
            yield return new WaitForSecondsRealtime(delay);
            uiController?.ShowDeathMenu(ScoreManager.GameScore, _killCount, ScoreManager.Progression.CurrentLevel);
        }

        private void OnEnemyDeathHandler(Character deathCharacter)
        {
            _killCount++;
            ScoreManager.AddScore(deathCharacter.CharacterData.ScoreCost);
            deathCharacter.LiveComponent.OnCharacterDeath -= OnEnemyDeathHandler;
        }

        private void GameVictory()
        {
            _isGameActive = false;
            _spawnController?.StopSpawning();
            ScoreManager.CompleteMatch();

            Debug.Log($"Level {_currentLevel} complete!");

            if (_currentLevel < MaxLevels)
            {
                // Показываем экран "Уровень пройден"
                uiController?.ShowLevelCompleteMenu(_currentLevel, ScoreManager.GameScore, _killCount);
            }
            else
            {
                Debug.Log("=== ВСЕ УРОВНИ ПРОЙДЕНЫ! ===");
                uiController?.ShowMainMenu();
            }
        }

        // Вызывается кнопкой "Следующий уровень" на экране победы
        public void GoToNextLevel()
        {
            _currentLevel++;
            _gameTimeSec = 0f;
            _isGameActive = true;
            _spawnController?.StartSpawning();
        }

        // Вызывается кнопкой "Продолжить" после выбора апгрейдов
        public void ResumeAfterUpgrades()
        {
            _isGameActive = true;
            _spawnController?.StartSpawning();
        }

        public void RestartLevel()
        {
            _isGameActive = false;
            _killCount = 0;
            StopAllCoroutines();
            _spawnController?.StopSpawning();

            var activeList = _characterFactory.ActiveCharacters.ToArray();
            foreach (var ch in activeList)
            {
                _characterFactory.ReturnCharacterToPool(ch);
                ch.gameObject.SetActive(false);
            }

            ScoreManager.StartGame();
            UpgradeService.Reset();
            StartGame();
        }

        public void ReturnToMainMenu()
        {
            _isGameActive = false;
            _killCount = 0;
            StopAllCoroutines();
            _spawnController?.StopSpawning();

            var activeList = _characterFactory.ActiveCharacters.ToArray();
            foreach (var ch in activeList)
            {
                _characterFactory.ReturnCharacterToPool(ch);
                ch.gameObject.SetActive(false);
            }
        }
    }
}
