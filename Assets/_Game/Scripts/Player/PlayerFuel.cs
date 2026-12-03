using System;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class PlayerFuel : MonoBehaviour
{
    [SerializeField, Min(1f)] private float maxFuel = 100f;
    [SerializeField, Min(0.01f)] private float consumptionPerSecond = 5f;

    public float CurrentFuel { get; private set; }
    public float MaxFuel => maxFuel;

    public event Action<float, float> FuelChanged;

    private void Awake()
    {
        maxFuel = Mathf.Max(1f, maxFuel);
        consumptionPerSecond = Mathf.Max(0.01f, consumptionPerSecond);
        CurrentFuel = maxFuel;
    }

    // Returns the fraction of this physics step that the remaining fuel can support.
    public float ConsumeForThrust(float seconds)
    {
        if (!(seconds > 0f) || CurrentFuel <= 0f)
            return 0f;

        float cost = consumptionPerSecond * seconds;
        float consumed = Mathf.Min(CurrentFuel, cost);
        SetFuel(CurrentFuel - consumed);
        return consumed / cost;
    }

    public void AddFuel(float amount)
    {
        if (amount > 0f)
            SetFuel(CurrentFuel + amount);
    }

    internal void RestoreFuel(float amount) => SetFuel(amount);

    private void SetFuel(float amount)
    {
        float newFuel = Mathf.Clamp(amount, 0f, MaxFuel);
        if (newFuel == CurrentFuel)
            return;

        CurrentFuel = newFuel;
        FuelChanged?.Invoke(CurrentFuel, MaxFuel);
    }
}
