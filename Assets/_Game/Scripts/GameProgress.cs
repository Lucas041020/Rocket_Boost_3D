using System;
using System.Globalization;
using UnityEngine;

public static class GameProgress
{
    public const int LastLevel = 3;
    private const string BestScoreKey = "RocketBoost.BestScore";
    private const string UnlockedLevelKey = "RocketBoost.UnlockedLevel";
    private const string ActiveRunKey = "RocketBoost.ActiveRun";

    private static RunSaveState localRetry;

    public static long BestScore =>
        long.TryParse(PlayerPrefs.GetString(BestScoreKey), NumberStyles.None, CultureInfo.InvariantCulture, out long score)
            ? score : 0;
    public static int HighestUnlockedLevel => Mathf.Clamp(PlayerPrefs.GetInt(UnlockedLevelKey, 1), 1, LastLevel);
    public static int? SavedLevel => ReadActiveRun()?.level;
    public static bool HasSavedGame => SavedLevel.HasValue;
    public static bool CanContinue => SavedLevel is int level && GameScenes.IsLevelAvailable(level);

    public static bool TryStartNewGame() => TryStartLevel(1);

    public static bool TryStartLevel(int level)
    {
        if (level > HighestUnlockedLevel || !GameScenes.TryLoadLevel(level))
            return false;

        localRetry = null;
        SaveRun(RunSaveState.AtLevelStart(level, 0));
        return true;
    }

    public static bool TryContinue() => TryContinue(expectedLevel: null);

    internal static bool TryContinue(int? expectedLevel)
    {
        var saved = ReadActiveRun();
        if (saved == null || (expectedLevel.HasValue && saved.level != expectedLevel.Value) ||
            !GameScenes.TryLoadLevel(saved.level))
            return false;

        localRetry = null;
        return true;
    }

    internal static bool TryRestartSavedLevel(int level)
    {
        var saved = ReadActiveRun();
        return saved != null && saved.level == level && TryRestartLevel(level, saved.levelStartScore, canSave: true);
    }

    internal static bool TryRestartLevel(int level, long startingScore, bool canSave)
    {
        if (!GameScenes.TryLoadLevel(level))
            return false;

        SaveRetry(RunSaveState.AtLevelStart(level, startingScore), canSave);
        return true;
    }

    internal static RunSaveState GetLevelStart(int level, out bool canSave)
    {
        var saved = ReadActiveRun();
        var retry = localRetry;
        localRetry = null;
        canSave = saved == null || saved.level == level;
        if (canSave && saved != null)
            return saved;

        // Opening another scene directly in the Editor leaves the saved run available to Continue.
        return retry != null && retry.level == level ? retry : RunSaveState.AtLevelStart(level, 0);
    }

    internal static void SaveRetry(RunSaveState state, bool canSave)
    {
        if (canSave)
            SaveRun(state);
        else
            localRetry = state;
    }

    internal static void SaveRun(RunSaveState state)
    {
        PlayerPrefs.SetString(ActiveRunKey, JsonUtility.ToJson(state));
        PlayerPrefs.Save();
    }

    internal static void RegisterScore(long score)
    {
        if (score <= BestScore)
            return;

        PlayerPrefs.SetString(BestScoreKey, score.ToString(CultureInfo.InvariantCulture));
        PlayerPrefs.Save();
    }

    internal static void CompleteLevel(int level, long score, bool canSave)
    {
        PlayerPrefs.SetInt(UnlockedLevelKey, Mathf.Max(HighestUnlockedLevel, Mathf.Min(LastLevel, level + 1)));
        if (canSave)
        {
            if (level == LastLevel)
                PlayerPrefs.DeleteKey(ActiveRunKey);
            else
                PlayerPrefs.SetString(ActiveRunKey, JsonUtility.ToJson(RunSaveState.AtLevelStart(level + 1, score)));
        }
        PlayerPrefs.Save();
    }

    private static RunSaveState ReadActiveRun()
    {
        string json = PlayerPrefs.GetString(ActiveRunKey);
        if (string.IsNullOrWhiteSpace(json))
            return null;

        try
        {
            var state = JsonUtility.FromJson<RunSaveState>(json);
            return state != null && state.version == RunSaveState.Version && state.level >= 1 &&
                state.level <= LastLevel && state.score >= 0 && state.levelStartScore >= 0 ? state : null;
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSession() => localRetry = null;
}
