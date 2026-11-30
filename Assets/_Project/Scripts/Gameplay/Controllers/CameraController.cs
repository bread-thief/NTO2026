using System;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Scripts.Gameplay.Controllers
{
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private RoutePlannerController _routePlannerController;
        [SerializeField] private DeliveryShiftController _deliveryShiftController;
        [SerializeField] private FadeController _fadeController;
        [SerializeField] private CinemachineBrain _cinemachineBrain;
        [SerializeField] private Changes[] _changes;
        [SerializeField] private GameObject _zonesPanel;
        [SerializeField] private int _cameraIDAfterReset;
        public bool CanMove { get; private set; } = true;

        public event Action<int> OnCameraChanged;

        private void OnEnable()
        {
            _deliveryShiftController.OnDeliveryCompleted += ResetCameraWithAnimation;
        }

        private void OnDisable()
        {
            _deliveryShiftController.OnDeliveryCompleted -= ResetCameraWithAnimation;
        }

        private void Update()
        {
            bool isBusy = _routePlannerController != null
                && (_routePlannerController.IsDragging || _routePlannerController.IsVehicleDriving);

            CanMove = !isBusy;

            if (_zonesPanel != null)
            {
                _zonesPanel.SetActive(!isBusy);
            }
        }

        public void ChangeCamera(int id)
        {
            if (!CanMove)
            {
                return;
            }

            if (id < 0 || id >= _changes.Length)
            {
                return;
            }

            for (int index = 0; index < _changes.Length; index++)
            {
                _changes[index].Camera.Priority = index == id ? 1 : 0;

                if (_changes[index].CameraButton != null)
                {
                    _changes[index].CameraButton.interactable = index != id;
                }
            }

            OnCameraChanged?.Invoke(id);
        }

        public void ResetCamera() => ChangeCamera(_cameraIDAfterReset);

        public void ResetCameraWithAnimation(int i = 0)
        {
            StartCoroutine(ResetCameraWithAnimationRoutine());
        }

        public IEnumerator ResetCameraWithAnimationRoutine()
        {
            yield return _fadeController.FadeRoutine(1f, 1f);
            ResetCamera();
            yield return new WaitForSecondsRealtime(1.5f);
            yield return _fadeController.FadeRoutine(0f, 1f);
        }

        public void SetCanMove(bool value)
        {
            CanMove = value;
        }

        public void SetAllButtonsInteractable(bool value)
        {
            for (int index = 0; index < _changes.Length; index++)
            {
                if (_changes[index].CameraButton != null)
                {
                    _changes[index].CameraButton.interactable = value;
                }
            }
        }

        public void SetOnlyButtonInteractable(int id)
        {
            for (int index = 0; index < _changes.Length; index++)
            {
                if (_changes[index].CameraButton != null)
                {
                    _changes[index].CameraButton.interactable = index == id;
                }
            }
        }
    }

    [Serializable]
    public class Changes
    {
        [field: SerializeField] public CinemachineCamera Camera { get; private set; }
        [field: SerializeField] public Button CameraButton { get; private set; }
    }
}