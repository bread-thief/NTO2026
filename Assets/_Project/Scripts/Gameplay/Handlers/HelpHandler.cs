using _Project.Scripts.Gameplay.Controllers;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Scripts.Gameplay.Handlers
{
    public class HelpHandler : MonoBehaviour
    {
        [SerializeField] private CameraController _cameraController;
        [SerializeField] private InputHandler _inputHandler;
        [SerializeField] private GameObject[] _helpContainer;
        [SerializeField] private Sprite _defaultMouse;
        [SerializeField] private Sprite _primaryMouse;
        [SerializeField] private Sprite _secondaryMouse;
        [SerializeField] private Sprite _middleMouse;
        [SerializeField] private Image[] _primaryImages;
        [SerializeField] private Image[] _secondaryImages;
        [SerializeField] private Image[] _middleImages;

        private void OnEnable()
        {
            _inputHandler.OnPrimaryPressed += OnPrimary;
            _inputHandler.OnPrimaryReleased += OnPrimaryRelease;
            _inputHandler.OnSecondaryPressed += OnSecondary;
            _inputHandler.OnSecondaryReleased += OnSecondaryRelease;
            _inputHandler.OnMiddlePressed += OnMiddle;
            _inputHandler.OnMiddleReleased += OnMiddleRelease;
            _cameraController.OnCameraChanged += OnChanged;
        }

        private void OnDisable()
        {
            _inputHandler.OnPrimaryPressed -= OnPrimary;
            _inputHandler.OnPrimaryReleased -= OnPrimaryRelease;
            _inputHandler.OnSecondaryPressed -= OnSecondary;
            _inputHandler.OnSecondaryReleased -= OnSecondaryRelease;
            _inputHandler.OnMiddlePressed -= OnMiddle;
            _inputHandler.OnMiddleReleased -= OnMiddleRelease;
            _cameraController.OnCameraChanged -= OnChanged;
        }

        private void Start()
        {
            SetImagesSprite(_primaryImages, _primaryMouse);
            SetImagesSprite(_secondaryImages, _secondaryMouse);
            SetImagesSprite(_middleImages, _middleMouse);
            OnChanged(0);
        }

        private void OnPrimary(Vector2 vector)
        {
            SetImagesSprite(_primaryImages, _defaultMouse);
        }

        private void OnPrimaryRelease(Vector2 vector)
        {
            SetImagesSprite(_primaryImages, _primaryMouse);
        }

        private void OnSecondary(Vector2 vector)
        {
            SetImagesSprite(_secondaryImages, _defaultMouse);
        }

        private void OnSecondaryRelease(Vector2 vector)
        {
            SetImagesSprite(_secondaryImages, _secondaryMouse);
        }

        private void OnMiddle(Vector2 vector)
        {
            SetImagesSprite(_middleImages, _defaultMouse);
        }

        private void OnMiddleRelease(Vector2 vector)
        {
            SetImagesSprite(_middleImages, _middleMouse);
        }

        private void SetImagesSprite(Image[] images, Sprite sprite)
        {
            foreach (Image image in images)
            {
                if (image != null)
                {
                    image.sprite = sprite;
                }
            }
        }

        private void OnChanged(int index)
        {
            for (int i = 0; i < _helpContainer.Length; i++)
            {
                if (_helpContainer[i] != null)
                {
                    _helpContainer[i].SetActive(i == index);
                }
            }
        }
    }
}
