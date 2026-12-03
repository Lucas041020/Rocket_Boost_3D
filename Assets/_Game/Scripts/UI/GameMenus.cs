using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class GameMenus : MonoBehaviour
{
    [SerializeField] private MenuPanel pause;
    [SerializeField] private OptionsPanel options;
    [SerializeField] private MenuPanel victory;
    [SerializeField] private TMP_Text victoryTitle;
    [SerializeField] private TMP_Text finalScore;
    [SerializeField] private TMP_Text bestScore;
    [SerializeField] private TMP_Text nextLevelStatus;
    [SerializeField] private Button advanceButton;

    private LevelFlow flow;
    private ScoreManager score;
    private MenuPanel current;

    private void Awake()
    {
        var player = GameObject.FindWithTag("Player");
        flow = player ? player.GetComponent<LevelFlow>() : null;
        score = player ? player.GetComponent<ScoreManager>() : null;
    }

    private void OnEnable()
    {
        options.BackRequested += ShowPause;
        if (flow)
            flow.StateChanged += OnLevelStateChanged;
        if (score)
            score.LevelCompleted += ShowVictory;
    }

    private void Start() => options.ApplySavedVolumes();

    private void OnDisable()
    {
        options.BackRequested -= ShowPause;
        if (flow)
        {
            flow.StateChanged -= OnLevelStateChanged;
            if (flow.IsPaused)
                flow.TrySetPaused(false);
        }
        if (score)
            score.LevelCompleted -= ShowVictory;
    }

    private void Update()
    {
        if (!flow || flow.CurrentState != LevelFlow.State.Active || GameScenes.IsLoading ||
            Keyboard.current?.escapeKey.wasPressedThisFrame != true)
            return;

        if (!flow.IsPaused)
            ShowPause();
        else if (current == options.Panel)
            ShowPause();
        else
            Resume();
    }

    public void Resume()
    {
        if (flow && flow.TrySetPaused(false))
            SwitchTo(null);
    }

    public void ShowOptions()
    {
        if (flow && flow.IsPaused)
            SwitchTo(options.Panel);
    }

    public void Restart()
    {
        if (flow && flow.IsPaused && score)
            score.TryRestartLevel();
    }

    public void ReturnToMainMenu() => GameScenes.TryLoadMainMenu();

    public void Advance()
    {
        if (score)
            score.TryAdvance();
    }

    private void ShowPause()
    {
        if (flow && flow.CurrentState == LevelFlow.State.Active && (flow.IsPaused || flow.TrySetPaused(true)))
            SwitchTo(pause);
    }

    private void OnLevelStateChanged(LevelFlow.State state)
    {
        if (state == LevelFlow.State.Defeat)
            SwitchTo(null);
    }

    private void ShowVictory()
    {
        bool final = flow.LevelNumber == GameProgress.LastLevel;
        victoryTitle.text = final ? "Protocolo de escape completado" : "Nivel completado";
        finalScore.text = $"Puntuación {(final ? "final" : "acumulada")} · {MainMenuController.FormatScore(score.CurrentScore)}";
        bestScore.text = $"Récord personal · {MainMenuController.FormatScore(GameProgress.BestScore)}";
        advanceButton.gameObject.SetActive(!final);
        advanceButton.interactable = score.CanAdvance;
        nextLevelStatus.text = final ? string.Empty : ShowNextLevel(flow.LevelNumber + 1);
        SwitchTo(victory);
    }

    private static string ShowNextLevel(int level) => GameScenes.LevelName(level) +
        (GameScenes.IsLevelAvailable(level) ? string.Empty : " · escenario pendiente");

    private void SwitchTo(MenuPanel panel)
    {
        if (current && current != panel)
            current.Hide();
        current = panel;
        if (current)
            current.Show();
    }
}
