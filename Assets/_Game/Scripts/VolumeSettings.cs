using UnityEngine;
using UnityEngine.Audio;

internal static class VolumeSettings
{
    private static readonly string[] Keys = { "RocketBoost.Volume.Master", "RocketBoost.Volume.Music", "RocketBoost.Volume.SFX" };
    private static readonly string[] MixerParameters = { "MasterVolume", "MusicVolume", "SfxVolume" };
    private static readonly int[] Defaults = { 100, 70, 85 };

    internal static int Read(int channel) => Mathf.Clamp(PlayerPrefs.GetInt(Keys[channel], Defaults[channel]), 0, 100);

    internal static void Set(int channel, int percent) => PlayerPrefs.SetInt(Keys[channel], Mathf.Clamp(percent, 0, 100));

    internal static void RestoreDefaults()
    {
        for (int channel = 0; channel < Defaults.Length; channel++)
            Set(channel, Defaults[channel]);
        PlayerPrefs.Save();
    }

    internal static void Apply(AudioMixer mixer)
    {
        if (!mixer)
            return;

        for (int channel = 0; channel < MixerParameters.Length; channel++)
        {
            float linearVolume = Read(channel) * 0.01f;
            mixer.SetFloat(MixerParameters[channel], 20f * Mathf.Log10(Mathf.Max(0.0001f, linearVolume)));
        }
    }
}
