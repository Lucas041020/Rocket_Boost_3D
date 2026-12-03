using System;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider))]
public sealed class SecurityDoor : MonoBehaviour
{
    [SerializeField] private EnemySpawner spawner;
    [SerializeField, Tooltip("Save ID of the wave in the assigned EnemySpawner.")]
    private string waveId;

    [SerializeField] private Transform upperPanel;
    [SerializeField] private Transform lowerPanel;
    [SerializeField, Min(0.01f)] private float openingDistance = 3.5f;
    [SerializeField, Min(0.01f)] private float openingDuration = 1f;
    [SerializeField] private Renderer[] indicators;
    [SerializeField] private Material lockedMaterial;
    [SerializeField] private Material unlockedMaterial;

    private BoxCollider blocker;
    private Vector3 upperClosed;
    private Vector3 lowerClosed;
    private float progress;
    private bool opening;

    public EnemySpawner.SpawnGroup Wave { get; private set; }
    public bool IsUnlocked { get; private set; }
    public bool IsPassable => IsUnlocked && blocker && !blocker.enabled;

    private void Awake()
    {
        blocker = GetComponent<BoxCollider>();
        if (upperPanel)
            upperClosed = upperPanel.localPosition;
        if (lowerPanel)
            lowerClosed = lowerPanel.localPosition;

        if (!spawner || string.IsNullOrWhiteSpace(waveId))
            return;

        foreach (var group in spawner.Groups)
        {
            if (!string.Equals(group.SaveId, waveId, StringComparison.Ordinal))
                continue;
            if (Wave != null)
            {
                Wave = null;
                return;
            }
            Wave = group;
        }
    }

    private void OnEnable()
    {
        if (Wave != null)
        {
            spawner.WaveCompleted += BeginOpening;
            spawner.WaveRestored += ApplyWaveState;
        }

        ApplyWaveState(Wave);
    }

    private void OnDisable()
    {
        if (spawner && Wave != null)
        {
            spawner.WaveCompleted -= BeginOpening;
            spawner.WaveRestored -= ApplyWaveState;
        }
        opening = false;
    }

    private void Update()
    {
        if (opening)
            MovePanels(Mathf.MoveTowards(progress, 1f, Time.deltaTime / openingDuration));
    }

    private void BeginOpening(EnemySpawner.SpawnGroup wave)
    {
        if (wave != Wave || !wave.IsCompleted || IsUnlocked)
            return;

        SetUnlocked(true);
        opening = true;
        GameAudio.PlayGameplay(GameAudio.Cue.Door);
    }

    private void ApplyWaveState(EnemySpawner.SpawnGroup wave)
    {
        if (wave != Wave)
            return;

        SetUnlocked(wave?.IsCompleted == true);
        MovePanels(IsUnlocked ? 1f : 0f);
        opening = false;
    }

    private void SetUnlocked(bool unlocked)
    {
        IsUnlocked = unlocked;
        if (indicators == null)
            return;

        foreach (var indicator in indicators)
        {
            if (indicator)
                indicator.sharedMaterial = unlocked ? unlockedMaterial : lockedMaterial;
        }
    }

    private void MovePanels(float amount)
    {
        progress = amount;
        Vector3 offset = Vector3.up * (openingDistance * Mathf.SmoothStep(0f, 1f, progress));
        if (upperPanel)
            upperPanel.localPosition = upperClosed + offset;
        if (lowerPanel)
            lowerPanel.localPosition = lowerClosed - offset;

        // Keep the complete barrier in place until both panels have cleared the passage.
        blocker.enabled = progress < 1f;
        if (!blocker.enabled)
            opening = false;
    }
}
