using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace OmniumLessons
{
    public class MenuHeroDisplay : MonoBehaviour,
        IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        [Header("Ссылки")]
        [SerializeField] private GameObject playerPrefab;
        [SerializeField] private RawImage heroRawImage;

        [Header("Камера")]
        [SerializeField] private Vector3 cameraOffset = new Vector3(0f, 2.7f, -9f);
        [SerializeField] private Vector3 cameraLookAt = new Vector3(0f, 2.7f, 0f);
        [SerializeField] private int renderWidth = 500;
        [SerializeField] private int renderHeight = 1000;
        [SerializeField] private Color bgColor = new Color(0f, 0f, 0f, 0f);

        [Header("Авто-вращение")]
        [SerializeField] private bool autoRotate = true;
        [SerializeField] private float autoRotateSpeed = 15f;

        [Header("Вращение мышкой / пальцем")]
        [SerializeField] private float dragRotateSpeed = 0.4f;
        [SerializeField] private float rotateDamping = 10f;

        private Camera _heroCamera;
        private RenderTexture _rt;
        private GameObject _heroInstance;
        private float _targetYaw;
        private float _currentYaw;
        private bool _isDragging;

        private void Start()
        {
            SpawnHero();
            SetupCamera();
        }

        private void SpawnHero()
        {
            if (playerPrefab == null)
            {
                Debug.LogWarning("MenuHeroDisplay: playerPrefab не назначен!");
                return;
            }

            _heroInstance = Instantiate(playerPrefab, transform.position, Quaternion.identity);
            _heroInstance.transform.SetParent(transform);

            foreach (var script in _heroInstance.GetComponentsInChildren<MonoBehaviour>())
            {
                // фикс варнинга: Animator не является MonoBehaviour напрямую
                if (script.GetType() == typeof(UnityEngine.Animator)) continue;
                if (script.GetType().IsSubclassOf(typeof(UnityEngine.Animator))) continue;
                script.enabled = false;
            }

            var cc = _heroInstance.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            var rb = _heroInstance.GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = true;

            var animator = _heroInstance.GetComponentInChildren<Animator>();
            if (animator != null)
            {
                animator.enabled = true;
                animator.applyRootMotion = false;
                animator.SetFloat("Speed", 0f);
                animator.SetBool("IsDead", false);
            }
        }

        private void SetupCamera()
        {
            _rt = new RenderTexture(renderWidth, renderHeight, 24, RenderTextureFormat.ARGB32);
            _rt.antiAliasing = 2;
            _rt.Create();

            var camObj = new GameObject("MenuHeroCamera");
            camObj.transform.SetParent(transform);
            camObj.transform.position = transform.position + cameraOffset;
            camObj.transform.LookAt(transform.position + cameraLookAt);

            _heroCamera = camObj.AddComponent<Camera>();
            _heroCamera.targetTexture = _rt;
            _heroCamera.clearFlags = CameraClearFlags.SolidColor;
            _heroCamera.backgroundColor = bgColor;
            _heroCamera.fieldOfView = 35f;
            _heroCamera.nearClipPlane = 0.1f;
            _heroCamera.farClipPlane = 50f;
            _heroCamera.depth = -2;
            _heroCamera.cullingMask = ~0;

            if (heroRawImage != null)
            {
                heroRawImage.texture = _rt;
                heroRawImage.raycastTarget = true;
            }
        }

        private void Update()
        {
            if (_heroInstance == null) return;

            if (autoRotate && !_isDragging)
                _targetYaw -= autoRotateSpeed * Time.deltaTime;

            _currentYaw = Mathf.LerpAngle(_currentYaw, _targetYaw, Time.deltaTime * rotateDamping);
            _heroInstance.transform.rotation = Quaternion.Euler(0f, _currentYaw, 0f);
        }

        public void SetVisible(bool visible)
        {
            if (heroRawImage != null)
                heroRawImage.gameObject.SetActive(visible);

            if (_heroCamera != null)
                _heroCamera.enabled = visible;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _isDragging = true;
            autoRotate = false;
        }

        public void OnDrag(PointerEventData eventData)
        {
            _targetYaw += eventData.delta.x * dragRotateSpeed;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _isDragging = false;
        }

        public void RefreshHeroModel(GameObject newPrefab)
        {
            if (_heroInstance != null) Destroy(_heroInstance);
            playerPrefab = newPrefab;
            SpawnHero();
        }

        private void OnDestroy()
        {
            if (_rt != null) { _rt.Release(); Destroy(_rt); }
        }
    }
}