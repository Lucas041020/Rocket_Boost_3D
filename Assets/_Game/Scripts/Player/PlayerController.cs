using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerFuel))]
public class PlayerController : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputAction thrust;
    [SerializeField] private InputAction rotation;
    [SerializeField] private InputAction shoot;
    [SerializeField] private InputAction reload;


    [Header("Particle System")]
    [SerializeField] private ParticleSystem thrustParticleSystem;
    [SerializeField] private ParticleSystem leftThrustParticleSystem;
    [SerializeField] private ParticleSystem rightThrustParticleSystem;
    
    [Header("Movement Settings")]
    [SerializeField] private float moveForce = 10f;
    [SerializeField] private float rotationForce = 2.5f;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip thrustAudioClip;
    
    Rigidbody rb;
    AudioSource audioSource;
    PlayerShooting playerShooting;
    private PlayerFuel playerFuel;

    private void OnEnable()
    {
        thrust.Enable();
        rotation.Enable();
        shoot.Enable();
        reload.Enable();
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        playerShooting = GetComponent<PlayerShooting>();
        playerFuel = GetComponent<PlayerFuel>();
    }

    private void OnDisable()
    {
        thrust.Disable();
        rotation.Disable();
        shoot.Disable();
        reload.Disable();
        StopThrusting();
        StopRotation();
    }

    private void FixedUpdate()
    {
        ProcessThrust();
        ProcessRotation();
        ProcessShooting();
        ProcessReloading();
    }

    private void ProcessShooting()
    {
        if (shoot.IsPressed())playerShooting.Shoot();
    }

    private void ProcessReloading()
    {
        if(reload.IsPressed())playerShooting.Reload();
    }

    /// <summary>
    /// 
    /// </summary>
    private void ProcessRotation()
    {
        rb.freezeRotation = true; // Freezing rotation so we can manually rotate

        float rotationValue = rotation.ReadValue<float>();

        if (rotationValue < 0)
        {
            RotateRight();
        }
        else if (rotationValue > 0)
        {
            RotateLeft();
        }
        else
        {
            StopRotation();
        }
    }
    
    /// <summary>
    /// 
    /// </summary>
    private void StopRotation()
    {
        if (rightThrustParticleSystem)
            rightThrustParticleSystem.Stop();
        if (leftThrustParticleSystem)
            leftThrustParticleSystem.Stop();
    }

    /// <summary>
    /// 
    /// </summary>
    private void RotateLeft()
    {
        transform.Rotate(Vector3.back * rotationForce);
        if(!leftThrustParticleSystem.isPlaying)
        {
            rightThrustParticleSystem.Stop();
            leftThrustParticleSystem.Play();
        }
    }

    /// <summary>
    /// 
    /// </summary>
    private void RotateRight()
    {
        transform.Rotate(Vector3.forward * rotationForce);
        if(!rightThrustParticleSystem.isPlaying)
        {
            leftThrustParticleSystem.Stop();
            rightThrustParticleSystem.Play();
        }
            

    }

    /// <summary>
    /// 
    /// </summary>
    private void ProcessThrust()
    {
        float fraction = thrust.IsPressed() ? playerFuel.ConsumeForThrust(Time.fixedDeltaTime) : 0f;
        if (fraction > 0f)
            rb.AddRelativeForce(Vector3.up * (moveForce * fraction));

        if (fraction > 0f && playerFuel.CurrentFuel > 0f)
            StartThrustEffects();
        else
            StopThrusting();
    }

    /// <summary>
    /// 
    /// </summary>
    private void StopThrusting()
    {
        if (thrustParticleSystem)
            thrustParticleSystem.Stop();
        if (audioSource)
            audioSource.Stop();
    }

    /// <summary>
    /// 
    /// </summary>
    private void StartThrustEffects()
    {
        if (!thrustParticleSystem.isPlaying)
        {
            thrustParticleSystem.Play();
        }

        if (!audioSource.isPlaying)
        {
            audioSource.PlayOneShot(thrustAudioClip);
        }
    }
}
