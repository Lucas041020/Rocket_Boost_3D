using System;
using UnityEngine;

[DisallowMultipleComponent]
public class FlyingEnemy : MonoBehaviour
{
    [SerializeField] private EnemyData data;

    [Header("Detection Settings")]
    [SerializeField, Min(0f)] private float detectionRange = 5f;
    [SerializeField, Min(0f)] private float loseRange = 7f;

    [Header("Movement Settings")]
    [SerializeField, Min(0.01f)] private float moveSpeed = 2f;
    [SerializeField, Min(0f)] private float floatingHeight = 1f;
    [SerializeField, Min(0.01f)] private float floatingDuration = 1f;

    [Header("Visual Facing")]
    [SerializeField] private Transform facingPivot;
    [SerializeField, Min(1f)] private float turnSpeed = 360f;
    [SerializeField] private float initialYaw = 90f;

    private const float HorizontalFacingDeadZone = 0.08f;

    private enum EnemyState { Idle, Chasing, Returning }

    private Rigidbody body;
    private HealthScript health;
    private Transform player;
    private Vector3 origin;
    private EnemyState state;
    private float idleTime;
    private float visualYaw;
    private float targetYaw;

    public event Action<FlyingEnemy> Died;
    public event Action<FlyingEnemy> ReturnedToPool;

    private void Awake()
    {
        CacheComponents();
    }

    private void CacheComponents()
    {
        body = GetComponent<Rigidbody>();
        health = GetComponent<HealthScript>();
    }

    public bool PrepareSpawn(Vector3 position, Transform target)
    {
        if (gameObject.activeSelf || !data || !target)
            return false;

        CacheComponents();
        if (!body || !health)
            return false;

        ResetSpawn(position, target);
        return true;
    }

    private void ResetSpawn(Vector3 position, Transform target)
    {
        if (target)
            position.z = target.position.z;

        origin = position;
        transform.position = position;
        player = target;
        state = EnemyState.Idle;
        idleTime = 0f;
        health.ResetHealth(data.health);
        ResetFacing();
    }

    private void OnEnable()
    {
        if (!data || !body || !health)
            return;

        if (!player)
            ResetSpawn(transform.position, GameObject.FindGameObjectWithTag("Player")?.transform);
        health.Died += HandleDeath;
    }

    private void OnDisable()
    {
        if (health)
            health.Died -= HandleDeath;

        player = null;
        state = EnemyState.Idle;
        idleTime = 0f;
        ResetFacing();
        ReturnedToPool?.Invoke(this);
    }

    private void FixedUpdate()
    {
        if (!data || !body || !health)
            return;

        Vector3 position = body.position;
        Vector3 target = player ? player.position : origin;
        target.z = origin.z;

        float range = state == EnemyState.Chasing ? Mathf.Max(detectionRange, loseRange) : detectionRange;
        if (player && (target - position).sqrMagnitude <= range * range)
        {
            state = EnemyState.Chasing;
            body.MovePosition(Vector3.MoveTowards(position, target, moveSpeed * Time.fixedDeltaTime));
            return;
        }

        if (state != EnemyState.Idle)
        {
            state = EnemyState.Returning;
            Vector3 nextPosition = Vector3.MoveTowards(position, origin, moveSpeed * Time.fixedDeltaTime);
            body.MovePosition(nextPosition);
            if (nextPosition == origin)
            {
                state = EnemyState.Idle;
                idleTime = 0f;
            }
            return;
        }

        idleTime = Mathf.Repeat(idleTime + Time.fixedDeltaTime, floatingDuration * 2f);
        float height = floatingHeight * (1f - Mathf.Cos(Mathf.PI * idleTime / floatingDuration)) * 0.5f;
        body.MovePosition(origin + Vector3.up * height);
    }

    private void LateUpdate()
    {
        if (!facingPivot)
            return;

        switch (state)
        {
            case EnemyState.Idle:
                targetYaw = initialYaw;
                break;
            case EnemyState.Chasing:
                if (player && player.gameObject.activeInHierarchy)
                    FaceHorizontally(player.position.x);
                break;
            case EnemyState.Returning:
                FaceHorizontally(origin.x);
                break;
        }

        visualYaw = Mathf.MoveTowardsAngle(visualYaw, targetYaw, turnSpeed * Time.deltaTime);
        facingPivot.rotation = Quaternion.Euler(0f, visualYaw, 0f);
    }

    private void FaceHorizontally(float targetX)
    {
        // The model's nose is local +Z. In the XY play plane only X determines the yaw.
        float deltaX = targetX - transform.position.x;
        if (Mathf.Abs(deltaX) > HorizontalFacingDeadZone)
            targetYaw = deltaX > 0f ? 90f : -90f;
    }

    private void ResetFacing()
    {
        visualYaw = initialYaw;
        targetYaw = initialYaw;
        if (facingPivot)
            facingPivot.rotation = Quaternion.Euler(0f, initialYaw, 0f);
    }

    private void OnTriggerEnter(Collider other) => TryDamageContact(other);

    private void OnTriggerStay(Collider other) => TryDamageContact(other);

    private void TryDamageContact(Collider other)
    {
        if (isActiveAndEnabled && data && health && !health.IsDead)
        {
            var target = other.GetComponentInParent<CollisionManager>();
            if (target)
                target.TryTakeDamage(data.damage);
        }
    }

    public void TakeProjectileDamage(int damage)
    {
        if (isActiveAndEnabled && data && health)
            health.ReduceHealth(damage);
    }

    private void HandleDeath()
    {
        Died?.Invoke(this);
        gameObject.SetActive(false);
    }
}
