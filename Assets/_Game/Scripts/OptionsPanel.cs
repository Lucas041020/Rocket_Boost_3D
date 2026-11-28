using System;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

[RequireComponent(typeof(MenuPanel))]
public sealed class OptionsPanel : MonoBehaviour
{
    [SerializeField] private Slider[] sliders;
    [SerializeField] private TMP_Text[] percentages;
    [SerializeField] private UnityEngine.UI.Toggle fullscreenToggle;
    [SerializeField, Tooltip("Optional mixer with MasterVolume, MusicVolume and SfxVolume exposed.")]
    private AudioMixer mixer;

    private bool changed;

    public event Action BackRequested;
    internal MenuPanel Panel => GetComponent<MenuPanel>();

    private void Awake()
    {
        for (int i = 0; i < sliders.Length; i++)
        {
            int channel = i;
            sliders[i].onValueChanged.AddListener(value => SetVolume(channel, Mathf.RoundToInt(value)));
        }
        if (fullscreenToggle)
            fullscreenToggle.onValueChanged.AddListener(DisplaySettings.SetFullscreen);
    }

    private void OnEnable() => Refresh();

    private void OnDisable() => SaveChanges();

    private void OnApplicationQuit() => SaveChanges();

    public void RestoreDefaults()
    {
        VolumeSettings.RestoreDefaults();
        DisplaySettings.SetFullscreen(DisplaySettings.DefaultFullscreen);
        changed = false;
        Refresh();
        ApplySavedVolumes();
    }

    public void RequestBack() => BackRequested?.Invoke();

    internal void ApplySavedVolumes() => VolumeSettings.Apply(mixer);

    private void SetVolume(int channel, int percent)
    {
        VolumeSettings.Set(channel, percent);
        ShowPercentage(channel, percent);
        ApplySavedVolumes();
        changed = true;
    }

    private void Refresh()
    {
        if (fullscreenToggle)
            fullscreenToggle.SetIsOnWithoutNotify(DisplaySettings.Fullscreen);

        for (int channel = 0; channel < sliders.Length; channel++)
        {
            int value = VolumeSettings.Read(channel);
            sliders[channel].SetValueWithoutNotify(value);
            ShowPercentage(channel, value);
        }
    }

    private void ShowPercentage(int channel, int percent) => percentages[channel].text = $"{percent} %";

    private void SaveChanges()
    {
        if (!changed)
            return;

        PlayerPrefs.Save();
        changed = false;
    }
}
