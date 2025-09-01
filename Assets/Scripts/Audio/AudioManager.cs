using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Manages all audio in the game including sound effects, music, and ambient sounds.
/// Provides audio pooling, volume control, and dynamic audio effects.
/// </summary>
public class AudioManager : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource ambientSource;
    [SerializeField] private AudioSource uiSource;
    
    [Header("Music Tracks")]
    [SerializeField] private AudioClip mainMenuMusic;
    [SerializeField] private AudioClip gameMusic;
    [SerializeField] private AudioClip gameOverMusic;
    [SerializeField] private AudioClip victoryMusic;
    
    [Header("Sound Effects")]
    [SerializeField] private AudioClip objectPlacementSound;
    [SerializeField] private AudioClip objectRemovalSound;
    [SerializeField] private AudioClip comboSound;
    [SerializeField] private AudioClip levelUpSound;
    [SerializeField] private AudioClip achievementSound;
    [SerializeField] private AudioClip buttonClickSound;
    [SerializeField] private AudioClip errorSound;
    [SerializeField] private AudioClip successSound;
    
    [Header("UI Sounds")]
    [SerializeField] private AudioClip menuHoverSound;
    [SerializeField] private AudioClip menuSelectSound;
    [SerializeField] private AudioClip notificationSound;
    [SerializeField] private AudioClip countdownSound;
    [SerializeField] private AudioClip timeWarningSound;
    
    [Header("Game Mode Sounds")]
    [SerializeField] private AudioClip timeAttackStartSound;
    [SerializeField] private AudioClip precisionModeSound;
    [SerializeField] private AudioClip comboModeSound;
    [SerializeField] private AudioClip survivalModeSound;
    
    [Header("Audio Settings")]
    [SerializeField] private float masterVolume = 1f;
    [SerializeField] private float musicVolume = 0.7f;
    [SerializeField] private float sfxVolume = 1f;
    [SerializeField] private float ambientVolume = 0.5f;
    [SerializeField] private float uiVolume = 0.8f;
    
    [Header("Audio Pooling")]
    [SerializeField] private int audioPoolSize = 10;
    [SerializeField] private GameObject audioSourcePrefab;
    
    [Header("Dynamic Audio")]
    [SerializeField] private bool enableDynamicMusic = true;
    [SerializeField] private float musicTransitionTime = 2f;
    [SerializeField] private bool enableAudioEffects = true;
    
    // Private variables
    private List<AudioSource> audioPool = new List<AudioSource>();
    private Dictionary<string, AudioClip> soundEffects = new Dictionary<string, AudioClip>();
    private Dictionary<string, AudioClip> musicTracks = new Dictionary<string, AudioClip>();
    private Coroutine musicTransitionCoroutine;
    private bool isMuted = false;
    private float savedMasterVolume = 1f;
    
    // Audio categories
    public enum AudioCategory
    {
        Music,
        SFX,
        Ambient,
        UI
    }
    
    // Singleton instance
    public static AudioManager Instance { get; private set; }
    
    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeAudioManager();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        SetupAudioSources();
        InitializeAudioPool();
        LoadAudioSettings();
        PlayMainMenuMusic();
    }
    
    /// <summary>
    /// Initializes the audio manager
    /// </summary>
    private void InitializeAudioManager()
    {
        // Initialize sound effects dictionary
        soundEffects["ObjectPlacement"] = objectPlacementSound;
        soundEffects["ObjectRemoval"] = objectRemovalSound;
        soundEffects["Combo"] = comboSound;
        soundEffects["LevelUp"] = levelUpSound;
        soundEffects["Achievement"] = achievementSound;
        soundEffects["ButtonClick"] = buttonClickSound;
        soundEffects["Error"] = errorSound;
        soundEffects["Success"] = successSound;
        soundEffects["MenuHover"] = menuHoverSound;
        soundEffects["MenuSelect"] = menuSelectSound;
        soundEffects["Notification"] = notificationSound;
        soundEffects["Countdown"] = countdownSound;
        soundEffects["TimeWarning"] = timeWarningSound;
        soundEffects["TimeAttackStart"] = timeAttackStartSound;
        soundEffects["PrecisionMode"] = precisionModeSound;
        soundEffects["ComboMode"] = comboModeSound;
        soundEffects["SurvivalMode"] = survivalModeSound;
        
        // Initialize music tracks dictionary
        musicTracks["MainMenu"] = mainMenuMusic;
        musicTracks["Game"] = gameMusic;
        musicTracks["GameOver"] = gameOverMusic;
        musicTracks["Victory"] = victoryMusic;
        
        Debug.Log("[AudioManager] Audio manager initialized");
    }
    
    /// <summary>
    /// Sets up audio sources
    /// </summary>
    private void SetupAudioSources()
    {
        // Create audio sources if they don't exist
        if (musicSource == null)
        {
            GameObject musicObj = new GameObject("MusicSource");
            musicObj.transform.SetParent(transform);
            musicSource = musicObj.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
        }
        
        if (sfxSource == null)
        {
            GameObject sfxObj = new GameObject("SFXSource");
            sfxObj.transform.SetParent(transform);
            sfxSource = sfxObj.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
        }
        
        if (ambientSource == null)
        {
            GameObject ambientObj = new GameObject("AmbientSource");
            ambientObj.transform.SetParent(transform);
            ambientSource = ambientObj.AddComponent<AudioSource>();
            ambientSource.loop = true;
            ambientSource.playOnAwake = false;
        }
        
        if (uiSource == null)
        {
            GameObject uiObj = new GameObject("UISource");
            uiObj.transform.SetParent(transform);
            uiSource = uiObj.AddComponent<AudioSource>();
            uiSource.playOnAwake = false;
        }
        
        // Set initial volumes
        UpdateAudioVolumes();
    }
    
    /// <summary>
    /// Initializes audio pool for performance
    /// </summary>
    private void InitializeAudioPool()
    {
        for (int i = 0; i < audioPoolSize; i++)
        {
            GameObject audioObj = new GameObject($"AudioSource_{i}");
            audioObj.transform.SetParent(transform);
            AudioSource audioSource = audioObj.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioPool.Add(audioSource);
        }
        
        Debug.Log($"[AudioManager] Initialized audio pool with {audioPoolSize} sources");
    }
    
    /// <summary>
    /// Loads audio settings from player preferences
    /// </summary>
    private void LoadAudioSettings()
    {
        masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.7f);
        sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
        ambientVolume = PlayerPrefs.GetFloat("AmbientVolume", 0.5f);
        uiVolume = PlayerPrefs.GetFloat("UIVolume", 0.8f);
        isMuted = PlayerPrefs.GetInt("AudioMuted", 0) == 1;
        
        UpdateAudioVolumes();
        
        Debug.Log("[AudioManager] Audio settings loaded");
    }
    
    /// <summary>
    /// Saves audio settings to player preferences
    /// </summary>
    private void SaveAudioSettings()
    {
        PlayerPrefs.SetFloat("MasterVolume", masterVolume);
        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
        PlayerPrefs.SetFloat("AmbientVolume", ambientVolume);
        PlayerPrefs.SetFloat("UIVolume", uiVolume);
        PlayerPrefs.SetInt("AudioMuted", isMuted ? 1 : 0);
        PlayerPrefs.Save();
        
        Debug.Log("[AudioManager] Audio settings saved");
    }
    
    /// <summary>
    /// Updates all audio source volumes
    /// </summary>
    private void UpdateAudioVolumes()
    {
        float finalMasterVolume = isMuted ? 0f : masterVolume;
        
        if (musicSource != null)
            musicSource.volume = musicVolume * finalMasterVolume;
        
        if (sfxSource != null)
            sfxSource.volume = sfxVolume * finalMasterVolume;
        
        if (ambientSource != null)
            ambientSource.volume = ambientVolume * finalMasterVolume;
        
        if (uiSource != null)
            uiSource.volume = uiVolume * finalMasterVolume;
        
        // Update pooled audio sources
        foreach (AudioSource source in audioPool)
        {
            if (source != null)
            {
                source.volume = sfxVolume * finalMasterVolume;
            }
        }
    }
    
    /// <summary>
    /// Plays a sound effect
    /// </summary>
    /// <param name="soundName">Name of the sound effect</param>
    /// <param name="volume">Volume override (optional)</param>
    public void PlaySFX(string soundName, float volume = 1f)
    {
        if (soundEffects.ContainsKey(soundName))
        {
            PlaySFX(soundEffects[soundName], volume);
        }
        else
        {
            Debug.LogWarning($"[AudioManager] Sound effect '{soundName}' not found");
        }
    }
    
    /// <summary>
    /// Plays a sound effect with AudioClip
    /// </summary>
    /// <param name="clip">Audio clip to play</param>
    /// <param name="volume">Volume override (optional)</param>
    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        
        // Use pooled audio source for better performance
        AudioSource source = GetPooledAudioSource();
        if (source != null)
        {
            source.clip = clip;
            source.volume = volume * sfxVolume * (isMuted ? 0f : masterVolume);
            source.Play();
            
            // Return to pool when finished
            StartCoroutine(ReturnToPool(source, clip.length));
        }
    }
    
    /// <summary>
    /// Plays a UI sound effect
    /// </summary>
    /// <param name="soundName">Name of the UI sound</param>
    /// <param name="volume">Volume override (optional)</param>
    public void PlayUISound(string soundName, float volume = 1f)
    {
        if (soundEffects.ContainsKey(soundName) && uiSource != null)
        {
            uiSource.PlayOneShot(soundEffects[soundName], volume);
        }
    }
    
    /// <summary>
    /// Plays music track
    /// </summary>
    /// <param name="trackName">Name of the music track</param>
    /// <param name="fadeIn">Whether to fade in</param>
    public void PlayMusic(string trackName, bool fadeIn = true)
    {
        if (musicTracks.ContainsKey(trackName) && musicSource != null)
        {
            if (fadeIn && enableDynamicMusic)
            {
                StartCoroutine(FadeToMusic(musicTracks[trackName]));
            }
            else
            {
                musicSource.clip = musicTracks[trackName];
                musicSource.Play();
            }
        }
    }
    
    /// <summary>
    /// Plays main menu music
    /// </summary>
    public void PlayMainMenuMusic()
    {
        PlayMusic("MainMenu", true);
    }
    
    /// <summary>
    /// Plays game music
    /// </summary>
    public void PlayGameMusic()
    {
        PlayMusic("Game", true);
    }
    
    /// <summary>
    /// Plays game over music
    /// </summary>
    public void PlayGameOverMusic()
    {
        PlayMusic("GameOver", true);
    }
    
    /// <summary>
    /// Plays victory music
    /// </summary>
    public void PlayVictoryMusic()
    {
        PlayMusic("Victory", true);
    }
    
    /// <summary>
    /// Stops current music
    /// </summary>
    /// <param name="fadeOut">Whether to fade out</param>
    public void StopMusic(bool fadeOut = true)
    {
        if (musicSource != null)
        {
            if (fadeOut && enableDynamicMusic)
            {
                StartCoroutine(FadeOutMusic());
            }
            else
            {
                musicSource.Stop();
            }
        }
    }
    
    /// <summary>
    /// Fades to a new music track
    /// </summary>
    /// <param name="newClip">New music clip</param>
    private IEnumerator FadeToMusic(AudioClip newClip)
    {
        if (musicTransitionCoroutine != null)
        {
            StopCoroutine(musicTransitionCoroutine);
        }
        
        musicTransitionCoroutine = StartCoroutine(FadeToMusicCoroutine(newClip));
        yield return musicTransitionCoroutine;
    }
    
    /// <summary>
    /// Coroutine for fading to new music
    /// </summary>
    /// <param name="newClip">New music clip</param>
    private IEnumerator FadeToMusicCoroutine(AudioClip newClip)
    {
        if (musicSource == null) yield break;
        
        float startVolume = musicSource.volume;
        float fadeTime = musicTransitionTime / 2f;
        
        // Fade out current music
        for (float t = 0; t < fadeTime; t += Time.deltaTime)
        {
            musicSource.volume = Mathf.Lerp(startVolume, 0f, t / fadeTime);
            yield return null;
        }
        
        // Change clip
        musicSource.clip = newClip;
        musicSource.Play();
        
        // Fade in new music
        for (float t = 0; t < fadeTime; t += Time.deltaTime)
        {
            musicSource.volume = Mathf.Lerp(0f, startVolume, t / fadeTime);
            yield return null;
        }
        
        musicSource.volume = startVolume;
        musicTransitionCoroutine = null;
    }
    
    /// <summary>
    /// Fades out current music
    /// </summary>
    private IEnumerator FadeOutMusic()
    {
        if (musicSource == null) yield break;
        
        float startVolume = musicSource.volume;
        float fadeTime = musicTransitionTime / 2f;
        
        for (float t = 0; t < fadeTime; t += Time.deltaTime)
        {
            musicSource.volume = Mathf.Lerp(startVolume, 0f, t / fadeTime);
            yield return null;
        }
        
        musicSource.Stop();
        musicSource.volume = startVolume;
    }
    
    /// <summary>
    /// Gets a pooled audio source
    /// </summary>
    /// <returns>Available audio source</returns>
    private AudioSource GetPooledAudioSource()
    {
        foreach (AudioSource source in audioPool)
        {
            if (source != null && !source.isPlaying)
            {
                return source;
            }
        }
        
        // If no available source, use the first one (oldest)
        return audioPool.Count > 0 ? audioPool[0] : null;
    }
    
    /// <summary>
    /// Returns audio source to pool after delay
    /// </summary>
    /// <param name="source">Audio source to return</param>
    /// <param name="delay">Delay before returning</param>
    private IEnumerator ReturnToPool(AudioSource source, float delay)
    {
        yield return new WaitForSeconds(delay);
        
        if (source != null)
        {
            source.Stop();
            source.clip = null;
        }
    }
    
    /// <summary>
    /// Sets master volume
    /// </summary>
    /// <param name="volume">Volume level (0-1)</param>
    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        UpdateAudioVolumes();
        SaveAudioSettings();
    }
    
    /// <summary>
    /// Sets music volume
    /// </summary>
    /// <param name="volume">Volume level (0-1)</param>
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        UpdateAudioVolumes();
        SaveAudioSettings();
    }
    
    /// <summary>
    /// Sets SFX volume
    /// </summary>
    /// <param name="volume">Volume level (0-1)</param>
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        UpdateAudioVolumes();
        SaveAudioSettings();
    }
    
    /// <summary>
    /// Sets ambient volume
    /// </summary>
    /// <param name="volume">Volume level (0-1)</param>
    public void SetAmbientVolume(float volume)
    {
        ambientVolume = Mathf.Clamp01(volume);
        UpdateAudioVolumes();
        SaveAudioSettings();
    }
    
    /// <summary>
    /// Sets UI volume
    /// </summary>
    /// <param name="volume">Volume level (0-1)</param>
    public void SetUIVolume(float volume)
    {
        uiVolume = Mathf.Clamp01(volume);
        UpdateAudioVolumes();
        SaveAudioSettings();
    }
    
    /// <summary>
    /// Toggles mute state
    /// </summary>
    public void ToggleMute()
    {
        if (isMuted)
        {
            Unmute();
        }
        else
        {
            Mute();
        }
    }
    
    /// <summary>
    /// Mutes all audio
    /// </summary>
    public void Mute()
    {
        savedMasterVolume = masterVolume;
        isMuted = true;
        UpdateAudioVolumes();
        SaveAudioSettings();
    }
    
    /// <summary>
    /// Unmutes all audio
    /// </summary>
    public void Unmute()
    {
        isMuted = false;
        masterVolume = savedMasterVolume;
        UpdateAudioVolumes();
        SaveAudioSettings();
    }
    
    /// <summary>
    /// Plays object placement sound with pitch variation
    /// </summary>
    /// <param name="pitch">Pitch variation</param>
    public void PlayObjectPlacementSound(float pitch = 1f)
    {
        AudioSource source = GetPooledAudioSource();
        if (source != null && objectPlacementSound != null)
        {
            source.clip = objectPlacementSound;
            source.pitch = pitch;
            source.volume = sfxVolume * (isMuted ? 0f : masterVolume);
            source.Play();
            
            StartCoroutine(ReturnToPool(source, objectPlacementSound.length));
        }
    }
    
    /// <summary>
    /// Plays combo sound with intensity
    /// </summary>
    /// <param name="comboLevel">Combo level (affects pitch and volume)</param>
    public void PlayComboSound(int comboLevel)
    {
        AudioSource source = GetPooledAudioSource();
        if (source != null && comboSound != null)
        {
            source.clip = comboSound;
            source.pitch = Mathf.Clamp(1f + (comboLevel * 0.1f), 0.5f, 2f);
            source.volume = Mathf.Clamp(sfxVolume * (1f + comboLevel * 0.1f), 0f, 1f) * (isMuted ? 0f : masterVolume);
            source.Play();
            
            StartCoroutine(ReturnToPool(source, comboSound.length));
        }
    }
    
    /// <summary>
    /// Plays level up sound with celebration effect
    /// </summary>
    public void PlayLevelUpSound()
    {
        if (levelUpSound != null)
        {
            PlaySFX(levelUpSound, 1.2f);
        }
    }
    
    /// <summary>
    /// Plays achievement sound with special effect
    /// </summary>
    public void PlayAchievementSound()
    {
        if (achievementSound != null)
        {
            PlaySFX(achievementSound, 1.1f);
        }
    }
    
    /// <summary>
    /// Plays button click sound
    /// </summary>
    public void PlayButtonClickSound()
    {
        PlayUISound("ButtonClick", 0.8f);
    }
    
    /// <summary>
    /// Plays menu hover sound
    /// </summary>
    public void PlayMenuHoverSound()
    {
        PlayUISound("MenuHover", 0.6f);
    }
    
    /// <summary>
    /// Plays countdown sound
    /// </summary>
    /// <param name="count">Countdown number</param>
    public void PlayCountdownSound(int count)
    {
        if (countdownSound != null)
        {
            AudioSource source = GetPooledAudioSource();
            if (source != null)
            {
                source.clip = countdownSound;
                source.pitch = 1f + (count * 0.1f);
                source.volume = sfxVolume * (isMuted ? 0f : masterVolume);
                source.Play();
                
                StartCoroutine(ReturnToPool(source, countdownSound.length));
            }
        }
    }
    
    /// <summary>
    /// Plays time warning sound
    /// </summary>
    public void PlayTimeWarningSound()
    {
        PlayUISound("TimeWarning", 1.0f);
    }
    
    /// <summary>
    /// Plays game mode specific sound
    /// </summary>
    /// <param name="gameMode">Game mode</param>
    public void PlayGameModeSound(ARGameManager.GameMode gameMode)
    {
        switch (gameMode)
        {
            case ARGameManager.GameMode.TimeAttack:
                PlaySFX("TimeAttackStart", 1.0f);
                break;
            case ARGameManager.GameMode.Precision:
                PlaySFX("PrecisionMode", 1.0f);
                break;
            case ARGameManager.GameMode.Combo:
                PlaySFX("ComboMode", 1.0f);
                break;
            case ARGameManager.GameMode.Survival:
                PlaySFX("SurvivalMode", 1.0f);
                break;
        }
    }
    
    /// <summary>
    /// Gets current master volume
    /// </summary>
    /// <returns>Master volume level</returns>
    public float GetMasterVolume()
    {
        return masterVolume;
    }
    
    /// <summary>
    /// Gets current music volume
    /// </summary>
    /// <returns>Music volume level</returns>
    public float GetMusicVolume()
    {
        return musicVolume;
    }
    
    /// <summary>
    /// Gets current SFX volume
    /// </summary>
    /// <returns>SFX volume level</returns>
    public float GetSFXVolume()
    {
        return sfxVolume;
    }
    
    /// <summary>
    /// Gets current ambient volume
    /// </summary>
    /// <returns>Ambient volume level</returns>
    public float GetAmbientVolume()
    {
        return ambientVolume;
    }
    
    /// <summary>
    /// Gets current UI volume
    /// </summary>
    /// <returns>UI volume level</returns>
    public float GetUIVolume()
    {
        return uiVolume;
    }
    
    /// <summary>
    /// Checks if audio is muted
    /// </summary>
    /// <returns>True if muted</returns>
    public bool IsMuted()
    {
        return isMuted;
    }
    
    /// <summary>
    /// Adds a new sound effect to the dictionary
    /// </summary>
    /// <param name="name">Sound name</param>
    /// <param name="clip">Audio clip</param>
    public void AddSoundEffect(string name, AudioClip clip)
    {
        soundEffects[name] = clip;
    }
    
    /// <summary>
    /// Adds a new music track to the dictionary
    /// </summary>
    /// <param name="name">Track name</param>
    /// <param name="clip">Audio clip</param>
    public void AddMusicTrack(string name, AudioClip clip)
    {
        musicTracks[name] = clip;
    }
    
    /// <summary>
    /// Removes a sound effect from the dictionary
    /// </summary>
    /// <param name="name">Sound name</param>
    public void RemoveSoundEffect(string name)
    {
        if (soundEffects.ContainsKey(name))
        {
            soundEffects.Remove(name);
        }
    }
    
    /// <summary>
    /// Removes a music track from the dictionary
    /// </summary>
    /// <param name="name">Track name</param>
    public void RemoveMusicTrack(string name)
    {
        if (musicTracks.ContainsKey(name))
        {
            musicTracks.Remove(name);
        }
    }
    
    /// <summary>
    /// Gets all available sound effects
    /// </summary>
    /// <returns>Dictionary of sound effects</returns>
    public Dictionary<string, AudioClip> GetSoundEffects()
    {
        return new Dictionary<string, AudioClip>(soundEffects);
    }
    
    /// <summary>
    /// Gets all available music tracks
    /// </summary>
    /// <returns>Dictionary of music tracks</returns>
    public Dictionary<string, AudioClip> GetMusicTracks()
    {
        return new Dictionary<string, AudioClip>(musicTracks);
    }
}