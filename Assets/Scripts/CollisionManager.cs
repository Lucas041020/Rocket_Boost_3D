using System;
using UnityEngine;

[RequireComponent(typeof(HealthScript), typeof(LevelFlow), typeof(AudioSource))]
public class CollisionManager : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioClip explosionAudioClip;
    [SerializeField] private AudioClip landingAudioClip;

    [Header("Particle Systems")]
    [SerializeField] private ParticleSystem explosionParticleSystem;
    [SerializeField] private ParticleSystem landingParticleSystem;

    [Header("Obstacle Damage")]
    [SerializeField, Min(1)] private int obstacleDamage = 25;
    [SerializeField, Min(0.02f)] private float damageCooldown = 0.75f;

    private HealthScript health;
    private LevelFlow levelFlow;
    private PlayerShield shield;
    private AudioSource audioSource;
    private float nextDamageTime;

    public event Action<float> DamageReceived;

    private void Awake()
    {
        health = GetComponent<HealthScript>();
        levelFlow = GetComponent<LevelFlow>();
        shield = GetComponent<PlayerShield>();
        audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        levelFlow.StateChanged += PlayEndEffects;
    }

    private void OnDisable()
    {
        levelFlow.StateChanged -= PlayEndEffects;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!isActiveAndEnabled || levelFlow.CurrentState != LevelFlow.State.Active)
            return;

        GameObject other = collision.gameObject;
        if (other.CompareTag("LandingPad"))
        {
            levelFlow.TryWin();
        }
        else if (other.CompareTag("Explosion"))
        {
            TryTakeDamage(obstacleDamage);
        }
    }

    public bool TryTakeDamage(int damage)
    {
        if (damage <= 0 || !isActiveAndEnabled || levelFlow.CurrentState != LevelFlow.State.Active ||
            (shield && shield.IsActive) || Time.time < nextDamageTime)
            return false;

        nextDamageTime = Time.time + damageCooldown;
        float previousHealth = health.CurrentHealth;
        health.ReduceHealth(damage);
        if (health.CurrentHealth >= previousHealth)
            return false;

        GameAudio.PlayGameplay(GameAudio.Cue.Damage);
        DamageReceived?.Invoke(damageCooldown);
        return true;
    }

    private void PlayEndEffects(LevelFlow.State state)
    {
        GameAudio.StopGameplay();
        bool victory = state == LevelFlow.State.Victory;
        AudioClip clip = victory ? landingAudioClip : explosionAudioClip;
        ParticleSystem particles = victory ? landingParticleSystem : explosionParticleSystem;

        if (clip)
            audioSource.PlayOneShot(clip);
        if (particles)
            particles.Play();
    }
}
