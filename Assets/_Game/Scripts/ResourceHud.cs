using System.Collections;
using System.Globalization;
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

    private static readonly CultureInfo DisplayCulture = CultureInfo.GetCultureInfo("es-ES");
    private HealthScript health;
    private PlayerFuel fuel;
    private PlayerShooting shooting;
    private ScoreManager scoreboard;
    private Coroutine noticeRoutine;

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
