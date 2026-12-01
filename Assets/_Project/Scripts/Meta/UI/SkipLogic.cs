using _Project.Scripts.Gameplay.Configs;
using _Project.Scripts.Gameplay.Onboarding;
using UnityEngine;

namespace _Project.Scripts.Meta.UI
{
    public class SkipLogic : MonoBehaviour
    {
        [SerializeField] private GameObject _skipButton;
        [SerializeField] private ShiftConfig _shiftConfig;
        [SerializeField] private OnboardingController _onboardingController;

        private void Awake()
        {
            if (_onboardingController == null)
            {
                _onboardingController = FindAnyObjectByType<OnboardingController>();
            }

            if (_skipButton != null && (_shiftConfig == null || !_shiftConfig.OnboardingEnabled))
            {
                _skipButton.SetActive(false);
            }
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

        public void Skip()
        {
            if (_onboardingController != null)
            {
                _onboardingController.Stop();
            }

            HideSkipButton();
        }

        private void HandleOnboardingCompleted()
        {
            HideSkipButton();
        }

        private void HideSkipButton()
        {
            if (_skipButton != null)
            {
                _skipButton.SetActive(false);
            }
        }
    }
}