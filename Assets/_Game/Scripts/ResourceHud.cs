using System.Collections;
using System.Globalization;
using System.Linq;
using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class ResourceHud : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private RectTransform healthFill;
    [SerializeField] private TMP_Text healthValue;
    [SerializeField] private RectTransform fuelFill;
    [SerializeField] private TMP_Text fuelValue;
    [SerializeField] private RectTransform ammoFill;
    [SerializeField] private TMP_Text ammoValue;
    [SerializeField] private TMP_Text reserveValue;
    [SerializeField] private TMP_Text scoreValue;
    [SerializeField] private GameObject checkpointNotice;
    [SerializeField] private GameObject shieldNotice;
    [SerializeField] private RectTransform shieldFill;
    [SerializeField] private TMP_Text shieldValue;
    [SerializeField] private GameObject combatNotice;
    [SerializeField] private TMP_Text combatObjective;

    private static readonly CultureInfo DisplayCulture = CultureInfo.GetCultureInfo("es-ES");
    private HealthScript health;
    private PlayerFuel fuel;
    private PlayerShooting shooting;
    private ScoreManager scoreboard;
    private LevelFlow flow;
    private PlayerShield shield;
    private SecurityDoor[] doors;
    private Coroutine noticeRoutine;
    private int displayedShieldTenths;
    private (bool started, bool unlocked, int remaining)? displayedObjective;

    private void Awake()
    {
        if (!player)
            player = GameObject.FindGameObjectWithTag("Player")?.GetComponent<PlayerController>();

        if (!player)
            return;

        health = player.GetComponent<HealthScript>();
        fuel = player.GetComponent<PlayerFuel>();
        shooting = player.GetComponent<PlayerShooting>();
        scoreboard = player.GetComponent<ScoreManager>();
        flow = player.GetComponent<LevelFlow>();
        shield = player.GetComponent<PlayerShield>();
        doors = gameObject.scene.GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<SecurityDoor>(true))
            .OrderBy(door => door.transform.position.x)
            .ToArray();
    }

    private void OnEnable()
    {
        if (health)
            health.HealthChanged += ShowHealth;
        if (fuel)
            fuel.FuelChanged += ShowFuel;
        if (shooting)
            shooting.AmmoChanged += ShowAmmo;
        if (scoreboard)
        {
            scoreboard.ScoreChanged += ShowScore;
            scoreboard.CheckpointReached += ShowCheckpoint;
        }

        Refresh();
    }

    // Some resource components initialize silently in Awake, which may run after this HUD's OnEnable.
    private void Start() => Refresh();

    private void LateUpdate()
    {
        ShowShield();
        ShowCombatObjective();
    }

    private void OnDisable()
    {
        if (health)
            health.HealthChanged -= ShowHealth;
        if (fuel)
            fuel.FuelChanged -= ShowFuel;
        if (shooting)
            shooting.AmmoChanged -= ShowAmmo;
        if (scoreboard)
        {
            scoreboard.ScoreChanged -= ShowScore;
            scoreboard.CheckpointReached -= ShowCheckpoint;
        }
        if (noticeRoutine != null)
        {
            StopCoroutine(noticeRoutine);
            noticeRoutine = null;
        }
        if (checkpointNotice)
            checkpointNotice.SetActive(false);
    }

    private void Refresh()
    {
        if (health)
            ShowHealth(health.CurrentHealth, health.MaxHealth);
        if (fuel)
            ShowFuel(fuel.CurrentFuel, fuel.MaxFuel);
        if (shooting)
            ShowAmmo(shooting.CurrentAmmo, shooting.MagazineCapacity, shooting.ReserveAmmo);
        if (scoreboard)
            ShowScore(scoreboard.CurrentScore);
    }

    private void ShowShield()
    {
        if (!shieldNotice)
            return;

        float remaining = shield ? shield.RemainingTime : 0f;
        shieldNotice.SetActive(remaining > 0f);
        if (remaining <= 0f)
            return;

        SetFill(shieldFill, remaining, shield.Duration);
        int tenths = Mathf.CeilToInt(remaining * 10f);
        if (shieldValue && tenths != displayedShieldTenths)
        {
            displayedShieldTenths = tenths;
            shieldValue.text = (tenths / 10f).ToString("0.0", DisplayCulture) + " s";
        }
    }

    private void ShowCombatObjective()
    {
        if (!combatNotice || !combatObjective)
            return;

        if (flow && flow.CurrentState == LevelFlow.State.Active)
        {
            float playerX = player.transform.position.x;
            foreach (var door in doors)
            {
                if (!door || !door.isActiveAndEnabled || door.Wave == null ||
                    (door.IsPassable && playerX > door.transform.position.x))
                    continue;

                var state = (door.Wave.HasStarted, door.IsUnlocked, door.Wave.RemainingCount);
                if (displayedObjective != state)
                {
                    displayedObjective = state;
                    combatObjective.text = door.IsUnlocked ? "Puerta desbloqueada"
                        : door.Wave.HasStarted ? $"Destruye los drones: {door.Wave.RemainingCount} restantes"
                        : "Entra en la zona de combate";
                }
                combatNotice.SetActive(true);
                return;
            }
        }

        combatNotice.SetActive(false);
    }

    private void ShowScore(long score)
    {
        if (scoreValue)
            scoreValue.text = $"PTS {score.ToString(DisplayCulture)}";
    }

    private void ShowCheckpoint(Checkpoint checkpoint)
    {
        if (!checkpointNotice)
            return;

        if (noticeRoutine != null)
            StopCoroutine(noticeRoutine);
        checkpointNotice.SetActive(true);
        noticeRoutine = StartCoroutine(HideCheckpointNotice());
    }

    private IEnumerator HideCheckpointNotice()
    {
        yield return new WaitForSecondsRealtime(2.5f);
        checkpointNotice.SetActive(false);
        noticeRoutine = null;
    }

    private void ShowHealth(float current, float maximum) => ShowResource(healthFill, healthValue, current, maximum);

    private void ShowFuel(float current, float maximum) => ShowResource(fuelFill, fuelValue, current, maximum);

    private void ShowAmmo(int current, int capacity, int reserve)
    {
        SetFill(ammoFill, current, capacity);
        if (ammoValue)
            ammoValue.text = $"{current}/{capacity}";
        if (reserveValue)
            reserveValue.text = reserve.ToString(DisplayCulture);
    }

    private static void ShowResource(RectTransform fill, TMP_Text value, float current, float maximum)
    {
        SetFill(fill, current, maximum);
        if (value)
            value.text = $"{current.ToString("0.#", DisplayCulture)}/{maximum.ToString("0.#", DisplayCulture)}";
    }

    private static void SetFill(RectTransform fill, float current, float maximum)
    {
        if (fill)
            fill.anchorMax = new Vector2(Mathf.Clamp01(current / maximum), 1f);
    }
}
