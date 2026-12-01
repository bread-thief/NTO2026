using System.Collections.Generic;
using _Project.Scripts.Gameplay.Handlers;
using DG.Tweening;
using UnityEngine;

namespace _Project.Scripts.Gameplay.Controllers
{
    public class MapMarkerMaker : MonoBehaviour
    {
        private const string PIN_TAG = "Pin";

        [SerializeField] private InputHandler _inputHandler;
        [SerializeField] private Camera _mainCamera;
        [SerializeField] private GameObject _pinPrefab;
        [SerializeField] private Vector3 _spawnOffset = new Vector3(0, 0.5f, 0);
        [SerializeField] private float _minPinDistance = 0.5f;
        [SerializeField] private LayerMask _mapLayer;
        [SerializeField] private Color[] _stickerColors;
        [SerializeField] private float _pinInsertDistance = 0.5f;
        [SerializeField] private float _insertDuration = 0.16f;
        [SerializeField] private float _maxTiltAngle = 8f;
        [SerializeField] private Vector3 _impactPunchStrength = new Vector3(-0.2f, 0.15f, 0.15f);
        [SerializeField] private float _punchDuration = 0.2f;
        [SerializeField] private float _pullOutDistance = 0.4f;
        [SerializeField] private float _removeDuration = 0.18f;

        private readonly List<Color> _availableColors = new List<Color>();
        private readonly Dictionary<GameObject, Color> _usedColors = new Dictionary<GameObject, Color>();
        private readonly Dictionary<GameObject, Vector3> _pinBasePositions = new Dictionary<GameObject, Vector3>();
        private bool _canSpawnPin = true;

        public int MaxPinCount => _stickerColors != null ? _stickerColors.Length : 0;
        public int CurrentPinCount => _usedColors.Count;
        public bool HasFreeColor => _availableColors.Count > 0;

        public event System.Action<Color> OnPinRemoved;

        public void SetCanSpawnPin(bool value)
        {
            _canSpawnPin = value;
        }

        private void Awake()
        {
            if (_inputHandler == null)
            {
                _inputHandler = FindAnyObjectByType<InputHandler>();
            }

            if (_mainCamera == null)
            {
                _mainCamera = Camera.main;
            }

            BuildAvailableColors();
        }

        private void OnEnable()
        {
            if (_inputHandler == null)
            {
                return;
            }

            _inputHandler.OnSecondaryPressed += HandleMapClick;
        }

        private void OnDisable()
        {
            if (_inputHandler == null)
            {
                return;
            }

            _inputHandler.OnSecondaryPressed -= HandleMapClick;
        }

        private void BuildAvailableColors()
        {
            _availableColors.Clear();

            if (_stickerColors == null || _stickerColors.Length == 0)
            {
                return;
            }

            _availableColors.AddRange(_stickerColors);
        }

        public bool CanSpawnPinAt(Vector3 worldPosition)
        {
            float minDistanceSqr = _minPinDistance * _minPinDistance;

            foreach (var kvp in _pinBasePositions)
            {
                if (kvp.Key == null)
                {
                    continue;
                }

                if ((kvp.Value - worldPosition).sqrMagnitude <= minDistanceSqr)
                {
                    return false;
                }
            }

            return true;
        }

        public bool IsPinObject(Transform target)
        {
            return FindPinRoot(target) != null;
        }

        public Color TakeColor()
        {
            if (_availableColors.Count == 0)
            {
                return Color.white;
            }

            int randomIndex = Random.Range(0, _availableColors.Count);
            Color chosenColor = _availableColors[randomIndex];
            _availableColors.RemoveAt(randomIndex);

            return chosenColor;
        }

        public void ReturnColor(Color color)
        {
            if (_stickerColors == null)
            {
                return;
            }

            for (int index = 0; index < _stickerColors.Length; index++)
            {
                if (Approximately(_stickerColors[index], color) && !_availableColors.Contains(color))
                {
                    _availableColors.Add(color);
                    return;
                }
            }
        }

        public GameObject SpawnPin(Vector3 worldPosition, Color pinColor)
        {
            if (_pinPrefab == null)
            {
                return null;
            }

            if (!CanSpawnPinAt(worldPosition))
            {
                return null;
            }

            Vector3 finalPosition = worldPosition + _spawnOffset;

            Quaternion randomTilt = Quaternion.Euler(
                Random.Range(0f, 360f),
                Random.Range(-_maxTiltAngle, _maxTiltAngle),
                Random.Range(-_maxTiltAngle, _maxTiltAngle)
            );
            Quaternion finalRotation = _pinPrefab.transform.rotation * randomTilt;

            Vector3 startPosition = finalPosition + (finalRotation * Vector3.right) * _pinInsertDistance;

            GameObject pinInstance = Instantiate(_pinPrefab, startPosition, finalRotation);
            Transform pinTransform = pinInstance.transform;

            MeshRenderer meshRenderer = pinInstance.GetComponentInChildren<MeshRenderer>();

            if (meshRenderer != null)
            {
                meshRenderer.material.color = pinColor;
            }

            _usedColors[pinInstance] = pinColor;
            _pinBasePositions[pinInstance] = worldPosition;

            DOTween.Sequence()
                .Append(pinTransform.DOMove(finalPosition, _insertDuration).SetEase(Ease.InQuad))
                .Append(pinTransform.DOPunchScale(_impactPunchStrength, _punchDuration, vibrato: 10, elasticity: 0.8f))
                .SetLink(pinInstance);

            return pinInstance;
        }

        private void HandleMapClick(Vector2 position)
        {
            if (!_canSpawnPin)
            {
                return;
            }

            if (_mainCamera == null)
            {
                return;
            }

            Ray ray = _mainCamera.ScreenPointToRay(position);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                GameObject targetPin = FindPinRoot(hit.collider.transform);

                if (targetPin != null)
                {
                    RemovePin(targetPin);
                }
            }
        }

        private GameObject FindPinRoot(Transform hitTransform)
        {
            Transform current = hitTransform;

            while (current != null)
            {
                if (_usedColors.ContainsKey(current.gameObject) || current.CompareTag(PIN_TAG))
                {
                    return current.gameObject;
                }

                current = current.parent;
            }

            return null;
        }

        private void RemovePin(GameObject pinObject)
        {
            if (pinObject == null)
            {
                return;
            }

            if (_usedColors.TryGetValue(pinObject, out Color pinColor))
            {
                _usedColors.Remove(pinObject);
                _pinBasePositions.Remove(pinObject);
                ReturnColor(pinColor);
                OnPinRemoved?.Invoke(pinColor);
            }
            else
            {
                return;
            }

            Transform pinTransform = pinObject.transform;
            pinTransform.DOKill();

            Vector3 pullTarget = pinTransform.position + (pinTransform.rotation * Vector3.right) * _pullOutDistance;

            DOTween.Sequence()
                .Append(pinTransform.DOMove(pullTarget, _removeDuration).SetEase(Ease.OutQuad))
                .Join(pinTransform.DOScale(Vector3.zero, _removeDuration).SetEase(Ease.InBack))
                .SetLink(pinObject)
                .OnComplete(() => Destroy(pinObject));
        }

        private bool Approximately(Color first, Color second)
        {
            return Mathf.Approximately(first.r, second.r)
                && Mathf.Approximately(first.g, second.g)
                && Mathf.Approximately(first.b, second.b)
                && Mathf.Approximately(first.a, second.a);
        }
    }
}
