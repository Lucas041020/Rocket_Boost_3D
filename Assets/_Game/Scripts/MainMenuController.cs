using System;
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
    [SerializeField] private MenuPanel levelActions;
    [SerializeField] private OptionsPanel options;
    [SerializeField] private LevelSelectPanel levelSelection;
    [SerializeField] private Button continueButton;
    [SerializeField] private TMP_Text saveStatus;
    [SerializeField] private TMP_Text bestScore;
    [SerializeField] private TMP_Text confirmationTitle;
    [SerializeField] private TMP_Text confirmationMessage;
    [SerializeField] private TMP_Text confirmationButtonLabel;
    [SerializeField] private TMP_Text selectedLevelTitle;
    [SerializeField] private Button continueLevelButton;
    [SerializeField] private TMP_Text startLevelButtonLabel;

    private MenuPanel current;
    private MenuPanel confirmationOrigin;
    private MenuPanel storyOrigin;
    private Action confirmedAction;
    private int selectedLevel;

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
        else if (current == story)
            BackFromStory();
        else if (current == levelActions)
            BackFromLevel();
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

    public void NewGame()
    {
        if (GameScenes.IsLoading || !GameScenes.IsLevelAvailable(1))
            return;

        if (GameProgress.SavedLevel is int saved)
            ConfirmReplacement($"Se sustituirá la partida guardada de {GameScenes.LevelName(saved)} al comenzar una nueva partida.",
                () => ShowStory(home));
        else
            ShowStory(home);
    }

    public void ContinueGame()
    {
        if (!GameProgress.TryContinue())
            ShowHome();
    }

    public void ShowLevels() => ShowLevelList();

    public void BackFromLevel() => ShowLevelList(selectedLevel);

    public void BackFromStory() => SwitchTo(storyOrigin);

    public void ShowOptions() => SwitchTo(options.Panel);
    public void ShowCredits() => SwitchTo(credits);
    public void Quit() => Application.Quit();

    public void LaunchStory() => GameProgress.TryStartNewGame();

    public void ConfirmStart()
    {
        if (current != confirmation || GameScenes.IsLoading)
            return;

        var action = confirmedAction;
        confirmedAction = null;
        action?.Invoke();
    }

    public void CancelConfirmation()
    {
        confirmedAction = null;
        SwitchTo(confirmationOrigin);
    }

    public void ContinueLevel()
    {
        if (current != levelActions || GameScenes.IsLoading)
            return;

        if (!GameProgress.TryContinue(selectedLevel) && !GameScenes.IsLoading)
            ShowLevelActions();
    }

    public void StartOrRestartLevel()
    {
        int level = selectedLevel;
        if (current != levelActions || GameScenes.IsLoading)
            return;

        int? saved = GameProgress.SavedLevel;
        if (saved == level)
        {
            AskConfirmation("¿Reiniciar nivel?", "Se perderá el progreso realizado en este nivel. ¿Quieres reiniciarlo?",
                "Reiniciar nivel", () =>
                {
                    if (!GameProgress.TryRestartSavedLevel(level))
                        ShowLevelActions();
                });
        }
        else if (saved is int otherLevel)
            ConfirmReplacement(
                $"Se sustituirá la partida guardada de {GameScenes.LevelName(otherLevel)} al iniciar {GameScenes.LevelName(level)}.",
                () => StartSelectedLevel(level));
        else if (level == 1)
            ShowStory(levelActions);
        else
            StartSelectedLevel(level);
    }

    private void SelectLevel(int level)
    {
        selectedLevel = level;
        ShowLevelActions();
    }

    private void ShowLevelActions()
    {
        bool hasSave = GameProgress.SavedLevel == selectedLevel;
        selectedLevelTitle.text = GameScenes.LevelName(selectedLevel);
        continueLevelButton.interactable = hasSave;
        startLevelButtonLabel.text = hasSave ? "Reiniciar nivel" : "Iniciar nivel";
        SwitchTo(levelActions);
    }

    private void ShowLevelList(int? preferredLevel = null)
    {
        levelSelection.Refresh();
        SwitchTo(levelSelection.Panel, preferredLevel is int level ? levelSelection.GetLevelButton(level) : null);
    }

    private void ShowStory(MenuPanel origin)
    {
        storyOrigin = origin;
        SwitchTo(story);
    }

    private void StartSelectedLevel(int level)
    {
        if (!GameProgress.TryStartLevel(level))
            ShowLevelActions();
    }

    private void ConfirmReplacement(string message, Action action) =>
        AskConfirmation("¿Sustituir la partida?", message, "Sustituir", action);

    private void AskConfirmation(string title, string message, string actionLabel, Action action)
    {
        confirmationOrigin = current;
        confirmedAction = action;
        confirmationTitle.text = title;
        confirmationMessage.text = message;
        confirmationButtonLabel.text = actionLabel;
        SwitchTo(confirmation);
    }

    private void SwitchTo(MenuPanel panel, Selectable preferredSelection = null)
    {
        if (current && current != panel)
            current.Hide();
        current = panel;
        current.Show(preferredSelection);
    }

    internal static string FormatScore(long score) =>
        score.ToString("N0", CultureInfo.GetCultureInfo("es-ES"));
}
