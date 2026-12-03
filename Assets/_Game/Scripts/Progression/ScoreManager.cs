using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(LevelFlow), typeof(PlayerFuel), typeof(PlayerShooting))]
[RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
public sealed class ScoreManager : MonoBehaviour
{
    private const int DronePoints = 100;
    private const int PickupPoints = 25;
    private const int CheckpointPoints = 100;
    private const int VictoryPoints = 500;
    private const int DeathPenalty = 100;

    public long CurrentScore { get; private set; }
    public event Action<long> ScoreChanged;
    public event Action<Checkpoint> CheckpointReached;
    public event Action LevelCompleted;

    public bool CanAdvance =>
        canSave && flow.CurrentState == LevelFlow.State.Victory && flow.LevelNumber < GameProgress.LastLevel &&
        GameProgress.SavedLevel == flow.LevelNumber + 1 && GameScenes.IsLevelAvailable(flow.LevelNumber + 1);

    private LevelFlow flow;
    private HealthScript health;
    private PlayerFuel fuel;
    private PlayerShooting shooting;
    private Rigidbody body;
    private BoxCollider hull;
    private Checkpoint[] checkpoints;
    private ResourcePickup[] pickups;
    private EnemySpawner[] spawners;
    private RunSaveState retryState;
    private bool canSave;
    private readonly HashSet<string> activatedCheckpoints = new(StringComparer.Ordinal);
    private readonly HashSet<string> collectedPickups = new(StringComparer.Ordinal);

    private void Awake()
    {
        flow = GetComponent<LevelFlow>();
        health = GetComponent<HealthScript>();
        fuel = GetComponent<PlayerFuel>();
        shooting = GetComponent<PlayerShooting>();
        body = GetComponent<Rigidbody>();
        hull = GetComponent<BoxCollider>();
        checkpoints = FindInLevel<Checkpoint>();
        pickups = FindInLevel<ResourcePickup>();
        spawners = FindInLevel<EnemySpawner>();
    }

    private T[] FindInLevel<T>() where T : Component =>
        gameObject.scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<T>(true)).ToArray();

    private void OnEnable()
    {
        flow.StateChanged += OnLevelFinished;
        foreach (var pickup in pickups)
            pickup.Collected += OnPickupCollected;
        foreach (var spawner in spawners)
            spawner.DroneDestroyed += OnDroneDestroyed;
    }

    private void OnDisable()
    {
        flow.StateChanged -= OnLevelFinished;
        foreach (var pickup in pickups)
        {
            if (pickup)
                pickup.Collected -= OnPickupCollected;
        }
        foreach (var spawner in spawners)
        {
            if (spawner)
                spawner.DroneDestroyed -= OnDroneDestroyed;
        }
    }

    private void Start()
    {
        retryState = GameProgress.GetLevelStart(flow.LevelNumber, out canSave);
        if (!string.IsNullOrEmpty(retryState.checkpointId))
        {
            var checkpoint = FindCheckpoint(retryState.checkpointId);
            if (checkpoint && checkpoint.CanRespawn(body, hull) && HasValidResources(retryState))
            {
                RestoreCheckpoint(checkpoint);
            }
            else
            {
                // A removed or obstructed checkpoint falls back to the launch pad.
                retryState.score = Math.Min(retryState.score, retryState.levelStartScore);
                retryState.checkpointId = null;
                retryState.activatedCheckpointIds = null;
                retryState.collectedPickupIds = null;
                retryState.waves = null;
            }
        }

        if (string.IsNullOrEmpty(retryState.checkpointId))
        {
            SaveResources(retryState);
            if (canSave)
                GameProgress.SaveRun(retryState);
        }

        SetScore(retryState.score);
    }

    public bool TryRestartLevel() => retryState != null && flow.CurrentState == LevelFlow.State.Active &&
        GameProgress.TryRestartLevel(flow.LevelNumber, retryState.levelStartScore, canSave);

    public bool TryAdvance() => CanAdvance && GameProgress.TryContinue();

    internal void TryActivate(Checkpoint checkpoint)
    {
        if (!CanScore() || FindCheckpoint(checkpoint.Id) != checkpoint || activatedCheckpoints.Contains(checkpoint.Id) ||
            !checkpoint.CanRespawn(body, hull))
            return;

        activatedCheckpoints.Add(checkpoint.Id);
        Award(CheckpointPoints);
        retryState.checkpointId = checkpoint.Id;
        retryState.score = CurrentScore;
        retryState.activatedCheckpointIds = activatedCheckpoints.ToArray();
        retryState.collectedPickupIds = collectedPickups.ToArray();
        retryState.waves = spawners.Where(spawner => spawner).SelectMany(spawner => spawner.Groups)
            .Where(group => !string.IsNullOrWhiteSpace(group.SaveId))
            .Select(group => new RunSaveState.WaveProgress
            {
                id = group.SaveId,
                started = group.HasStarted,
                destroyed = group.DestroyedCount
            }).ToArray();
        SaveResources(retryState);
        if (canSave)
            GameProgress.SaveRun(retryState);

        checkpoint.SetActivated();
        GameAudio.PlayGameplay(GameAudio.Cue.Checkpoint);
        CheckpointReached?.Invoke(checkpoint);
    }

    private void OnDroneDestroyed()
    {
        if (CanScore())
            Award(DronePoints);
    }

    private void OnPickupCollected(ResourcePickup pickup, float amount)
    {
        if (!CanScore() || amount <= 0f)
            return;

        if (string.IsNullOrWhiteSpace(pickup.SaveId) || collectedPickups.Add(pickup.SaveId))
            Award(PickupPoints);
    }

    private void OnLevelFinished(LevelFlow.State state)
    {
        if (retryState == null)
            return;

        if (state == LevelFlow.State.Defeat)
        {
            // Roll back this attempt first, then charge the penalty to the saved balance.
            retryState.score = Math.Max(0, retryState.score - DeathPenalty);
            GameProgress.SaveRetry(retryState, canSave);
            SetScore(retryState.score);
        }
        else if (state == LevelFlow.State.Victory)
        {
            Award(VictoryPoints);
            GameProgress.CompleteLevel(flow.LevelNumber, CurrentScore, canSave);
            LevelCompleted?.Invoke();
        }
    }

    private bool CanScore() => retryState != null && flow.CurrentState == LevelFlow.State.Active;

    private void Award(int points)
    {
        long score = CurrentScore > long.MaxValue - points ? long.MaxValue : CurrentScore + points;
        GameProgress.RegisterScore(score);
        SetScore(score);
    }

    private void SetScore(long score)
    {
        if (CurrentScore == score)
            return;
        CurrentScore = score;
        ScoreChanged?.Invoke(score);
    }

    private Checkpoint FindCheckpoint(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return null;

        Checkpoint found = null;
        foreach (var checkpoint in checkpoints)
        {
            if (!checkpoint || checkpoint.Id != id)
                continue;
            if (found)
                return null;
            found = checkpoint;
        }
        return found;
    }

    private void SaveResources(RunSaveState state)
    {
        state.health = health.CurrentHealth;
        state.fuel = fuel.CurrentFuel;
        state.magazine = shooting.CurrentAmmo;
        state.reserve = shooting.ReserveAmmo;
    }

    private static bool HasValidResources(RunSaveState state) =>
        float.IsFinite(state.health) && state.health > 0f && float.IsFinite(state.fuel) &&
        state.fuel >= 0f && state.magazine >= 0 && state.reserve >= 0;

    private void RestoreCheckpoint(Checkpoint checkpoint)
    {
        GetComponent<PlayerShield>()?.Clear();
        flow.RestorePosition(checkpoint.RespawnPoint);
        health.RestoreHealth(retryState.health);
        fuel.RestoreFuel(retryState.fuel);
        shooting.RestoreAmmo(retryState.magazine, retryState.reserve);

        activatedCheckpoints.UnionWith(retryState.activatedCheckpointIds ?? Array.Empty<string>());
        activatedCheckpoints.Add(checkpoint.Id);
        collectedPickups.UnionWith(retryState.collectedPickupIds ?? Array.Empty<string>());
        foreach (var savedCheckpoint in checkpoints)
        {
            if (savedCheckpoint && activatedCheckpoints.Contains(savedCheckpoint.Id))
                savedCheckpoint.SetActivated();
        }
        foreach (var pickup in pickups)
        {
            if (pickup && collectedPickups.Contains(pickup.SaveId))
                pickup.RestoreCollected();
        }

        if (retryState.waves == null)
            return;

        foreach (var spawner in spawners)
        {
            foreach (var group in spawner.Groups)
            {
                foreach (var savedWave in retryState.waves)
                {
                    if (savedWave.id != group.SaveId)
                        continue;

                    spawner.RestoreWave(group, savedWave.started, savedWave.destroyed);
                    break;
                }
            }
        }
    }
}
