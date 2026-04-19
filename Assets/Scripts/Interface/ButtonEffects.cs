using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace OmniumLessons
{
    public class ButtonEffects : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [Header("Glow / Highlight")]
        [SerializeField] private Color normalColor = new Color(1f, 0.85f, 0.2f, 1f);
        [SerializeField] private Color hoverColor = new Color(1f, 0.95f, 0.5f, 1f);
        [SerializeField] private float colorSpeed = 8f;

        [Header("Press Scale")]
        [SerializeField] private float pressedScale = 0.93f;
        [SerializeField] private float scaleSpeed = 12f;

        [Header("Glow Image (опционально)")]
        [SerializeField] private Image glowImage;
        [SerializeField] private float glowMaxAlpha = 0.55f;
        [SerializeField] private float glowSpeed = 6f;

        private Image _buttonImage;
        private RectTransform _rt;
        private Vector3 _baseScale;
        private Vector3 _targetScale;
        private Color _targetColor;
        private float _targetGlowAlpha;

        private void Awake()
        {
            _buttonImage = GetComponent<Image>();
            _rt = GetComponent<RectTransform>();
            _baseScale = _rt.localScale;
            ResetState();
        }

        private void OnEnable()
        {
            ResetState();

            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(null);
        }

        private void ResetState()
        {
            _targetColor = normalColor;
            _targetGlowAlpha = 0f;

            Vector3 bs = (_baseScale != Vector3.zero) ? _baseScale : Vector3.one;
            _targetScale = bs;

            if (_buttonImage != null)
                _buttonImage.color = normalColor;

            if (glowImage != null)
            {
                Color c = glowImage.color;
                c.a = 0f;
                glowImage.color = c;
            }

            if (_rt != null)
                _rt.localScale = bs;
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;

            _rt.localScale = Vector3.Lerp(_rt.localScale, _targetScale, dt * scaleSpeed);

            if (_buttonImage != null)
                _buttonImage.color = Color.Lerp(_buttonImage.color, _targetColor, dt * colorSpeed);

            if (glowImage != null)
            {
                Color c = glowImage.color;
                c.a = Mathf.Lerp(c.a, _targetGlowAlpha, dt * glowSpeed);
                glowImage.color = c;
            }
        }

        public void OnPointerEnter(PointerEventData _)
        {
            _targetColor = hoverColor;
            _targetGlowAlpha = glowMaxAlpha;
            _targetScale = _baseScale;
        }

        public void OnPointerExit(PointerEventData _)
        {
            _targetColor = normalColor;
            _targetGlowAlpha = 0f;
            _targetScale = _baseScale;
        }

        public void OnPointerDown(PointerEventData _)
        {
            _targetScale = _baseScale * pressedScale;
        }

        public void OnPointerUp(PointerEventData _)
        {
            _targetScale = _baseScale;

            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(null);
        }
    }
}