using System.Collections;
using UnityEngine;

public class CollisionManager : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioClip explosionAudioClip;
    [SerializeField] private AudioClip landingAudioClip;

    [Header("Particle Systems")]
    [SerializeField] private ParticleSystem explosionParticleSystem;
    [SerializeField] private ParticleSystem landingParticleSystem;

    AudioSource audioSource;

    bool isControllable = true;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if(!isControllable) return;
        switch (collision.gameObject.tag)
        {
            case "LaunchPad":
                Debug.Log("LaunchPad");
                break;
            case "LandingPad":
                ManageCollision(landingAudioClip);
                break;
            case "Explosion":
                ManageCollision(explosionAudioClip);
                break;
            default:
                break;
        }
        
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="audioClip"></param>
    private void ManageCollision(AudioClip audioClip)
    {
        isControllable = false;
        audioSource.Stop();
        audioSource.PlayOneShot(audioClip);
        GetComponent<PlayerMovement>().enabled = false;
    }
}
