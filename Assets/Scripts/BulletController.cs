using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class BulletController : MonoBehaviour
{
    [SerializeField] private float bulletLifeTime = 1f;

    private readonly RaycastHit[] sweepHits = new RaycastHit[12];
    private Rigidbody body;
    private SphereCollider hitbox;
    private TrailRenderer trail;
    private Transform owner;
    private int damage;
    private bool spent;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        hitbox = GetComponent<SphereCollider>();
        trail = GetComponent<TrailRenderer>();
    }

    public void PrepareShot(Transform shooter, int shotDamage)
    {
        owner = shooter;
        damage = shotDamage;
        spent = false;
    }

    private void OnEnable()
    {
        if (trail)
            trail.Clear();
        Invoke(nameof(DeactivateBullet), bulletLifeTime);
    }

    private void OnDisable()
    {
        CancelInvoke(nameof(DeactivateBullet));
        owner = null;
        damage = 0;
        spent = false;

        if (body && !body.isKinematic)
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }
    }

    private void FixedUpdate()
    {
        if (!owner || spent)
            return;

        Vector3 travel = body.linearVelocity * Time.fixedDeltaTime;
        float distance = travel.magnitude;
        if (distance <= 0f)
            return;

        Vector3 center = hitbox.transform.TransformPoint(hitbox.center);
        Vector3 scale = hitbox.transform.lossyScale;
        float radius = hitbox.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Max(Mathf.Abs(scale.y), Mathf.Abs(scale.z)));
        Vector3 direction = travel / distance;
        int count = Physics.SphereCastNonAlloc(center, radius, direction, sweepHits, distance, Physics.AllLayers, QueryTriggerInteraction.Collide);
        var hits = sweepHits;
        if (count == sweepHits.Length)
        {
            hits = Physics.SphereCastAll(center, radius, direction, distance, Physics.AllLayers, QueryTriggerInteraction.Collide);
            count = hits.Length;
        }

        // Cast results are unordered. A wall in front of an enemy must take the hit.
        float nearest = float.PositiveInfinity;
        FlyingEnemy target = null;
        for (int i = 0; i < count; i++)
        {
            var hit = hits[i];
            if (hit.distance >= nearest || !TryResolveImpact(hit.collider, out var enemy))
                continue;

            nearest = hit.distance;
            target = enemy;
        }

        if (nearest < float.PositiveInfinity)
            Impact(target);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isActiveAndEnabled && owner && !spent && TryResolveImpact(other, out var enemy))
            Impact(enemy);
    }

    private bool TryResolveImpact(Collider other, out FlyingEnemy enemy)
    {
        enemy = null;
        if (!other || other.transform.IsChildOf(owner) || other.attachedRigidbody == body ||
            Physics.GetIgnoreLayerCollision(gameObject.layer, other.gameObject.layer) ||
            other.GetComponentInParent<BulletController>())
            return false;

        enemy = other.GetComponentInParent<FlyingEnemy>();
        return enemy ? enemy.isActiveAndEnabled : !other.isTrigger;
    }

    private void Impact(FlyingEnemy enemy)
    {
        spent = true;
        if (enemy)
            enemy.TakeProjectileDamage(damage);
        DeactivateBullet();
    }

    private void DeactivateBullet()
    {
        gameObject.SetActive(false);
    }
}
