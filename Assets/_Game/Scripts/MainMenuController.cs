using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class MainMenuController : MonoBehaviour
{
    [SerializeField] private MenuPanel home;
    [SerializeField] private MenuPanel story;
    [SerializeField] private MenuPanel credits;
    [SerializeField] private MenuPanel confirmation;
    [SerializeField] private OptionsPanel options;
    [SerializeField] private LevelSelectPanel levelSelection;
    [SerializeField] private Button continueButton;
    [SerializeField] private TMP_Text saveStatus;
    [SerializeField] private TMP_Text bestScore;
    [SerializeField] private TMP_Text confirmationMessage;

    private MenuPanel current;
    private MenuPanel confirmationOrigin;
    private int pendingLevel;
    private bool showStory;

    private void Awake()
    {
        options.BackRequested += ShowHome;
        levelSelection.BackRequested += ShowHome;
        levelSelection.LevelRequested += SelectLevel;
    }

    private void OnDestroy()
    {
        options.BackRequested -= ShowHome;
        levelSelection.BackRequested -= ShowHome;
        levelSelection.LevelRequested -= SelectLevel;
    }

    private void Start()
    {
        options.ApplySavedVolumes();
        ShowHome();
    }

    private void Update()
    {
        if (GameScenes.IsLoading || Keyboard.current?.escapeKey.wasPressedThisFrame != true)
            return;

        if (current == confirmation)
            CancelConfirmation();
        else if (current != home)
            ShowHome();
    }

    public void ShowHome()
    {
        int? savedLevel = GameProgress.SavedLevel;
        bool loadable = savedLevel is int level && GameScenes.IsLevelAvailable(level);
        continueButton.interactable = loadable;
        saveStatus.text = savedLevel is int saved
            ? GameScenes.LevelName(saved) + (loadable ? string.Empty : " · escenario pendiente")
            : "Sin partida guardada";
        bestScore.text = $"Récord personal · {FormatScore(GameProgress.BestScore)}";
        SwitchTo(home);
    }

    public void NewGame() => RequestStart(1, true);

    public void ContinueGame()
    {
        if (!GameProgress.TryContinue())
            ShowHome();
    }

    public void ShowLevels()
    {
        levelSelection.Refresh();
        SwitchTo(levelSelection.Panel);
    }

    public void ShowOptions() => SwitchTo(options.Panel);
    public void ShowCredits() => SwitchTo(credits);
    public void Quit() => Application.Quit();

    public void LaunchStory() => GameProgress.TryStartNewGame();

    public void ConfirmStart()
    {
        if (showStory)
            SwitchTo(story);
        else if (!GameProgress.TryStartLevel(pendingLevel))
            ShowLevels();
    }

    public void CancelConfirmation() => SwitchTo(confirmationOrigin);

    private void SelectLevel(int level) => RequestStart(level, false);

    private void RequestStart(int level, bool withStory)
    {
        if (GameScenes.IsLoading || !GameScenes.IsLevelAvailable(level))
            return;

        pendingLevel = level;
        showStory = withStory;
        if (!GameProgress.HasSavedGame)
        {
            ConfirmStart();
            return;
        }

        confirmationOrigin = current;
        confirmationMessage.text = $"Se sustituirá la partida guardada al empezar {GameScenes.LevelName(level)}.";
        SwitchTo(confirmation);
    }

    private void SwitchTo(MenuPanel panel)
    {
        if (current && current != panel)
            current.Hide();
        current = panel;
        current.Show();
    }

    internal static string FormatScore(long score) =>
        score.ToString("N0", CultureInfo.GetCultureInfo("es-ES"));
}
