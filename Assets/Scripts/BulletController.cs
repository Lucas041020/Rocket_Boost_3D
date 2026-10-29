using UnityEngine;

public class BulletController : MonoBehaviour
{
    [Header("Bullet Settings")]
    [SerializeField] private float bulletLifeTime = 1f;

    void OnEnable()
    {
        Invoke(nameof(DeactivateBullet),bulletLifeTime);
    }

    private void DeactivateBullet()
    {
        gameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        DeactivateBullet();

        //TODO: Particles, damage to enemy, damage to player
    }
}
