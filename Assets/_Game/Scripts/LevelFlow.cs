using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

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

    private HealthScript health;
    private PlayerController playerController;

    public State CurrentState { get; private set; } = State.Active;
    public event Action<State> StateChanged;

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
    }

    public bool TryWin()
    {
        return !health.IsDead && TryFinish(State.Victory);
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
        playerController.enabled = false;
        StateChanged?.Invoke(CurrentState);
        return true;
    }

    private IEnumerator RestartAfterDefeat()
    {
        yield return new WaitForSecondsRealtime(restartDelay);
        SceneManager.LoadSceneAsync(gameObject.scene.path);
    }
}
