using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(LevelFlow))]
public sealed class PlayerShield : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float duration = 5f;
    [SerializeField] private GameObject effect;

    private LevelFlow flow;
    private double expiresAt;

    public float Duration => duration;
    public float RemainingTime => (float)System.Math.Max(0d, expiresAt - Time.timeAsDouble);
    public bool IsActive => RemainingTime > 0f;

    private void Awake() => flow = GetComponent<LevelFlow>();

    private void OnEnable()
    {
        flow.StateChanged += OnLevelFinished;
        Clear();
    }

    private void Update()
    {
        if (expiresAt > 0d && !IsActive)
            Clear();
    }

    private void OnDisable()
    {
        flow.StateChanged -= OnLevelFinished;
        Clear();
    }

    public bool TryActivate()
    {
        if (!isActiveAndEnabled || flow.CurrentState != LevelFlow.State.Active || duration <= 0f)
            return false;

        expiresAt = Time.timeAsDouble + duration;
        if (effect)
            effect.SetActive(true);
        GameAudio.PlayGameplay(GameAudio.Cue.Shield);
        return true;
    }

    internal void Clear()
    {
        expiresAt = 0d;
        if (effect)
            effect.SetActive(false);
    }

    private void OnLevelFinished(LevelFlow.State state) => Clear();
}
