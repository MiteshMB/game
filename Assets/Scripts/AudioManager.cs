using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Hardware Routing AudioSources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Theme Music Tracks")]
    public AudioClip menuMusicClip;       
    public AudioClip gameplayMusicClip;   
    public AudioClip gameOverMusicClip;   

    [Header("Interaction SFX Clips")]
    public AudioClip coinPickupSFX;
    public AudioClip obstacleCrashSFX;
    public AudioClip voidFallSFX;
    public AudioClip buttonHoverSFX; 
    public AudioClip buttonClickSFX; 

    [Range(0f, 1f)] public float musicVolume = 0.5f;
    [Range(0f, 1f)] public float sfxVolume = 0.8f;

    private float lastClickTime = 0f;
    private float clickCooldownWindow = 0.15f; 

    void Awake()
    {
        if (instance != null) 
        { 
            Destroy(gameObject); 
            return; 
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
        sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 0.8f);
    }

    void Start()
    {
        UpdateSceneMusic(SceneManager.GetActiveScene().name);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateSceneMusic(scene.name);
    }

    private void UpdateSceneMusic(string sceneName)
    {
        if (musicSource == null) return;

        AudioClip targetTrack = null;
        bool shouldLoop = true; 

        if (sceneName == "MainMenu")
        {
            targetTrack = menuMusicClip;
            shouldLoop = true;
        }
        else if (sceneName == "Gameplay")
        {
            targetTrack = gameplayMusicClip;
            shouldLoop = true;
        }
        else if (sceneName == "GameOver")
        {
            targetTrack = gameOverMusicClip;
            shouldLoop = false; 
        }

        if (targetTrack != null && musicSource.clip != targetTrack)
        {
            musicSource.Stop();
            musicSource.clip = targetTrack;
            musicSource.loop = shouldLoop; 
            musicSource.volume = musicVolume;
            musicSource.Play();
        }
        else if (targetTrack == null)
        {
            musicSource.Stop();
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip, sfxVolume);
        }
    }

    public void PlayButtonClick()
    {
        if (buttonClickSFX != null)
        {
            lastClickTime = Time.time; 
            PlaySFX(buttonClickSFX);
        }
    }

    public void PlayButtonHover()
    {
        if (Time.time - lastClickTime < clickCooldownWindow) return;

        if (buttonHoverSFX != null)
        {
            PlaySFX(buttonHoverSFX);
        }
    }

    // 🚨 UNIQUE SIGNATURE FOR MUSIC SLIDER
    public void SetMusicVolume(float volumeInput)
    {
        musicVolume = volumeInput;
        if (musicSource != null) musicSource.volume = volumeInput;
        PlayerPrefs.SetFloat("MusicVolume", volumeInput); 
    }

    // 🚨 UNIQUE SIGNATURE FOR SFX SLIDER
    public void SetSFXVolume(float volumeInput)
    {
        sfxVolume = volumeInput;
        if (sfxSource != null) sfxSource.volume = volumeInput; 
        PlayerPrefs.SetFloat("SFXVolume", volumeInput); 
    }
}