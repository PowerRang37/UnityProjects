using UnityEngine;

namespace OmniumLessons
{
    // Подписывается на OnHealthChanged — обновляет HP бар реактивно, без опроса в Update каждый кадр
    public class PlayerHealthBarBinder : MonoBehaviour
    {
        [Header("Links")]
        [SerializeField] private HealthBarUI healthBarUI;

        [Header("Behavior")]
        [SerializeField] private bool showEmptyWhenNoPlayer = true;

        private ILiveComponent _trackedLive;

        private void Awake()
        {
            if (healthBarUI == null)
                healthBarUI = GetComponent<HealthBarUI>();
        }

        private void Update()
        {
            // Ждём появления игрока, затем подписываемся и отключаем Update
            if (GameManager.Instance == null) return;
            var player = GameManager.Instance.CharacterFactory?.Player;
            if (player?.LiveComponent == null) return;

            Bind(player.LiveComponent);
        }

        private void Bind(ILiveComponent live)
        {
            if (_trackedLive == live) return; // уже подписаны на этого игрока

            // Отписываемся от старого (например после рестарта игрок создаётся заново)
            if (_trackedLive != null)
                _trackedLive.OnHealthChanged -= OnHealthChanged;

            _trackedLive = live;
            _trackedLive.OnHealthChanged += OnHealthChanged;

            // Сразу показываем актуальные данные
            healthBarUI?.SetHealth(live.Health, live.MaxHealth);

            // Игрок найден — Update больше не нужен
            enabled = false;
        }

        private void OnHealthChanged(float current, int max)
        {
            healthBarUI?.SetHealth(current, max);
        }

        private void OnDestroy()
        {
            if (_trackedLive != null)
                _trackedLive.OnHealthChanged -= OnHealthChanged;
        }

        // При повторном включении объекта (рестарт) — снова ищем игрока
        private void OnEnable()
        {
            _trackedLive = null;
        }
    }
}
