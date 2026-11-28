using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Serializable]
    public class SpawnGroup
    {
        public ObjectPool enemyPool;
        public Transform spawnPoint;
        public float startX;
        [Min(1)] public int enemyCount = 3;
        [Min(0.02f)] public float spawnInterval = 2f;
        public Vector2 spawnSpacing;

        [Header("Combat Area")]
        public bool useCombatArea;
        [InspectorName("Spawn Area")]
        [Tooltip("XY spawn rectangle in world units, offset from the spawn point. It also defines the sides and top of the combat area.")]
        public Rect combatArea = new(-6f, -6f, 18f, 12f);
        [Tooltip("Activate on crossing the area's X range at any height. Spawns still use the XY rectangle.")]
        public bool activateAcrossHeight;
        [Tooltip("Floor of this arena. Allows pursuit below the spawn area while keeping the drone above the floor.")]
        public Collider pursuitFloor;
        [Min(0f)] public float minimumPlayerDistance = 4f;
        public LayerMask spawnBlockingLayers = ~0;
        [Range(1, 64)] public int spawnAttempts = 12;
        [Min(0.02f)] public float spawnRetryInterval = 0.25f;

        [SerializeField, Tooltip("Unique and stable within the level for checkpoint restoration.")]
        private string saveId;
        public string SaveId => saveId;

        public Rect WorldSpawnArea
        {
            get
            {
                var offset = spawnPoint ? (Vector2)spawnPoint.position : Vector2.zero;
                return new Rect(offset + combatArea.position, combatArea.size);
            }
        }

        internal bool HasPursuitFloor => pursuitFloor && pursuitFloor.enabled && pursuitFloor.gameObject.activeInHierarchy;

        public Rect WorldCombatArea
        {
            get
            {
                Rect area = WorldSpawnArea;
                if (HasPursuitFloor)
                    area.yMin = Mathf.Min(area.yMax, pursuitFloor.bounds.max.y);
                return area;
            }
        }

        public int PlannedCount { get; internal set; }
        public int SpawnedCount { get; internal set; }
        public int DestroyedCount { get; internal set; }
        public int RemainingCount => PlannedCount - DestroyedCount;
        public bool HasStarted { get; internal set; }
        public bool IsCompleted { get; internal set; }
        internal int ActiveCount { get; set; }
        internal float NextSpawnTime { get; set; }

        internal void RestoreProgress(bool started, int destroyed)
        {
            DestroyedCount = Mathf.Clamp(destroyed, 0, PlannedCount);
            SpawnedCount = DestroyedCount;
            HasStarted = started || DestroyedCount > 0;
            IsCompleted = DestroyedCount == PlannedCount;
        }

        internal bool ShouldStart(Vector3 position)
        {
            if (!useCombatArea)
                return position.x >= startX;
            if (!spawnPoint)
                return false;

            Rect area = WorldSpawnArea;
            return activateAcrossHeight
                ? position.x >= area.xMin && position.x < area.xMax
                : area.Contains(position);
        }
    }

    private const float FloorClearance = 0.08f;
    [SerializeField] private List<SpawnGroup> spawnGroups = new();

    private readonly Dictionary<FlyingEnemy, SpawnGroup> activeEnemies = new();
    private readonly Collider[] spawnOverlaps = new Collider[16];
    private Transform player;
    private LevelFlow levelFlow;

    public IReadOnlyList<SpawnGroup> Groups => spawnGroups;
    public event Action<SpawnGroup> WaveCompleted;
    public event Action<SpawnGroup> WaveRestored;
    public event Action DroneDestroyed;

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (player)
            levelFlow = player.GetComponent<LevelFlow>();

        foreach (var group in spawnGroups)
            group.PlannedCount = Mathf.Max(0, group.enemyCount);
    }

    internal void RestoreWave(SpawnGroup group, bool started, int destroyed)
    {
        group.RestoreProgress(started, destroyed);
        WaveRestored?.Invoke(group);
    }

    private void Update()
    {
        if (!player || (levelFlow && (levelFlow.IsPaused || levelFlow.CurrentState != LevelFlow.State.Active)))
            return;

        foreach (var group in spawnGroups)
        {
            if (!group.HasStarted)
                group.HasStarted = group.ShouldStart(player.position);

            if (!group.HasStarted || group.IsCompleted || Time.time < group.NextSpawnTime ||
                group.ActiveCount + group.DestroyedCount >= group.PlannedCount)
                continue;

            bool spawned = TrySpawnEnemy(group);
            float delay = spawned ? group.spawnInterval : group.spawnRetryInterval;
            group.NextSpawnTime = Time.time + Mathf.Max(0.02f, delay);
        }
    }

    private bool TrySpawnEnemy(SpawnGroup group)
    {
        if (!group.enemyPool || !group.spawnPoint)
            return false;

        if (group.useCombatArea)
            Physics.SyncTransforms();

        Rect? combatArea = group.useCombatArea ? group.WorldCombatArea : null;
        var spawned = group.enemyPool.GetObjectFromPool(candidate =>
            candidate.TryGetComponent(out FlyingEnemy enemy) &&
            TryGetSpawnPosition(group, candidate, combatArea, out var position, out var movementArea) &&
            enemy.PrepareSpawn(position, player, movementArea, combatArea));

        if (!spawned || !spawned.activeInHierarchy)
            return false;

        var drone = spawned.GetComponent<FlyingEnemy>();
        activeEnemies.Add(drone, group);
        group.ActiveCount++;
        group.SpawnedCount++;
        drone.Died += OnEnemyDied;
        drone.ReturnedToPool += OnEnemyReturned;
        return true;
    }

    private bool TryGetSpawnPosition(SpawnGroup group, GameObject candidate, Rect? combatArea,
        out Vector3 position, out Rect? movementArea)
    {
        movementArea = null;
        if (combatArea is not Rect arena)
        {
            int slot = group.SpawnedCount % group.PlannedCount;
            position = group.spawnPoint.position + (Vector3)(group.spawnSpacing * slot);
            return true;
        }

        position = default;
        if (!candidate.TryGetComponent(out BoxCollider hitbox))
            return false;

        // The visual pivot rotates independently of the spawn footprint.
        var rotation = hitbox.transform.rotation;
        Vector3 scale = hitbox.transform.lossyScale;
        var half = Vector3.Scale(hitbox.size * 0.5f, new Vector3(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z)));
        Vector3 offset = hitbox.transform.TransformPoint(hitbox.center) - candidate.transform.position;
        Vector3 axisX = rotation * Vector3.right * half.x;
        Vector3 axisY = rotation * Vector3.up * half.y;
        Vector3 axisZ = rotation * Vector3.forward * half.z;
        float extentX = Mathf.Abs(axisX.x) + Mathf.Abs(axisY.x) + Mathf.Abs(axisZ.x);
        float extentY = Mathf.Abs(axisX.y) + Mathf.Abs(axisY.y) + Mathf.Abs(axisZ.y);
        Rect area = group.WorldSpawnArea;
        float minX = area.xMin + extentX - offset.x;
        float maxX = area.xMax - extentX - offset.x;
        float minY = area.yMin + extentY - offset.y;
        float maxY = area.yMax - extentY - offset.y;
        if (maxX < minX || maxY < minY)
            return false;

        // Spawning stays in the original rectangle while pursuit can reach the arena floor.
        float clearance = group.HasPursuitFloor ? FloorClearance : 0f;
        float pursuitMinY = Mathf.Min(maxY, arena.yMin + clearance + extentY - offset.y);
        movementArea = Rect.MinMaxRect(minX, pursuitMinY, maxX, maxY);
        int attempts = Mathf.Clamp(group.spawnAttempts, 1, 64);
        float minimumDistanceSquared = group.minimumPlayerDistance * group.minimumPlayerDistance;
        Vector3 playerPosition = player.position;
        for (int i = 0; i < attempts; i++)
        {
            var sample = new Vector3(UnityEngine.Random.Range(minX, maxX), UnityEngine.Random.Range(minY, maxY), playerPosition.z);
            if (((Vector2)(sample - playerPosition)).sqrMagnitude < minimumDistanceSquared)
                continue;
            if (IsSpawnBlocked(sample + offset, half, rotation, group.spawnBlockingLayers))
                continue;

            position = sample;
            return true;
        }

        return false;
    }

    private bool IsSpawnBlocked(Vector3 center, Vector3 half, Quaternion rotation, LayerMask blockingLayers)
    {
        int count = Physics.OverlapBoxNonAlloc(center, half, spawnOverlaps, rotation, Physics.AllLayers, QueryTriggerInteraction.Collide);
        var overlaps = spawnOverlaps;
        if (count == spawnOverlaps.Length)
        {
            overlaps = Physics.OverlapBox(center, half, rotation, Physics.AllLayers, QueryTriggerInteraction.Collide);
            count = overlaps.Length;
        }

        for (int i = 0; i < count; i++)
        {
            Collider other = overlaps[i];
            if ((!other.isTrigger && (blockingLayers.value & (1 << other.gameObject.layer)) != 0) ||
                other.GetComponentInParent<FlyingEnemy>())
                return true;
        }

        return false;
    }

    private void OnDrawGizmosSelected()
    {
        foreach (var group in spawnGroups)
        {
            if (!group.useCombatArea || !group.spawnPoint)
                continue;

            Rect spawnArea = group.WorldSpawnArea;
            Rect combatArea = group.WorldCombatArea;
            float depth = group.spawnPoint.position.z;
            if (spawnArea != combatArea)
                DrawArenaGizmo(spawnArea, depth, Color.cyan, "Aparición");
            DrawArenaGizmo(combatArea, depth, Color.yellow,
                spawnArea == combatArea ? "Combate y aparición" : "Combate");
        }
    }

    private static void DrawArenaGizmo(Rect area, float depth, Color color, string label)
    {
        Gizmos.color = color;
        Gizmos.DrawWireCube(new Vector3(area.center.x, area.center.y, depth),
            new Vector3(area.width, area.height, 0.08f));
#if UNITY_EDITOR
        UnityEditor.Handles.Label(new Vector3(area.xMin + 0.25f, area.yMin + 0.25f, depth), label);
#endif
    }

    private void OnEnemyDied(FlyingEnemy enemy)
    {
        var group = Untrack(enemy);
        if (group == null)
            return;

        group.DestroyedCount++;
        bool completedNow = group.DestroyedCount == group.PlannedCount && !group.IsCompleted;
        if (completedNow)
            group.IsCompleted = true;
        DroneDestroyed?.Invoke();
        if (completedNow)
        {
            WaveCompleted?.Invoke(group);
        }
    }

    private void OnEnemyReturned(FlyingEnemy enemy)
    {
        Untrack(enemy);
    }

    private SpawnGroup Untrack(FlyingEnemy enemy)
    {
        if (!activeEnemies.Remove(enemy, out var group))
            return null;

        group.ActiveCount--;
        Unsubscribe(enemy);
        return group;
    }

    private void OnDestroy()
    {
        foreach (var enemy in activeEnemies.Keys)
            Unsubscribe(enemy);
    }

    private void Unsubscribe(FlyingEnemy enemy)
    {
        enemy.Died -= OnEnemyDied;
        enemy.ReturnedToPool -= OnEnemyReturned;
    }
}
