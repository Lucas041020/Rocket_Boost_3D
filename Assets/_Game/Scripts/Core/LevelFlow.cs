using System;
using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(HealthScript), typeof(PlayerController))]
public sealed class LevelFlow : MonoBehaviour
{
    public enum State
    {
        Active,
        Defeat,
        Victory
    }

    [SerializeField, Min(0f)] private float restartDelay = 2f;
    [SerializeField, Range(1, GameProgress.LastLevel)] private int levelNumber = 1;

    private HealthScript health;
    private PlayerController playerController;

    public State CurrentState { get; private set; } = State.Active;
    public bool IsPaused { get; private set; }
    public int LevelNumber => Mathf.Clamp(levelNumber, 1, GameProgress.LastLevel);
    public event Action<State> StateChanged;
    internal event Action PositionRestored;

    private void Awake()
    {
        health = GetComponent<HealthScript>();
        playerController = GetComponent<PlayerController>();
    }

    private void OnEnable()
    {
        health.Died += HandleDeath;
    }

    private void OnDisable()
    {
        health.Died -= HandleDeath;
        if (IsPaused && !GameScenes.IsLoading)
            Time.timeScale = 1f;
        IsPaused = false;
    }

    public bool TrySetPaused(bool paused)
    {
        if (CurrentState != State.Active || GameScenes.IsLoading || IsPaused == paused)
            return false;

        IsPaused = paused;
        playerController.enabled = !paused;
        GameAudio.SetGameplayPaused(paused);
        Time.timeScale = paused ? 0f : 1f;
        return true;
    }

    public bool TryWin()
    {
        return !health.IsDead && TryFinish(State.Victory);
    }

    internal void RestorePosition(Transform respawnPoint)
    {
        var body = GetComponent<Rigidbody>();
        transform.SetPositionAndRotation(respawnPoint.position, respawnPoint.rotation);
        body.position = respawnPoint.position;
        body.rotation = respawnPoint.rotation;
        if (!body.isKinematic)
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }
        Physics.SyncTransforms();
        PositionRestored?.Invoke();
    }

    private void HandleDeath()
    {
        if (TryFinish(State.Defeat))
            StartCoroutine(RestartAfterDefeat());
    }

    private bool TryFinish(State result)
    {
        if (CurrentState != State.Active)
            return false;

        CurrentState = result;
        if (IsPaused)
            Time.timeScale = 1f;
        IsPaused = false;
        playerController.enabled = false;
        StateChanged?.Invoke(CurrentState);
        return true;
    }

    private IEnumerator RestartAfterDefeat()
    {
        yield return new WaitForSecondsRealtime(restartDelay);
        GameScenes.TryLoad(gameObject.scene.path);
    }
}
