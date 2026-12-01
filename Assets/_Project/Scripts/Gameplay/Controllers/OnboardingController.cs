using System;
using System.Collections;
using _Project.Scripts.Gameplay.Configs;
using _Project.Scripts.Gameplay.Controllers;
using _Project.Scripts.Gameplay.Makers;
using _Project.Scripts.Gameplay.Radio;
using UnityEngine;

namespace _Project.Scripts.Gameplay.Onboarding
{
	public enum OnboardingAction
	{
		None,
		Camera
	}

	[Serializable]
	public class OnboardingStep
	{
		[SerializeField, TextArea] private string _text;
		[SerializeField] private OnboardingAction _action;
		[SerializeField, Min(0)] private int _argument;

		public string Text => _text;
		public OnboardingAction Action => _action;
		public int Argument => _argument;
	}

	public class OnboardingController : MonoBehaviour
	{
		[SerializeField] private ShiftConfig _shiftConfig;
		[SerializeField] private TimeController _timeController;
		[SerializeField] private CameraController _cameraController;
		[SerializeField] private RoutePlannerController _routePlannerController;
		[SerializeField] private MapMarkerMaker _mapMarkerMaker;
		[SerializeField] private MapNoteMaker _mapNoteMaker;
		[SerializeField] private Radio.Radio _radio;
		[SerializeField] private OnboardingStep[] _steps;
		[SerializeField, Min(0)] private int _onboardingMinutes = 15;
		[SerializeField, Min(0f)] private float _cameraResetDelay = 1f;

		public event Action OnCompleted;

		private Coroutine _routine;
		private bool _isCompleted;

		private Action _activeTypingHandler;
		private Action _activeMessageHandler;
		private Action<int> _activeCameraHandler;

		private void Awake()
		{
			if (_timeController == null) _timeController = FindAnyObjectByType<TimeController>();
			if (_cameraController == null) _cameraController = FindAnyObjectByType<CameraController>();
			if (_routePlannerController == null) _routePlannerController = FindAnyObjectByType<RoutePlannerController>();
			if (_mapMarkerMaker == null) _mapMarkerMaker = FindAnyObjectByType<MapMarkerMaker>();
			if (_mapNoteMaker == null) _mapNoteMaker = FindAnyObjectByType<MapNoteMaker>();
			if (_radio == null) _radio = FindAnyObjectByType<Radio.Radio>();
		}

		private void Start()
		{
			if (_shiftConfig == null || !_shiftConfig.OnboardingEnabled)
			{
				return;
			}

			if (_timeController != null)
			{
				_timeController.ApplyOnboardingPenalty(_onboardingMinutes);
			}

			SetWorldInputBlocked(true);

			_routine = StartCoroutine(RunRoutine());
		}

		private void OnDestroy()
		{
			CleanupSubscriptions();

			if (_routine != null)
			{
				StopCoroutine(_routine);
			}
		}

		public void Stop()
		{
			if (_isCompleted)
			{
				return;
			}

			if (_routine != null)
			{
				StopCoroutine(_routine);
				_routine = null;
			}

			CleanupSubscriptions();

			if (_radio != null)
			{
				_radio.ClearMessages();
			}

			if (_cameraController != null)
			{
				_cameraController.SetAllButtonsInteractable(true);
				StartCoroutine(_cameraController.ResetCameraWithAnimationRoutine());
			}

			FinishOnboarding();
		}

		private void FinishOnboarding()
		{
			if (_isCompleted)
			{
				return;
			}

			_isCompleted = true;
			_routine = null;

			if (_cameraController != null)
			{
				_cameraController.SetAllButtonsInteractable(true);
			}

			SetWorldInputBlocked(false);
			OnCompleted?.Invoke();
		}

		private void CleanupSubscriptions()
		{
			if (_radio != null)
			{
				if (_activeTypingHandler != null)
				{
					_radio.OnTypingFinished -= _activeTypingHandler;
					_activeTypingHandler = null;
				}

				if (_activeMessageHandler != null)
				{
					_radio.OnMessagePrinted -= _activeMessageHandler;
					_activeMessageHandler = null;
				}
			}

			if (_cameraController != null && _activeCameraHandler != null)
			{
				_cameraController.OnCameraChanged -= _activeCameraHandler;
				_activeCameraHandler = null;
			}
		}

		private void SetWorldInputBlocked(bool value)
		{
			if (_routePlannerController != null)
			{
				_routePlannerController.SetInputBlocked(value);
			}

			if (_mapMarkerMaker != null)
			{
				_mapMarkerMaker.SetCanSpawnPin(!value);
			}

			if (_mapNoteMaker != null)
			{
				_mapNoteMaker.SetInputBlocked(value);
			}
		}

		private IEnumerator RunRoutine()
		{
			if (_steps != null)
			{
				for (int index = 0; index < _steps.Length; index++)
				{
					OnboardingStep step = _steps[index];

					if (step == null || (string.IsNullOrWhiteSpace(step.Text) && step.Action == OnboardingAction.None))
					{
						continue;
					}

					if (_cameraController != null)
					{
						_cameraController.SetAllButtonsInteractable(false);
					}

					bool typingDone = false;
					bool messageDone = false;

					_activeTypingHandler = () => typingDone = true;
					_activeMessageHandler = () => messageDone = true;

					_radio.OnTypingFinished += _activeTypingHandler;
					_radio.OnMessagePrinted += _activeMessageHandler;
					_radio.SendMessageByRadio(step.Text);

					if (step.Action == OnboardingAction.Camera)
					{
						while (!typingDone)
						{
							yield return null;
						}

						_radio.OnTypingFinished -= _activeTypingHandler;
						_activeTypingHandler = null;

						if (_cameraController != null)
						{
							_cameraController.SetOnlyButtonInteractable(step.Argument);
						}

						yield return WaitForCamera(step.Argument);

						if (_cameraController != null)
						{
							_cameraController.SetAllButtonsInteractable(false);
						}

						yield return ResetCameraRoutine();
					}

					while (!messageDone)
					{
						yield return null;
					}

					_radio.OnMessagePrinted -= _activeMessageHandler;
					_activeMessageHandler = null;

					if (_activeTypingHandler != null)
					{
						_radio.OnTypingFinished -= _activeTypingHandler;
						_activeTypingHandler = null;
					}
				}
			}

			FinishOnboarding();
		}

		private IEnumerator WaitForCamera(int targetCameraId)
		{
			if (_cameraController == null)
			{
				yield break;
			}

			bool reached = false;

			_activeCameraHandler = id =>
			{
				if (id == targetCameraId)
				{
					reached = true;
				}
			};

			_cameraController.OnCameraChanged += _activeCameraHandler;

			while (!reached)
			{
				yield return null;
			}

			_cameraController.OnCameraChanged -= _activeCameraHandler;
			_activeCameraHandler = null;
		}

		private IEnumerator ResetCameraRoutine()
		{
			if (_cameraController == null)
			{
				yield break;
			}

			if (_cameraResetDelay > 0f)
			{
				yield return new WaitForSecondsRealtime(_cameraResetDelay);
			}

			yield return _cameraController.ResetCameraWithAnimationRoutine();
		}
	}
}
