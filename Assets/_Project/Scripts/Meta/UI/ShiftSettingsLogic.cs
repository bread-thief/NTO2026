using System.Collections.Generic;
using System.Reflection;
using _Project.Scripts.Gameplay.Configs;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Scripts.Meta.UI
{
    public class ShiftSettingsLogic : MonoBehaviour
    {
        [SerializeField] private ShiftConfig _targetConfig;
        [SerializeField] private ShiftConfig[] _presets = new ShiftConfig[4];

        [SerializeField] private TMP_Dropdown _presetDropdown;

        [SerializeField] private TMP_Text _startHourText;
        [SerializeField] private TMP_Text _startMinuteText;
        [SerializeField] private TMP_Text _endHourText;
        [SerializeField] private TMP_Text _endMinuteText;

        [SerializeField] private Slider _maxTripsSlider;
        [SerializeField] private TextMeshProUGUI _maxTripsText;
        [SerializeField] private Slider _distanceSlider;
        [SerializeField] private TextMeshProUGUI _distanceText;
        [SerializeField] private Toggle _onboardingToggle;

        [SerializeField] private GameObject _lockPanel;
        [SerializeField] private TextMeshProUGUI _autoDifficultyText;

        private int _startHour;
        private int _startMinute;
        private int _endHour;
        private int _endMinute;

        private int _customStartHour;
        private int _customStartMinute;
        private int _customEndHour;
        private int _customEndMinute;
        private int _customMaxTrips;
        private int _customDistance;
        private bool _customOnboarding;
        private bool _hasCustomValues;

        private const int CustomPresetIndex = 3;
        private const string GamesPlayedKey = "GamesPlayedCount";
        private bool _isUpdatingUI;

        private static readonly FieldInfo ShiftNameField = typeof(ShiftConfig).GetField("<ShiftName>k__BackingField",
            BindingFlags.Instance | BindingFlags.NonPublic);

        private static readonly FieldInfo ShiftStartField = typeof(ShiftConfig).GetField("<ShiftStart>k__BackingField",
            BindingFlags.Instance | BindingFlags.NonPublic);

        private static readonly FieldInfo ShiftEndField =
            typeof(ShiftConfig).GetField("<ShiftEnd>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic);

        private static readonly FieldInfo MaxTripsField =
            typeof(ShiftConfig).GetField("<MaxTrips>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic);

        private static readonly FieldInfo DistanceField = typeof(ShiftConfig).GetField("<DistanceInCells>k__BackingField",
            BindingFlags.Instance | BindingFlags.NonPublic);

        private static readonly FieldInfo OnboardingField =
            typeof(ShiftConfig).GetField("<OnboardingEnabled>k__BackingField",
                BindingFlags.Instance | BindingFlags.NonPublic);

        private void Start()
        {
            SetupPresetsDropdown();

            int gamesPlayed = PlayerPrefs.GetInt(GamesPlayedKey, 0);

            if (gamesPlayed == 0)
            {
                if (_lockPanel != null) _lockPanel.SetActive(true);
                SetPresetSilently(0);
                if (_autoDifficultyText != null && _presets != null && _presets.Length > 0 && _presets[0] != null)
                    _autoDifficultyText.text = _presets[0].ShiftName;
            }
            else if (gamesPlayed == 1)
            {
                if (_lockPanel != null) _lockPanel.SetActive(true);
                SetPresetSilently(1);
                if (_autoDifficultyText != null && _presets != null && _presets.Length > 1 && _presets[1] != null)
                    _autoDifficultyText.text = _presets[1].ShiftName;
            }
            else
            {
                if (_lockPanel != null) _lockPanel.SetActive(false);
                SetPresetSilently(0);
            }
        }

        private void SetPresetSilently(int presetIndex)
        {
            if (_presetDropdown != null)
            {
                _presetDropdown.SetValueWithoutNotify(presetIndex);
                _presetDropdown.RefreshShownValue();
            }

            ApplyPreset(presetIndex);
        }

        public void RegisterGameCompleted()
        {
            int gamesPlayed = PlayerPrefs.GetInt(GamesPlayedKey, 0) + 1;
            PlayerPrefs.SetInt(GamesPlayedKey, gamesPlayed);
            PlayerPrefs.Save();
        }

        private void SetupPresetsDropdown()
        {
            if (_presetDropdown == null) return;

            _presetDropdown.ClearOptions();
            List<string> options = new List<string>();

            for (int i = 0; i < _presets.Length; i++)
            {
                options.Add(_presets[i] != null ? _presets[i].ShiftName : $"Пресет {i + 1}");
            }

            _presetDropdown.AddOptions(options);
        }

        public void SelectPreset(int presetIndex)
        {
            if (presetIndex < 0 || presetIndex >= _presets.Length) return;
            ApplyPreset(presetIndex);
        }

        private void ApplyPreset(int presetIndex)
        {
            ShiftConfig source = _presets[presetIndex];
            if (source == null || _targetConfig == null) return;

            ShiftNameField?.SetValue(_targetConfig, source.ShiftName);

            if (presetIndex == CustomPresetIndex && _hasCustomValues)
            {
                ShiftStartField?.SetValue(_targetConfig,
                    new _Project.Scripts.Gameplay.Controllers.Time(_customStartHour, _customStartMinute));
                ShiftEndField?.SetValue(_targetConfig,
                    new _Project.Scripts.Gameplay.Controllers.Time(_customEndHour, _customEndMinute));
                MaxTripsField?.SetValue(_targetConfig, _customMaxTrips);
                DistanceField?.SetValue(_targetConfig, _customDistance);
                OnboardingField?.SetValue(_targetConfig, _customOnboarding);
            }
            else
            {
                ShiftStartField?.SetValue(_targetConfig, source.ShiftStart);
                ShiftEndField?.SetValue(_targetConfig, source.ShiftEnd);
                MaxTripsField?.SetValue(_targetConfig, source.MaxTrips);
                DistanceField?.SetValue(_targetConfig, source.DistanceInCells);
                OnboardingField?.SetValue(_targetConfig, source.OnboardingEnabled);
            }

            SyncUIWithConfig();
        }

        private void SyncUIWithConfig()
        {
            if (_targetConfig == null) return;

            _isUpdatingUI = true;

            ReadTimeFromConfig(_targetConfig.ShiftStart, out _startHour, out _startMinute);
            ReadTimeFromConfig(_targetConfig.ShiftEnd, out _endHour, out _endMinute);

            if (_startHourText != null) _startHourText.text = $"{_startHour:00}";
            if (_startMinuteText != null) _startMinuteText.text = $"{_startMinute:00}";
            if (_endHourText != null) _endHourText.text = $"{_endHour:00}";
            if (_endMinuteText != null) _endMinuteText.text = $"{_endMinute:00}";

            if (_maxTripsSlider != null) _maxTripsSlider.value = _targetConfig.MaxTrips;
            if (_maxTripsText != null) _maxTripsText.text = _targetConfig.MaxTrips.ToString();

            if (_distanceSlider != null) _distanceSlider.value = _targetConfig.DistanceInCells;
            if (_distanceText != null) _distanceText.text = _targetConfig.DistanceInCells.ToString();

            if (_onboardingToggle != null) _onboardingToggle.isOn = _targetConfig.OnboardingEnabled;

            _isUpdatingUI = false;
        }

        private void ReadTimeFromConfig(_Project.Scripts.Gameplay.Controllers.Time time, out int hour, out int minute)
        {
            var type = typeof(_Project.Scripts.Gameplay.Controllers.Time);
            var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

            var hProp = type.GetProperty("Hour", flags) ?? type.GetProperty("Hours", flags);
            var mProp = type.GetProperty("Minute", flags) ?? type.GetProperty("Minutes", flags);

            if (hProp != null && mProp != null)
            {
                hour = (int)hProp.GetValue(time);
                minute = (int)mProp.GetValue(time);
                return;
            }

            var hField = type.GetField("Hour", flags) ?? type.GetField("_hour", flags) ?? type.GetField("hour", flags);
            var mField = type.GetField("Minute", flags) ??
                         type.GetField("_minute", flags) ?? type.GetField("minute", flags);

            hour = hField != null ? (int)hField.GetValue(time) : 0;
            minute = mField != null ? (int)mField.GetValue(time) : 0;
        }

        private void SwitchToCustom()
        {
            if (_targetConfig == null) return;

            _hasCustomValues = true;
            _customStartHour = _startHour;
            _customStartMinute = _startMinute;
            _customEndHour = _endHour;
            _customEndMinute = _endMinute;
            _customMaxTrips = _targetConfig.MaxTrips;
            _customDistance = _targetConfig.DistanceInCells;
            _customOnboarding = _targetConfig.OnboardingEnabled;

            if (_presets[CustomPresetIndex] != null)
            {
                ShiftNameField?.SetValue(_targetConfig, _presets[CustomPresetIndex].ShiftName);
            }

            if (_presetDropdown != null && _presetDropdown.value != CustomPresetIndex)
            {
                _presetDropdown.SetValueWithoutNotify(CustomPresetIndex);
                _presetDropdown.RefreshShownValue();
            }
        }

        public void StartTimeUp(bool isHour = false) => ChangeStartTime(1, isHour);
        public void StartTimeDown(bool isHour = false) => ChangeStartTime(-1, isHour);

        private void ChangeStartTime(int delta, bool isHour)
        {
            if (_isUpdatingUI || _targetConfig == null) return;

            if (isHour)
            {
                _startHour = (_startHour + delta + 24) % 24;
                if (_startHourText != null) _startHourText.text = $"{_startHour:00}";
            }
            else
            {
                _startMinute = (_startMinute + delta + 60) % 60;
                if (_startMinuteText != null) _startMinuteText.text = $"{_startMinute:00}";
            }

            ShiftStartField?.SetValue(_targetConfig,
                new _Project.Scripts.Gameplay.Controllers.Time(_startHour, _startMinute));
            SwitchToCustom();
        }

        public void EndTimeUp(bool isHour = false) => ChangeEndTime(1, isHour);
        public void EndTimeDown(bool isHour = false) => ChangeEndTime(-1, isHour);

        private void ChangeEndTime(int delta, bool isHour)
        {
            if (_isUpdatingUI || _targetConfig == null) return;

            if (isHour)
            {
                _endHour = (_endHour + delta + 24) % 24;
                if (_endHourText != null) _endHourText.text = $"{_endHour:00}";
            }
            else
            {
                _endMinute = (_endMinute + delta + 60) % 60;
                if (_endMinuteText != null) _endMinuteText.text = $"{_endMinute:00}";
            }

            ShiftEndField?.SetValue(_targetConfig, new _Project.Scripts.Gameplay.Controllers.Time(_endHour, _endMinute));
            SwitchToCustom();
        }

        public void SetMaxTrips(float trips)
        {
            if (_isUpdatingUI || _targetConfig == null) return;
            int value = Mathf.Max(1, Mathf.RoundToInt(trips));
            MaxTripsField?.SetValue(_targetConfig, value);
            if (_maxTripsText != null) _maxTripsText.text = value.ToString();
            SwitchToCustom();
        }

        public void SetDistanceInCells(float distance)
        {
            if (_isUpdatingUI || _targetConfig == null) return;
            int value = Mathf.Max(1, Mathf.RoundToInt(distance));
            DistanceField?.SetValue(_targetConfig, value);
            if (_distanceText != null) _distanceText.text = value.ToString();
            SwitchToCustom();
        }

        public void SetOnboardingEnabled(bool isEnabled)
        {
            if (_isUpdatingUI || _targetConfig == null) return;
            OnboardingField?.SetValue(_targetConfig, isEnabled);
            SwitchToCustom();
        }
    }
}