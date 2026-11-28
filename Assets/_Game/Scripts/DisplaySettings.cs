using UnityEngine;

internal static class DisplaySettings
{
    private const string FullscreenKey = "RocketBoost.Display.Fullscreen";
    private const int WindowWidth = 1280;
    private const int WindowHeight = 720;
    internal const bool DefaultFullscreen = true;

    internal static bool Fullscreen => PlayerPrefs.GetInt(FullscreenKey, DefaultFullscreen ? 1 : 0) != 0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ApplySavedMode() => Apply(Fullscreen);

    internal static void SetFullscreen(bool fullscreen)
    {
        PlayerPrefs.SetInt(FullscreenKey, fullscreen ? 1 : 0);
        PlayerPrefs.Save();
        Apply(fullscreen);
    }

    private static void Apply(bool fullscreen)
    {
        var display = Screen.mainWindowDisplayInfo;
        if (fullscreen)
        {
            var resolution = Screen.currentResolution;
            int width = display.width > 0 ? display.width : resolution.width;
            int height = display.height > 0 ? display.height : resolution.height;
            Screen.SetResolution(width, height, FullScreenMode.FullScreenWindow);
            return;
        }

        var workArea = display.workArea;
        float scale = workArea.width > 0 && workArea.height > 0
            ? Mathf.Min(1f, 0.9f * workArea.width / WindowWidth, 0.9f * workArea.height / WindowHeight)
            : 1f;
        Screen.SetResolution(Mathf.RoundToInt(WindowWidth * scale), Mathf.RoundToInt(WindowHeight * scale),
            FullScreenMode.Windowed);
    }
}
