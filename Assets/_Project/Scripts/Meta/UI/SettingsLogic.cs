using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace _Project.Scripts.Meta.UI
{
    public class SettingsLogic : MonoBehaviour
    {
        [SerializeField] private TMP_Dropdown _resolutionDropdown;
        [SerializeField] private TMP_Dropdown _fpsDropdown;
        [SerializeField] private TMP_Dropdown _msaaDropdown;

        [SerializeField] private Slider _masterVolumeSlider;
        [SerializeField] private Slider _musicVolumeSlider;

        [SerializeField] private Toggle _fullscreenToggle;
        [SerializeField] private Toggle _vsyncToggle;

        [SerializeField] private AudioMixer _audioMixer;

        private Resolution[] _resolutions;
        private readonly int[] _fpsLimits = { 30, 60, 120, 144, -1 };
        private readonly int[] _msaaLevels = { 1, 2, 4, 8 };

        private void Start()
        {
            SetupResolutions();
            SetupFPS();
            SetupMSAA();
            LoadSettings();
        }

        private void SetupResolutions()
        {
            _resolutions = Screen.resolutions;
            _resolutionDropdown.ClearOptions();

            List<string> options = new List<string>();
            int currentResolutionIndex = 0;

            for (int i = 0; i < _resolutions.Length; i++)
            {
                string option = _resolutions[i].width + " x " + _resolutions[i].height;
                options.Add(option);

                if (_resolutions[i].width == Screen.currentResolution.width &&
                    _resolutions[i].height == Screen.currentResolution.height)
                {
                    currentResolutionIndex = i;
                }
            }

            _resolutionDropdown.AddOptions(options);
            int savedRes = PlayerPrefs.HasKey("ResolutionIndex")
                ? PlayerPrefs.GetInt("ResolutionIndex")
                : currentResolutionIndex;

            _resolutionDropdown.value = savedRes;
            _resolutionDropdown.RefreshShownValue();
            SetResolution(savedRes);
        }

        private void SetupFPS()
        {
            _fpsDropdown.ClearOptions();
            _fpsDropdown.AddOptions(new List<string> { "30", "60", "120", "144", "Unlimited" });

            int currentFpsIndex = Array.IndexOf(_fpsLimits, Application.targetFrameRate);
            if (currentFpsIndex < 0) currentFpsIndex = 4;

            int savedFpsIndex = PlayerPrefs.HasKey("FPSIndex")
                ? PlayerPrefs.GetInt("FPSIndex")
                : currentFpsIndex;

            _fpsDropdown.value = savedFpsIndex;
            _fpsDropdown.RefreshShownValue();
            SetFPS(savedFpsIndex);
        }

        private void SetupMSAA()
        {
            _msaaDropdown.ClearOptions();
            _msaaDropdown.AddOptions(new List<string> { "Off", "2x", "4x", "8x" });

            int currentMsaa = 1;
            if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urpAsset)
            {
                currentMsaa = urpAsset.msaaSampleCount;
            }
            int currentMsaaIndex = Array.IndexOf(_msaaLevels, currentMsaa);
            if (currentMsaaIndex < 0) currentMsaaIndex = 0;

            int savedMsaaIndex = PlayerPrefs.HasKey("MSAAIndex")
                ? PlayerPrefs.GetInt("MSAAIndex")
                : currentMsaaIndex;

            _msaaDropdown.value = savedMsaaIndex;
            _msaaDropdown.RefreshShownValue();
            SetMSAA(savedMsaaIndex);
        }

        private void LoadSettings()
        {
            float currentMasterVol = AudioListener.volume;
            /*if (_audioMixer != null && _audioMixer.GetFloat("MasterVolume", out float masterDb))
            {
                currentMasterVol = Mathf.Pow(10f, masterDb / 20f);
            }*/
            float masterVol = PlayerPrefs.HasKey("MasterVolume") ? PlayerPrefs.GetFloat("MasterVolume") : currentMasterVol;
            if (_masterVolumeSlider != null) _masterVolumeSlider.value = masterVol;
            SetMasterVolume(masterVol);

            float currentMusicVol = 1f;
            if (_audioMixer != null && _audioMixer.GetFloat("MusicVolume", out float musicDb))
            {
                currentMusicVol = Mathf.Pow(10f, musicDb / 20f);
            }
            float musicVol = PlayerPrefs.HasKey("MusicVolume") ? PlayerPrefs.GetFloat("MusicVolume") : currentMusicVol;
            if (_musicVolumeSlider != null) _musicVolumeSlider.value = musicVol;
            SetMusicVolume(musicVol);

            bool isFullscreen = PlayerPrefs.HasKey("Fullscreen") ? PlayerPrefs.GetInt("Fullscreen") == 1 : Screen.fullScreen;
            if (_fullscreenToggle != null) _fullscreenToggle.isOn = isFullscreen;
            SetFullscreen(isFullscreen);

            bool isVsync = PlayerPrefs.HasKey("VSync") ? PlayerPrefs.GetInt("VSync") == 1 : QualitySettings.vSyncCount > 0;
            if (_vsyncToggle != null) _vsyncToggle.isOn = isVsync;
            SetVSync(isVsync);

            PlayerPrefs.Save();
        }

        public void SetResolution(int resolutionIndex)
        {
            if (_resolutions == null || _resolutions.Length == 0) return;
            Resolution resolution = _resolutions[resolutionIndex];
            Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
            PlayerPrefs.SetInt("ResolutionIndex", resolutionIndex);
        }

        public void SetFPS(int fpsIndex)
        {
            Application.targetFrameRate = _fpsLimits[fpsIndex];
            PlayerPrefs.SetInt("FPSIndex", fpsIndex);
        }

        public void SetMSAA(int msaaIndex)
        {
            if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urpAsset)
            {
                urpAsset.msaaSampleCount = _msaaLevels[msaaIndex];
            }
            PlayerPrefs.SetInt("MSAAIndex", msaaIndex);
        }

        public void SetMasterVolume(float volume)
        {
            AudioListener.volume = volume;
            //if (_audioMixer != null) _audioMixer.SetFloat("MasterVolume", Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20f);
            PlayerPrefs.SetFloat("MasterVolume", volume);
        }

        public void SetMusicVolume(float volume)
        {
            if (_audioMixer != null) _audioMixer.SetFloat("MusicVolume", Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20f);
            PlayerPrefs.SetFloat("MusicVolume", volume);
        }

        public void SetFullscreen(bool isFullscreen)
        {
            Screen.fullScreen = isFullscreen;
            PlayerPrefs.SetInt("Fullscreen", isFullscreen ? 1 : 0);
        }

        public void SetVSync(bool isVsync)
        {
            QualitySettings.vSyncCount = isVsync ? 1 : 0;
            PlayerPrefs.SetInt("VSync", isVsync ? 1 : 0);
        }

        public void SaveAndApply()
        {
            PlayerPrefs.Save();
        }

        public void ResetToDefaults()
        {
            PlayerPrefs.DeleteAll();
            SetupResolutions();
            SetupFPS();
            SetupMSAA();
            LoadSettings();
        }
    }
}

