using System;
using UnityEngine;
using UnityEngine.Serialization;

[DisallowMultipleComponent]
public class HealthScript : MonoBehaviour
{
    [FormerlySerializedAs("health")]
    [SerializeField, Min(1f)] private float maximumHealth = 100f;

    public float CurrentHealth { get; private set; }
    public float MaxHealth => maximumHealth;
    public bool IsDead => CurrentHealth <= 0f;

    public event Action<float, float> HealthChanged;
    public event Action Died;

    private void Awake()
    {
        ResetHealth(maximumHealth);
    }

    public void ResetHealth(float maxHealth)
    {
        float newMax = Mathf.Max(1f, maxHealth);
        bool changed = CurrentHealth != newMax || maximumHealth != newMax;
        maximumHealth = newMax;
        CurrentHealth = newMax;
        if (changed)
            HealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    public void ReduceHealth(int damage)
    {
        if (damage > 0 && !IsDead)
            SetHealth(CurrentHealth - damage);
    }

    public void AddHealth(int cure)
    {
        if (cure > 0 && !IsDead)
            SetHealth(CurrentHealth + cure);
    }

    internal void RestoreHealth(float value)
    {
        if (value > 0f)
            SetHealth(value);
    }

    private void SetHealth(float value)
    {
        float newHealth = Mathf.Clamp(value, 0f, maximumHealth);
        if (newHealth == CurrentHealth)
            return;

        CurrentHealth = newHealth;
        HealthChanged?.Invoke(CurrentHealth, MaxHealth);
        if (newHealth == 0f)
            Died?.Invoke();
    }
}
