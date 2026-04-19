using UnityEngine;
using TMPro;

namespace OmniumLessons
{
    // Добавь на объект с названием игры (NameText)
    // Создаёт эффект пульсирующего свечения и лёгкого покачивания
    public class TitleAnimation : MonoBehaviour
    {
        [Header("Glow Pulse")]
        [SerializeField] private Color colorA = new Color(1f, 0.85f, 0.25f, 1f);   // тёплое золото
        [SerializeField] private Color colorB = new Color(1f, 0.60f, 0.10f, 1f);   // янтарь
        [SerializeField] private float pulseSpeed = 1.2f;

        [Header("Float / Bob")]
        [SerializeField] private float floatAmplitude = 4f;   // пикселей
        [SerializeField] private float floatSpeed     = 0.8f;

        [Header("Scale Breathe")]
        [SerializeField] private float scaleMin  = 0.98f;
        [SerializeField] private float scaleMax  = 1.02f;
        [SerializeField] private float scaleSpeed = 0.6f;

        private TextMeshProUGUI _tmp;
        private RectTransform   _rt;
        private Vector2         _startPos;

        private void Awake()
        {
            _tmp      = GetComponent<TextMeshProUGUI>();
            _rt       = GetComponent<RectTransform>();
            _startPos = _rt.anchoredPosition;
        }

        private void Update()
        {
            float t = Time.time;

            // ── пульс цвета ───────────────────────────────────────────
            if (_tmp != null)
            {
                float pulse = (Mathf.Sin(t * pulseSpeed * Mathf.PI * 2f) + 1f) * 0.5f;
                _tmp.color  = Color.Lerp(colorA, colorB, pulse);
            }

            // ── плавающее движение (bob) ──────────────────────────────
            float offsetY = Mathf.Sin(t * floatSpeed * Mathf.PI * 2f) * floatAmplitude;
            _rt.anchoredPosition = new Vector2(_startPos.x, _startPos.y + offsetY);

            // ── дыхание масштаба ──────────────────────────────────────
            float s = Mathf.Lerp(scaleMin, scaleMax,
                       (Mathf.Sin(t * scaleSpeed * Mathf.PI * 2f) + 1f) * 0.5f);
            _rt.localScale = new Vector3(s, s, 1f);
        }
    }
}
