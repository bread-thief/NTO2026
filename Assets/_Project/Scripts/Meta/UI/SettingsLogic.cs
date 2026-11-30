using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using TMPro;

public class SettingsMenu : MonoBehaviour
{
    public TMP_Dropdown resolutionDropdown;
    public TMP_Dropdown qualityDropdown;
    public TMP_Dropdown fpsDropdown;
    public TMP_Dropdown msaaDropdown;

    public Slider masterVolumeSlider;
    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;
    public Slider renderScaleSlider;
    public Slider shadowDistanceSlider;
    public Slider brightnessSlider;
    public Slider sensitivitySlider;

    public Toggle fullscreenToggle;
    public Toggle vsyncToggle;

    public AudioMixer audioMixer;
    public Light directionalLight;

    private Resolution[] resolutions;
    private readonly int[] fpsLimits = { 30, 60, 120, 144, -1 };
    private readonly int[] msaaLevels = { 1, 2, 4, 8 };

    private void Start()
    {
        SetupResolutions();
        SetupQuality();
        SetupFPS();
        SetupMSAA();
        LoadSettings();
    }

    private void SetupResolutions()
    {
        resolutions = Screen.resolutions;
        resolutionDropdown.ClearOptions();

        List<string> options = new List<string>();
        int currentResolutionIndex = 0;

        for (int i = 0; i < resolutions.Length; i++)
        {
            string option = resolutions[i].width + " x " + resolutions[i].height;
            options.Add(option);

            if (resolutions[i].width == Screen.currentResolution.width &&
                resolutions[i].height == Screen.currentResolution.height)
            {
                currentResolutionIndex = i;
            }
        }

        resolutionDropdown.AddOptions(options);
        int savedRes = PlayerPrefs.GetInt("ResolutionIndex", currentResolutionIndex);
        resolutionDropdown.value = savedRes;
        resolutionDropdown.RefreshShownValue();
        SetResolution(savedRes);
    }

    private void SetupQuality()
    {
        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(new List<string>(QualitySettings.names));

        int savedQuality = PlayerPrefs.GetInt("QualityLevel", QualitySettings.GetQualityLevel());
        qualityDropdown.value = savedQuality;
        qualityDropdown.RefreshShownValue();
        SetQuality(savedQuality);
    }

    private void SetupFPS()
    {
        fpsDropdown.ClearOptions();
        fpsDropdown.AddOptions(new List<string> { "30", "60", "120", "144", "Unlimited" });

        int savedFpsIndex = PlayerPrefs.GetInt("FPSIndex", 4);
        fpsDropdown.value = savedFpsIndex;
        fpsDropdown.RefreshShownValue();
        SetFPS(savedFpsIndex);
    }

    private void SetupMSAA()
    {
        msaaDropdown.ClearOptions();
        msaaDropdown.AddOptions(new List<string> { "Off", "2x", "4x", "8x" });

        int savedMsaaIndex = PlayerPrefs.GetInt("MSAAIndex", 0);
        msaaDropdown.value = savedMsaaIndex;
        msaaDropdown.RefreshShownValue();
        SetMSAA(savedMsaaIndex);
    }

    private void LoadSettings()
    {
        float masterVol = PlayerPrefs.GetFloat("MasterVolume", 1f);
        if (masterVolumeSlider != null) masterVolumeSlider.value = masterVol;
        SetMasterVolume(masterVol);

        float musicVol = PlayerPrefs.GetFloat("MusicVolume", 1f);
        if (musicVolumeSlider != null) musicVolumeSlider.value = musicVol;
        SetMusicVolume(musicVol);

        float sfxVol = PlayerPrefs.GetFloat("SFXVolume", 1f);
        if (sfxVolumeSlider != null) sfxVolumeSlider.value = sfxVol;
        SetSFXVolume(sfxVol);

        float renderScale = PlayerPrefs.GetFloat("RenderScale", 1f);
        if (renderScaleSlider != null) renderScaleSlider.value = renderScale;
        SetRenderScale(renderScale);

        float shadowDist = PlayerPrefs.GetFloat("ShadowDistance", 50f);
        if (shadowDistanceSlider != null) shadowDistanceSlider.value = shadowDist;
        SetShadowDistance(shadowDist);

        float brightness = PlayerPrefs.GetFloat("Brightness", 1f);
        if (brightnessSlider != null) brightnessSlider.value = brightness;
        SetBrightness(brightness);

        float sensitivity = PlayerPrefs.GetFloat("Sensitivity", 1f);
        if (sensitivitySlider != null) sensitivitySlider.value = sensitivity;
        SetSensitivity(sensitivity);

        bool isFullscreen = PlayerPrefs.GetInt("Fullscreen", Screen.fullScreen ? 1 : 0) == 1;
        if (fullscreenToggle != null) fullscreenToggle.isOn = isFullscreen;
        SetFullscreen(isFullscreen);

        bool isVsync = PlayerPrefs.GetInt("VSync", QualitySettings.vSyncCount > 0 ? 1 : 0) == 1;
        if (vsyncToggle != null) vsyncToggle.isOn = isVsync;
        SetVSync(isVsync);
    }

    public void SetResolution(int resolutionIndex)
    {
        if (resolutions == null || resolutions.Length == 0) return;
        Resolution resolution = resolutions[resolutionIndex];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
        PlayerPrefs.SetInt("ResolutionIndex", resolutionIndex);
    }

    public void SetQuality(int qualityIndex)
    {
        QualitySettings.SetQualityLevel(qualityIndex);
        PlayerPrefs.SetInt("QualityLevel", qualityIndex);
    }

    public void SetFPS(int fpsIndex)
    {
        Application.targetFrameRate = fpsLimits[fpsIndex];
        PlayerPrefs.SetInt("FPSIndex", fpsIndex);
    }

    public void SetMSAA(int msaaIndex)
    {
        if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urpAsset)
        {
            urpAsset.msaaSampleCount = msaaLevels[msaaIndex];
        }
        PlayerPrefs.SetInt("MSAAIndex", msaaIndex);
    }

    public void SetMasterVolume(float volume)
    {
        AudioListener.volume = volume;
        if (audioMixer != null) audioMixer.SetFloat("MasterVolume", Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20f);
        PlayerPrefs.SetFloat("MasterVolume", volume);
    }

    public void SetMusicVolume(float volume)
    {
        if (audioMixer != null) audioMixer.SetFloat("MusicVolume", Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20f);
        PlayerPrefs.SetFloat("MusicVolume", volume);
    }

    public void SetSFXVolume(float volume)
    {
        if (audioMixer != null) audioMixer.SetFloat("SFXVolume", Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20f);
        PlayerPrefs.SetFloat("SFXVolume", volume);
    }

    public void SetRenderScale(float scale)
    {
        if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urpAsset)
        {
            urpAsset.renderScale = scale;
        }
        PlayerPrefs.SetFloat("RenderScale", scale);
    }

    public void SetShadowDistance(float distance)
    {
        if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urpAsset)
        {
            urpAsset.shadowDistance = distance;
        }
        PlayerPrefs.SetFloat("ShadowDistance", distance);
    }

    public void SetBrightness(float intensity)
    {
        if (directionalLight != null)
        {
            directionalLight.intensity = intensity;
        }
        PlayerPrefs.SetFloat("Brightness", intensity);
    }

    public void SetSensitivity(float sensitivity)
    {
        PlayerPrefs.SetFloat("Sensitivity", sensitivity);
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
        LoadSettings();
    }
}
