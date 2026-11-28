using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class GameAudio : MonoBehaviour
{
    internal enum Cue { Shot, Damage, Pickup, Checkpoint, Shield, Door }

    private const float DamageGain = 1.25f;

    [SerializeField] private AudioMixer mixer;
    [SerializeField] private AudioSource music;
    [SerializeField] private AudioSource gameplay;
    [SerializeField] private AudioSource interfaceSound;
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip levelMusic;
    [SerializeField] private AudioClip click;
    [SerializeField] private AudioClip[] gameplayClips;

    private static GameAudio instance;
    private AudioSource playerSound;
    private bool started;
    private bool gameplayPaused;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (!instance)
        {
            var prefab = Resources.Load<GameObject>("Audio/GameAudio");
            if (prefab)
                Instantiate(prefab);
        }
    }

    private void Awake()
    {
        instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        started = true;
        ConfigureScene(SceneManager.GetActiveScene());
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (instance == this)
            instance = null;
    }

    internal static void ApplyVolumes()
    {
        if (!instance)
            return;

        VolumeSettings.Apply(instance.mixer);
        bool masterMuted = VolumeSettings.Read(0) == 0;
        bool effectsMuted = masterMuted || VolumeSettings.Read(2) == 0;
        instance.music.mute = masterMuted || VolumeSettings.Read(1) == 0;
        instance.gameplay.mute = effectsMuted;
        instance.interfaceSound.mute = effectsMuted;
        if (instance.playerSound)
            instance.playerSound.mute = effectsMuted;
    }

    internal static void PlayGameplay(Cue cue)
    {
        if (!instance || instance.gameplayPaused)
            return;

        AudioClip clip = instance.gameplayClips[(int)cue];
        if (clip)
            instance.gameplay.PlayOneShot(clip, cue == Cue.Damage ? DamageGain : 1f);
    }

    internal static void SetGameplayPaused(bool paused)
    {
        if (!instance)
            return;

        instance.gameplayPaused = paused;
        if (paused)
            instance.gameplay.Pause();
        else
            instance.gameplay.UnPause();
    }

    internal static void StopGameplay()
    {
        if (!instance)
            return;

        instance.gameplay.Stop();
        instance.gameplayPaused = false;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (started && mode == LoadSceneMode.Single)
            ConfigureScene(scene);
    }

    private void ConfigureScene(Scene scene)
    {
        StopGameplay();
        playerSound = null;
        foreach (var root in scene.GetRootGameObjects())
        {
            var player = root.GetComponentInChildren<PlayerController>();
            if (player)
                playerSound = player.GetComponent<AudioSource>();

            foreach (var button in root.GetComponentsInChildren<Button>(true))
                button.onClick.AddListener(PlayClick);
            foreach (var toggle in root.GetComponentsInChildren<Toggle>(true))
                toggle.onValueChanged.AddListener(OnToggle);
        }

        ApplyVolumes();
        UpdateMusic(scene);
    }

    private void UpdateMusic(Scene scene)
    {
        AudioClip track = scene.path == GameScenes.MainMenu ? menuMusic : levelMusic;
        if (music.clip == track)
            return;

        music.clip = track;
        if (track)
            music.Play();
        else
            music.Stop();
    }

    private void OnToggle(bool _) => PlayClick();

    private void PlayClick()
    {
        if (click)
            interfaceSound.PlayOneShot(click);
    }
}
