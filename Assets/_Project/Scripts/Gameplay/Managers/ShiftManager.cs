using _Project.Scripts.Gameplay.Configs;
using _Project.Scripts.Gameplay.Controllers;
using _Project.Scripts.Gameplay.Onboarding;
using _Project.Scripts.Gameplay.Spawners;
using UnityEngine;

namespace _Project.Scripts.Gameplay.Bootstrap
{
	public class ShiftManager : MonoBehaviour
	{
		[SerializeField] private ShiftConfig _shiftConfig;
		[SerializeField] private TimeController _timeController;
		[SerializeField] private RoutePlannerController _routePlannerController;
		[SerializeField] private DeliveryRouteSpawner _deliveryRouteSpawner;
		[SerializeField] private OnboardingController _onboardingController;

		public bool IsOnboardingPending { get; private set; }

		private void Awake()
		{
			if (_timeController == null)
			{
				_timeController = FindAnyObjectByType<TimeController>();
			}

			if (_routePlannerController == null)
			{
				_routePlannerController = FindAnyObjectByType<RoutePlannerController>();
			}

			if (_deliveryRouteSpawner == null)
			{
				_deliveryRouteSpawner = FindAnyObjectByType<DeliveryRouteSpawner>();
			}

			if (_onboardingController == null)
			{
				_onboardingController = FindAnyObjectByType<OnboardingController>();
			}

			IsOnboardingPending = _shiftConfig != null && _shiftConfig.OnboardingEnabled;

			ApplyConfig();
		}

		private void OnEnable()
		{
			if (_onboardingController != null)
			{
				_onboardingController.OnCompleted += HandleOnboardingCompleted;
			}
		}

		private void OnDisable()
		{
			if (_onboardingController != null)
			{
				_onboardingController.OnCompleted -= HandleOnboardingCompleted;
			}
		}

		private void Start()
		{
			if (!IsOnboardingPending)
			{
				if (_timeController != null)
				{
					_timeController.StartShift();
				}
			}
		}

		private void ApplyConfig()
		{
			if (_shiftConfig == null)
			{
				return;
			}

			if (_timeController != null)
			{
				_timeController.ApplyShiftConfig(_shiftConfig);
			}

			if (_routePlannerController != null)
			{
				_routePlannerController.ApplyShiftConfig(_shiftConfig);
			}

			if (_deliveryRouteSpawner != null)
			{
				_deliveryRouteSpawner.ApplyDistanceConfig(
					_shiftConfig.DistanceInCells);
			}
		}

		private void HandleOnboardingCompleted()
		{
			IsOnboardingPending = false;

			if (_timeController != null && !_timeController.IsShiftActive)
			{
				_timeController.StartShift();
			}
		}
	}
}