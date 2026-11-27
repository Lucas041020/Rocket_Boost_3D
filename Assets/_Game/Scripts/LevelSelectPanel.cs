using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(MenuPanel))]
public sealed class LevelSelectPanel : MonoBehaviour
{
    [SerializeField] private Button[] levelButtons;
    [SerializeField] private TMP_Text[] levelTitles;
    [SerializeField] private TMP_Text[] levelStatuses;
    [SerializeField] private Color availableColor = new(0.45f, 0.86f, 0.9f);
    [SerializeField] private Color unavailableColor = new(0.71f, 0.78f, 0.83f);

    public event Action<int> LevelRequested;
    public event Action BackRequested;
    internal MenuPanel Panel => GetComponent<MenuPanel>();
    internal Button GetLevelButton(int level) => levelButtons[level - 1];

    internal void Refresh()
    {
        int highestUnlocked = GameProgress.HighestUnlockedLevel;
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int level = i + 1;
            bool unlocked = level <= highestUnlocked;
            bool available = GameScenes.IsLevelAvailable(level);
            levelTitles[i].text = GameScenes.LevelName(level);
            levelButtons[i].interactable = unlocked && available;
            string access = unlocked ? "Desbloqueado" : "Bloqueado";
            levelStatuses[i].text = available ? access : access + " · escenario pendiente";
            levelStatuses[i].color = available ? availableColor : unavailableColor;
        }
    }

    public void RequestLevel(int level)
    {
        if (level <= GameProgress.HighestUnlockedLevel && GameScenes.IsLevelAvailable(level))
            LevelRequested?.Invoke(level);
    }

    public void RequestBack() => BackRequested?.Invoke();
}
