using System;
using UnityEngine;

[DisallowMultipleComponent]
public class FlyingEnemy : MonoBehaviour
{
    [SerializeField] private EnemyData data;

    [Header("Detection Settings (drones without a combat area)")]
    [SerializeField, Min(0f)] private float detectionRange = 12f;
    [SerializeField, Min(0f)] private float loseRange = 16f;

    [Header("Movement Settings")]
    [SerializeField, Min(0.01f)] private float moveSpeed = 2f;
    [SerializeField, Min(0f)] private float floatingHeight = 1f;
    [SerializeField, Min(0.01f)] private float floatingDuration = 1f;

    [Header("Visual Facing")]
    [SerializeField] private Transform facingPivot;
    [SerializeField, Min(1f)] private float turnSpeed = 360f;
    [SerializeField] private float initialYaw = 90f;

    private const float HorizontalFacingDeadZone = 0.08f;
    private const float ArenaReentryMargin = 0.25f;

    private enum EnemyState { Idle, Chasing, Returning }

    private Rigidbody body;
    private HealthScript health;
    private Transform player;
    private Rigidbody playerBody;
    private Vector3 playerCenterOffset;
    private Vector3 origin;
    private Rect? movementArea;
    private Rect? combatArea;
    private bool waitingForReentry;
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

    public bool PrepareSpawn(Vector3 position, Transform target, Rect? movementBounds = null, Rect? combatBounds = null)
    {
        if (gameObject.activeSelf || !data || !target)
            return false;

        CacheComponents();
        if (!body || !health)
            return false;

        movementArea = movementBounds;
        combatArea = combatBounds;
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
        playerBody = target ? target.GetComponent<Rigidbody>() : null;
        var targetHull = target ? target.GetComponent<BoxCollider>() : null;
        playerCenterOffset = targetHull ? Vector3.Scale(targetHull.center, target.lossyScale) : Vector3.zero;
        waitingForReentry = false;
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
        playerBody = null;
        playerCenterOffset = Vector3.zero;
        movementArea = null;
        combatArea = null;
        waitingForReentry = false;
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
        if (playerBody)
            target = playerBody.position;
        target.z = origin.z;

        if (player && CanChasePlayer(position, target))
        {
            state = EnemyState.Chasing;
            if (movementArea is Rect area)
            {
                target.x = Mathf.Clamp(target.x, area.xMin, area.xMax);
                target.y = Mathf.Clamp(target.y, area.yMin, area.yMax);
            }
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
        var idlePosition = origin + Vector3.up * height;
        if (movementArea is Rect bounds)
            idlePosition.y = Mathf.Min(idlePosition.y, bounds.yMax);
        body.MovePosition(idlePosition);
    }

    private bool CanChasePlayer(Vector3 dronePosition, Vector3 playerPosition)
    {
        if (combatArea is not Rect area)
        {
            float range = state == EnemyState.Chasing ? Mathf.Max(detectionRange, loseRange) : detectionRange;
            return (playerPosition - dronePosition).sqrMagnitude <= range * range;
        }

        Quaternion rotation = playerBody ? playerBody.rotation : player.rotation;
        Vector2 target = playerPosition + rotation * playerCenterOffset;
        if (!area.Contains(target))
        {
            waitingForReentry = true;
            return false;
        }

        if (waitingForReentry)
        {
            // Release immediately on exit, but require a small step inside to re-engage.
            float marginX = Mathf.Min(ArenaReentryMargin, area.width * 0.25f);
            float marginY = Mathf.Min(ArenaReentryMargin, area.height * 0.25f);
            waitingForReentry = target.x < area.xMin + marginX || target.x > area.xMax - marginX ||
                target.y < area.yMin + marginY || target.y > area.yMax - marginY;
        }

        return !waitingForReentry;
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
