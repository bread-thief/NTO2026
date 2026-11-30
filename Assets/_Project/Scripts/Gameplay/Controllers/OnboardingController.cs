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

		private void Awake()
		{
			if (_timeController == null)
			{
				_timeController = FindAnyObjectByType<TimeController>();
			}

			if (_cameraController == null)
			{
				_cameraController = FindAnyObjectByType<CameraController>();
			}

			if (_routePlannerController == null)
			{
				_routePlannerController = FindAnyObjectByType<RoutePlannerController>();
			}

			if (_mapMarkerMaker == null)
			{
				_mapMarkerMaker = FindAnyObjectByType<MapMarkerMaker>();
			}

			if (_mapNoteMaker == null)
			{
				_mapNoteMaker = FindAnyObjectByType<MapNoteMaker>();
			}

			if (_radio == null)
			{
				_radio = FindAnyObjectByType<Radio.Radio>();
			}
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
			if (_routine != null)
			{
				StopCoroutine(_routine);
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

					if (step == null || string.IsNullOrWhiteSpace(step.Text) && step.Action == OnboardingAction.None)
					{
						continue;
					}

					if (_cameraController != null)
					{
						_cameraController.SetAllButtonsInteractable(false);
					}

					bool typingDone = false;
					bool messageDone = false;

					Action typingHandler = () => typingDone = true;
					Action messageHandler = () => messageDone = true;

					_radio.OnTypingFinished += typingHandler;
					_radio.OnMessagePrinted += messageHandler;
					_radio.SendMessageByRadio(step.Text);

					if (step.Action == OnboardingAction.Camera)
					{
						while (!typingDone)
						{
							yield return null;
						}

						_radio.OnTypingFinished -= typingHandler;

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

					_radio.OnMessagePrinted -= messageHandler;

					if (step.Action != OnboardingAction.Camera)
					{
						_radio.OnTypingFinished -= typingHandler;
					}
				}
			}

			if (_cameraController != null)
			{
				_cameraController.SetAllButtonsInteractable(true);
			}

			SetWorldInputBlocked(false);

			OnCompleted?.Invoke();
		}

		private IEnumerator WaitForCamera(int targetCameraId)
		{
			if (_cameraController == null)
			{
				yield break;
			}

			bool reached = false;

			Action<int> handler = id =>
			{
				if (id == targetCameraId)
				{
					reached = true;
				}
			};

			_cameraController.OnCameraChanged += handler;

			while (!reached)
			{
				yield return null;
			}

			_cameraController.OnCameraChanged -= handler;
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