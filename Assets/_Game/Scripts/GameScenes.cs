using UnityEngine;
using UnityEngine.SceneManagement;

public static class GameScenes
{
    public const string MainMenu = "Assets/_Game/Scenes/MainMenu.unity";

    private static readonly (string name, string path)[] Levels =
    {
        ("Research Outpost", "Assets/_Game/Scenes/ResearchOutpost.unity"),
        ("Industrial Sector", "Assets/_Game/Scenes/IndustrialSector.unity"),
        ("Extraction Point", "Assets/_Game/Scenes/ExtractionPoint.unity")
    };

    private static string pendingScene;

    public static bool IsLoading => pendingScene != null;
    public static string LevelName(int level) => Levels[level - 1].name;
    public static bool IsLevelAvailable(int level) => level >= 1 && level <= Levels.Length &&
        Application.CanStreamedLevelBeLoaded(Levels[level - 1].path);

    public static bool TryLoadMainMenu() => TryLoad(MainMenu);

    internal static bool TryLoadLevel(int level) =>
        IsLevelAvailable(level) && TryLoad(Levels[level - 1].path);

    internal static bool TryLoad(string path)
    {
        if (IsLoading || string.IsNullOrEmpty(path) || !Application.CanStreamedLevelBeLoaded(path))
            return false;

        pendingScene = path;
        SceneManager.sceneLoaded += OnSceneLoaded;
        if (SceneManager.LoadSceneAsync(path) != null)
            return true;

        ClearPendingScene();
        return false;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single || scene.path != pendingScene)
            return;

        Time.timeScale = 1f;
        ClearPendingScene();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ClearPendingScene()
    {
        pendingScene = null;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
