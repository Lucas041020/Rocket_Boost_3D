using System;
using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(ObjectPool))]
public class PlayerShooting : MonoBehaviour
{
    [Header("Ammo Settings")]
    [FormerlySerializedAs("currentAmmo")]
    [SerializeField, Min(0)] private int initialAmmo = 10;
    [SerializeField, Min(1)] private int maxAmmo = 10;
    [SerializeField, Min(0)] private int initialReserveAmmo = 30;

    [Header("Shooting Settings")]
    [SerializeField] private float bulletSpeed = 20f;
    [SerializeField] private float shootRate = 0.25f;
    [SerializeField, Min(1f)] private float bulletDamage = 10;

    public int CurrentAmmo { get; private set; }
    public int MagazineCapacity => maxAmmo;
    public int ReserveAmmo { get; private set; }

    public event Action<int, int, int> AmmoChanged;

    private Transform bulletSpawnPoint;
    private ObjectPool bulletPool;
    private float lastShotTime;

    private void Awake()
    {
        maxAmmo = Mathf.Max(1, maxAmmo);
        CurrentAmmo = Mathf.Clamp(initialAmmo, 0, maxAmmo);
        ReserveAmmo = Mathf.Max(0, initialReserveAmmo);
        bulletSpawnPoint = transform.Find("ShootPoint");
        bulletPool = GetComponent<ObjectPool>();
    }

    public bool CanShoot()
    {
        return CurrentAmmo > 0 && Time.time - lastShotTime >= shootRate;
    }

    public void Shoot()
    {
        if (!CanShoot() || !bulletPool || !bulletSpawnPoint)
            return;

        GameObject bullet = bulletPool.GetObjectFromPool(PrepareBullet);
        if (!bullet || !bullet.activeInHierarchy)
            return;

        Rigidbody body = bullet.GetComponent<Rigidbody>();
        body.angularVelocity = Vector3.zero;
        body.linearVelocity = bulletSpawnPoint.up * bulletSpeed;

        lastShotTime = Time.time;
        CurrentAmmo--;
        NotifyAmmoChanged();
        GameAudio.PlayGameplay(GameAudio.Cue.Shot);
    }

    private bool PrepareBullet(GameObject bullet)
    {
        if (!bullet.TryGetComponent(out Rigidbody body) || body.isKinematic ||
            !bullet.TryGetComponent(out BulletController projectile) || !projectile.enabled)
            return false;

        bullet.transform.SetPositionAndRotation(bulletSpawnPoint.position, bulletSpawnPoint.rotation);
        projectile.PrepareShot(transform, Mathf.Max(1, Mathf.RoundToInt(bulletDamage)));
        return true;
    }

    public void Reload()
    {
        int transferred = Mathf.Min(MagazineCapacity - CurrentAmmo, ReserveAmmo);
        if (transferred <= 0)
            return;

        CurrentAmmo += transferred;
        ReserveAmmo -= transferred;
        NotifyAmmoChanged();
    }

    public void AddReserveAmmo(int amount)
    {
        if (amount <= 0 || ReserveAmmo == int.MaxValue)
            return;

        ReserveAmmo = (int)Math.Min((long)ReserveAmmo + amount, int.MaxValue);
        NotifyAmmoChanged();
    }

    internal void RestoreAmmo(int magazine, int reserve)
    {
        CurrentAmmo = Mathf.Clamp(magazine, 0, MagazineCapacity);
        ReserveAmmo = Mathf.Max(0, reserve);
        NotifyAmmoChanged();
    }

    private void NotifyAmmoChanged()
    {
        AmmoChanged?.Invoke(CurrentAmmo, MagazineCapacity, ReserveAmmo);
    }
}
