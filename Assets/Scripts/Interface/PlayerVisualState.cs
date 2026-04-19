using System;
using System.Collections.Generic;
using UnityEngine;

namespace OmniumLessons
{
    // ── Перечисление всех возможных травм / состояний героя ──────────
    // Добавляй сюда новые по мере разработки
    public enum HeroTrauma
    {
        None            = 0,
        FaceScar        = 1,    // шрам на лице
        BurnedArm       = 2,    // обожжённая рука
        MissingEye      = 3,    // потерянный глаз
        LimpingLeg      = 4,    // хромота (влияет на анимацию)
        HeavyWounds     = 5,    // множественные раны
        BrokenNose      = 6,
        // ... добавляй дальше
    }

    // ── ScriptableObject — хранит текущее состояние героя ────────────
    // Создаётся один раз: Assets → Create → ZombieIO → PlayerVisualState
    // Живёт между сценами, сохраняется через PlayerPrefs
    [CreateAssetMenu(fileName = "PlayerVisualState", menuName = "ZombieIO/PlayerVisualState")]
    public class PlayerVisualState : ScriptableObject
    {
        // ── Singleton доступ ──────────────────────────────────────────
        private static PlayerVisualState _instance;
        public  static PlayerVisualState Instance
        {
            get
            {
                if (_instance == null)
                    _instance = Resources.Load<PlayerVisualState>("PlayerVisualState");
                return _instance;
            }
        }

        // ── Данные ────────────────────────────────────────────────────

        [Header("Модель героя")]
        [Tooltip("Индекс текущей модели (0 = базовая, 1 = первые шрамы, 2 = тяжёлые травмы...)")]
        [SerializeField] private int _modelVariantIndex = 0;

        [Tooltip("Список префабов моделей по порядку тяжести травм")]
        [SerializeField] private List<GameObject> _modelVariants = new List<GameObject>();

        [Header("Активные травмы")]
        [SerializeField] private List<HeroTrauma> _activeTraumas = new List<HeroTrauma>();

        [Header("Имена объектов для включения/выключения на модели")]
        [Tooltip("Название дочернего объекта на модели → какая травма его включает")]
        [SerializeField] private List<TraumaObjectBinding> _traumaBindings = new List<TraumaObjectBinding>();

        // ── События ───────────────────────────────────────────────────
        public event Action OnVisualStateChanged;

        // ── Свойства ──────────────────────────────────────────────────
        public int           ModelVariantIndex  => _modelVariantIndex;
        public List<HeroTrauma> ActiveTraumas   => _activeTraumas;

        public GameObject CurrentModelPrefab
        {
            get
            {
                if (_modelVariants == null || _modelVariants.Count == 0) return null;
                int idx = Mathf.Clamp(_modelVariantIndex, 0, _modelVariants.Count - 1);
                return _modelVariants[idx];
            }
        }

        // ── API для игровых систем ────────────────────────────────────

        // Добавить травму (например когда игрок получает критический урон)
        public void AddTrauma(HeroTrauma trauma)
        {
            if (_activeTraumas.Contains(trauma)) return;
            _activeTraumas.Add(trauma);
            RecalculateModelVariant();
            Save();
            OnVisualStateChanged?.Invoke();
        }

        // Сбросить всё (новая игра)
        public void ResetAll()
        {
            _activeTraumas.Clear();
            _modelVariantIndex = 0;
            Save();
            OnVisualStateChanged?.Invoke();
        }

        // Применить визуальное состояние к экземпляру модели в сцене
        // Включает/выключает дочерние объекты (шрамы, повязки, протезы и т.д.)
        public void ApplyToModel(GameObject modelInstance)
        {
            if (modelInstance == null) return;

            foreach (var binding in _traumaBindings)
            {
                if (string.IsNullOrEmpty(binding.objectName)) continue;

                // Ищем объект по имени среди всех дочерних
                var child = FindDeepChild(modelInstance.transform, binding.objectName);
                if (child == null) continue;

                bool shouldBeActive = _activeTraumas.Contains(binding.trauma);
                child.gameObject.SetActive(shouldBeActive);
            }
        }

        // ── Приватные ─────────────────────────────────────────────────

        // Пересчитываем вариант модели по количеству/типу травм
        private void RecalculateModelVariant()
        {
            if (_modelVariants == null || _modelVariants.Count == 0) return;

            // Простая логика: больше травм → тяжелее модель
            // Можешь заменить на свою логику
            int traumaCount = _activeTraumas.Count;
            if      (traumaCount == 0) _modelVariantIndex = 0;
            else if (traumaCount <= 2) _modelVariantIndex = 1;
            else if (traumaCount <= 4) _modelVariantIndex = 2;
            else                       _modelVariantIndex = _modelVariants.Count - 1;

            _modelVariantIndex = Mathf.Clamp(_modelVariantIndex, 0, _modelVariants.Count - 1);
        }

        private void Save()
        {
            PlayerPrefs.SetInt("hero_model_variant", _modelVariantIndex);
            // Сохраняем травмы как строку
            var traumaStr = string.Join(",", _activeTraumas.ConvertAll(t => (int)t));
            PlayerPrefs.SetString("hero_traumas", traumaStr);
            PlayerPrefs.Save();
        }

        public void Load()
        {
            _modelVariantIndex = PlayerPrefs.GetInt("hero_model_variant", 0);
            _activeTraumas.Clear();

            string saved = PlayerPrefs.GetString("hero_traumas", "");
            if (!string.IsNullOrEmpty(saved))
            {
                foreach (var part in saved.Split(','))
                {
                    if (int.TryParse(part, out int val))
                        _activeTraumas.Add((HeroTrauma)val);
                }
            }
        }

        private Transform FindDeepChild(Transform parent, string name)
        {
            foreach (Transform child in parent)
            {
                if (child.name == name) return child;
                var found = FindDeepChild(child, name);
                if (found != null) return found;
            }
            return null;
        }
    }

    // ── Связка: название объекта на модели → травма которая его активирует
    [Serializable]
    public class TraumaObjectBinding
    {
        [Tooltip("Имя дочернего объекта на 3D модели (например 'Scar_Face_01')")]
        public string     objectName;
        [Tooltip("Какая травма включает этот объект")]
        public HeroTrauma trauma;
    }
}
