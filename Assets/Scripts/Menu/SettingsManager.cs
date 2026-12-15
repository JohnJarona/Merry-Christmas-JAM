using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public sealed class SettingsManager : MonoBehaviour
{
    [SerializeField] private Slider _masterVolumeSlider;
    [SerializeField] private Slider _sfxVolumeSlider;
    [SerializeField] private Slider _musicVolumeSlider;
    [SerializeField] private AudioMixer _mixer;
    [SerializeField] private string _paramMasterVolName;
    [SerializeField] private string _paramSFXVolName;
    [SerializeField] private string _paramMusicVolName;
    public void Start()
    {
        float masterVol = PlayerPrefs.GetFloat($"SAVE_KEY_{_paramMasterVolName}", 1f);
        float sfxVol = PlayerPrefs.GetFloat($"SAVE_KEY_{_paramSFXVolName}", 1f);
        float musicVol = PlayerPrefs.GetFloat($"SAVE_KEY_{_paramMusicVolName}", 1f);

        _masterVolumeSlider.value = masterVol;
        _sfxVolumeSlider.value = sfxVol;
        _musicVolumeSlider.value = musicVol;
    }
    private void OnEnable()
    {
        _masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
        _sfxVolumeSlider.onValueChanged.AddListener(SetSFXVolume);
        _musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
    }
    private void OnDisable()
    {
        if (_masterVolumeSlider != null) _masterVolumeSlider.onValueChanged.RemoveListener(SetMasterVolume);
        if (_sfxVolumeSlider != null) _masterVolumeSlider.onValueChanged.RemoveListener(SetSFXVolume);
        if (_musicVolumeSlider != null) _masterVolumeSlider.onValueChanged.RemoveListener(SetMusicVolume);
    }
    private void SetMasterVolume(float value) => SetMixerVolume(_paramMasterVolName, value);
    private void SetSFXVolume(float value) => SetMixerVolume(_paramSFXVolName, value);
    private void SetMusicVolume(float value) => SetMixerVolume(_paramMusicVolName, value);
    private void SetMixerVolume(string param, float value)
    {
        PlayerPrefs.SetFloat($"SAVE_KEY_{param}", value);
        _mixer.SetFloat(param, Mathf.Log10(value) * 20);
    }
}
