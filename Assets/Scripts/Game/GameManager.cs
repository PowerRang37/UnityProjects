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

        public static GameManager Instance { get; private set; }

        public ScoreManager ScoreManager { get; private set; }
        public CharacterFactory CharacterFactory => _characterFactory;
        public GameData GameData => _gameData;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(this.gameObject);
                Initialize();

                if (uiController != null)
                    uiController.ShowMainMenu();
            }
            else
            {
                Destroy(this.gameObject);
            }
        }

        private void Initialize()
        {
            if (_gameData == null)
            {
                Debug.LogError("GameData не назначен на GameManager!");
                return;
            }

            if (_gameData.ProgressionData == null)
            {
                Debug.LogError("ProgressionData не назначен в GameData asset! Зайди в GameData и перетащи PlayerProgressionData.");
            }

            ScoreManager = new ScoreManager(_gameData.ProgressionData);

            if (_spawnController != null)
                _spawnController.Initialize(_characterFactory, _gameData, OnEnemyDeathHandler);
        }

        public void StartGame()
        {
            _currentLevel = 1;
            if (_isGameActive) return;

            var player = CharacterFactory.CreateCharacter(CharacterType.DefaultPlayer);
            player.transform.position = Vector3.zero;
            player.gameObject.SetActive(true);

            player.LiveComponent.OnCharacterDeath += OnPlayerDeathHandler;

            _gameTimeSec = 0f;
            ScoreManager.StartGame();
            _isGameActive = true;

            if (_spawnController != null)
                _spawnController.StartSpawning();
        }

        private void Update()
        {
            if (_isGameActive && Input.GetKeyDown(KeyCode.Escape))
            {
                if (uiController != null) uiController.Pause();
            }

            if (!_isGameActive) return;

            _gameTimeSec += Time.deltaTime;

            if (_gameTimeSec >= _gameData.GameTimeSecondsMax)
                GameVictory();
        }

        private void OnPlayerDeathHandler(Character deathCharacter)
        {
            Debug.Log("=== PLAYER DIED ===");
            GameOver();
        }

        private void OnEnemyDeathHandler(Character deathCharacter)
        {
            Debug.Log("Enemy died: " + deathCharacter.gameObject.name);

            ScoreManager.AddScore(deathCharacter.CharacterData.ScoreCost);

            CharacterFactory.ReturnCharacterToPool(deathCharacter);
            deathCharacter.gameObject.SetActive(false);

            deathCharacter.LiveComponent.OnCharacterDeath -= OnEnemyDeathHandler;
        }

        private void GameOver()
        {
            Debug.Log("GameOver! Score = " + ScoreManager.GameScore);
            _isGameActive = false;
            if (_spawnController != null)
                _spawnController.StopSpawning();

            if (uiController != null)
                uiController.ShowDeathMenu(ScoreManager.GameScore);
        }

        private void GameVictory()
        {
            Debug.Log($"Level {_currentLevel} complete!");
            ScoreManager.CompleteMatch();

            _isGameActive = false;
            if (_spawnController != null)
                _spawnController.StopSpawning();

            if (_currentLevel < MaxLevels)
            {
                _currentLevel++;
                StartNextLevel();
            }
            else
            {
                Debug.Log("=== ВСЕ УРОВНИ ПРОЙДЕНЫ! ===");
                if (uiController != null) uiController.ShowMainMenu();
            }
        }

        private void StartNextLevel()
        {
            _gameTimeSec = 0f;
            _isGameActive = true;
            if (_spawnController != null)
                _spawnController.StartSpawning();

            Debug.Log($"Запуск уровня {_currentLevel}");
            if (uiController != null)
                uiController.OpenUpgrades();
        }

        public void RestartLevel()
        {
            _isGameActive = false;
            if (_spawnController != null) _spawnController.StopSpawning();

            var activeList = _characterFactory.ActiveCharacters.ToArray();
            foreach (var ch in activeList)
            {
                _characterFactory.ReturnCharacterToPool(ch);
                ch.gameObject.SetActive(false);
            }

            ScoreManager.StartGame();
            StartGame();
        }

        public void ReturnToMainMenu()
        {
            _isGameActive = false;
            if (_spawnController != null) _spawnController.StopSpawning();

            var activeList = _characterFactory.ActiveCharacters.ToArray();
            foreach (var ch in activeList)
            {
                _characterFactory.ReturnCharacterToPool(ch);
                ch.gameObject.SetActive(false);
            }
        }
    }
}