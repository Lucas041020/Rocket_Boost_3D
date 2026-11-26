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
        maximumHealth = Mathf.Max(1f, maximumHealth);
        CurrentHealth = maximumHealth;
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
