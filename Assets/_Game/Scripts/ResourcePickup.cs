using System;
using DG.Tweening;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider))]
public sealed class ResourcePickup : MonoBehaviour
{
    public enum ResourceType
    {
        Health,
        Fuel,
        Ammo,
        Shield
    }

    [SerializeField] private ResourceType resource;
    [SerializeField, Min(1)] private int amount = 25;
    [SerializeField] private Transform visual;
    [SerializeField, Min(0f)] private float floatHeight = 0.16f;
    [SerializeField, Tooltip("Unique and stable within the level for checkpoint restoration.")]
    private string saveId;

    public ResourceType Resource => resource;
    public string SaveId => saveId;
    public event Action<ResourcePickup, float> Collected;

    private bool claimed;
    private Vector3 visualOrigin;
    private Tween floatTween;

    private void OnEnable()
    {
        if (!visual || floatHeight <= 0f)
            return;

        visualOrigin = visual.localPosition;
        floatTween = visual.DOLocalMoveY(visualOrigin.y + floatHeight, 1.1f)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }

    private void OnDisable()
    {
        if (floatTween == null)
            return;

        floatTween.Kill();
        floatTween = null;
        if (visual)
            visual.localPosition = visualOrigin;
    }

    private void OnTriggerEnter(Collider other) => TryCollect(other);

    private void OnTriggerStay(Collider other) => TryCollect(other);

    internal void RestoreCollected()
    {
        claimed = true;
        gameObject.SetActive(false);
    }

    private void TryCollect(Collider other)
    {
        if (claimed || !isActiveAndEnabled || amount <= 0)
            return;

        Rigidbody player = other.attachedRigidbody;
        if (!player || !player.CompareTag("Player") ||
            !player.TryGetComponent(out LevelFlow flow) || flow.CurrentState != LevelFlow.State.Active)
            return;

        // Claim before applying the resource, since its change event runs synchronously.
        claimed = true;
        float restored = ApplyResource(player);
        if (restored <= 0f)
        {
            claimed = false;
            return;
        }

        try
        {
            if (resource != ResourceType.Shield)
                GameAudio.PlayGameplay(GameAudio.Cue.Pickup);
            Collected?.Invoke(this, restored);
        }
        finally
        {
            gameObject.SetActive(false);
        }
    }

    private float ApplyResource(Rigidbody player)
    {
        switch (resource)
        {
            case ResourceType.Health when player.TryGetComponent(out HealthScript health):
                float previousHealth = health.CurrentHealth;
                health.AddHealth(amount);
                return health.CurrentHealth - previousHealth;

            case ResourceType.Fuel when player.TryGetComponent(out PlayerFuel fuel):
                float previousFuel = fuel.CurrentFuel;
                fuel.AddFuel(amount);
                return fuel.CurrentFuel - previousFuel;

            case ResourceType.Ammo when player.TryGetComponent(out PlayerShooting shooting):
                int previousReserve = shooting.ReserveAmmo;
                shooting.AddReserveAmmo(amount);
                return shooting.ReserveAmmo - previousReserve;

            case ResourceType.Shield when player.TryGetComponent(out PlayerShield shield):
                return shield.TryActivate() ? shield.Duration : 0f;

            default:
                return 0f;
        }
    }
}
