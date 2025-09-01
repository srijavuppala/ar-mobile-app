using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Enhanced UI system with gamification elements including progress bars,
/// animations, particle effects, and interactive feedback.
/// </summary>
public class GamifiedUI : MonoBehaviour
{
    [Header("Main UI Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject gamePanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject achievementsPanel;
    [SerializeField] private GameObject leaderboardPanel;
    
    [Header("Game HUD Elements")]
    [SerializeField] private Text scoreText;
    [SerializeField] private Text livesText;
    [SerializeField] private Text timeText;
    [SerializeField] private Text levelText;
    [SerializeField] private Text comboText;
    [SerializeField] private Slider progressBar;
    [SerializeField] private Slider comboBar;
    [SerializeField] private Image healthBar;
    
    [Header("Animated Elements")]
    [SerializeField] private GameObject scoreAnimationPrefab;
    [SerializeField] private GameObject comboAnimationPrefab;
    [SerializeField] private GameObject levelUpAnimationPrefab;
    [SerializeField] private GameObject achievementNotificationPrefab;
    
    [Header("Particle Effects")]
    [SerializeField] private ParticleSystem scoreParticles;
    [SerializeField] private ParticleSystem comboParticles;
    [SerializeField] private ParticleSystem levelUpParticles;
    [SerializeField] private ParticleSystem achievementParticles;
    
    [Header("UI Animations")]
    [SerializeField] private Animator scoreAnimator;
    [SerializeField] private Animator comboAnimator;
    [SerializeField] private Animator levelAnimator;
    [SerializeField] private Animator progressAnimator;
    
    [Header("Sound Effects")]
    [SerializeField] private AudioSource uiAudioSource;
    [SerializeField] private AudioClip scoreSound;
    [SerializeField] private AudioClip comboSound;
    [SerializeField] private AudioClip levelUpSound;
    [SerializeField] private AudioClip achievementSound;
    [SerializeField] private AudioClip buttonClickSound;
    
    [Header("Visual Effects")]
    [SerializeField] private Image screenFlash;
    [SerializeField] private Image comboGlow;
    [SerializeField] private Image levelUpGlow;
    [SerializeField] private CanvasGroup fadeGroup;
    
    [Header("Interactive Elements")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button achievementsButton;
    [SerializeField] private Button leaderboardButton;
    
    [Header("Progress Indicators")]
    [SerializeField] private Transform progressContainer;
    [SerializeField] private GameObject progressIndicatorPrefab;
    [SerializeField] private List<Image> progressIndicators = new List<Image>();
    
    [Header("Achievement UI")]
    [SerializeField] private Transform achievementContainer;
    [SerializeField] private GameObject achievementItemPrefab;
    [SerializeField] private ScrollRect achievementScrollRect;
    
    [Header("Leaderboard UI")]
    [SerializeField] private Transform leaderboardContainer;
    [SerializeField] private GameObject leaderboardItemPrefab;
    [SerializeField] private Text playerRankText;
    [SerializeField] private Text playerScoreText;
    
    [Header("Settings")]
    [SerializeField] private Slider soundVolumeSlider;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Toggle soundToggle;
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private Toggle vibrationToggle;
    
    // Private variables
    private ARGameManager gameManager;
    private AchievementManager achievementManager;
    private GameData gameData;
    private int lastScore = 0;
    private int lastCombo = 0;
    private int lastLevel = 1;
    private bool isAnimating = false;
    private Queue<UIAnimation> animationQueue = new Queue<UIAnimation>();
    
    // Animation types
    private enum AnimationType
    {
        ScoreIncrease,
        ComboIncrease,
        LevelUp,
        AchievementUnlock,
        ProgressUpdate,
        HealthDecrease
    }
    
    private struct UIAnimation
    {
        public AnimationType type;
        public int value;
        public string message;
        public Color color;
    }
    
    void Start()
    {
        InitializeUI();
        SetupEventListeners();
        LoadSettings();
    }
    
    void Update()
    {
        UpdateUI();
        ProcessAnimationQueue();
    }
    
    /// <summary>
    /// Initializes the UI system
    /// </summary>
    private void InitializeUI()
    {
        // Find managers
        gameManager = FindObjectOfType<ARGameManager>();
        achievementManager = FindObjectOfType<AchievementManager>();
        
        // Initialize UI state
        ShowMainMenu();
        
        // Setup progress indicators
        SetupProgressIndicators();
        
        // Initialize animations
        InitializeAnimations();
        
        Debug.Log("[GamifiedUI] UI system initialized");
    }
    
    /// <summary>
    /// Sets up event listeners for game events
    /// </summary>
    private void SetupEventListeners()
    {
        // Game manager events
        if (gameManager != null)
        {
            ARGameManager.OnScoreChanged += OnScoreChanged;
            ARGameManager.OnLivesChanged += OnLivesChanged;
            ARGameManager.OnLevelChanged += OnLevelChanged;
            ARGameManager.OnGameModeChanged += OnGameModeChanged;
        }
        
        // Achievement events
        if (achievementManager != null)
        {
            AchievementManager.OnAchievementUnlocked += OnAchievementUnlocked;
            AchievementManager.OnAchievementProgress += OnAchievementProgress;
        }
        
        // Button events
        if (playButton != null)
            playButton.onClick.AddListener(OnPlayButtonClicked);
        if (pauseButton != null)
            pauseButton.onClick.AddListener(OnPauseButtonClicked);
        if (restartButton != null)
            restartButton.onClick.AddListener(OnRestartButtonClicked);
        if (settingsButton != null)
            settingsButton.onClick.AddListener(OnSettingsButtonClicked);
        if (achievementsButton != null)
            achievementsButton.onClick.AddListener(OnAchievementsButtonClicked);
        if (leaderboardButton != null)
            leaderboardButton.onClick.AddListener(OnLeaderboardButtonClicked);
        
        // Settings events
        if (soundVolumeSlider != null)
            soundVolumeSlider.onValueChanged.AddListener(OnSoundVolumeChanged);
        if (musicVolumeSlider != null)
            musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
        if (soundToggle != null)
            soundToggle.onValueChanged.AddListener(OnSoundToggleChanged);
        if (musicToggle != null)
            musicToggle.onValueChanged.AddListener(OnMusicToggleChanged);
        if (vibrationToggle != null)
            vibrationToggle.onValueChanged.AddListener(OnVibrationToggleChanged);
    }
    
    /// <summary>
    /// Updates UI elements
    /// </summary>
    private void UpdateUI()
    {
        if (gameManager == null) return;
        
        // Update score display
        UpdateScoreDisplay();
        
        // Update lives display
        UpdateLivesDisplay();
        
        // Update time display
        UpdateTimeDisplay();
        
        // Update level display
        UpdateLevelDisplay();
        
        // Update progress bar
        UpdateProgressBar();
        
        // Update combo display
        UpdateComboDisplay();
    }
    
    /// <summary>
    /// Updates score display with animations
    /// </summary>
    private void UpdateScoreDisplay()
    {
        if (scoreText == null || gameManager == null) return;
        
        int currentScore = gameManager.CurrentScore;
        if (currentScore != lastScore)
        {
            // Animate score change
            StartCoroutine(AnimateScoreChange(lastScore, currentScore));
            lastScore = currentScore;
        }
    }
    
    /// <summary>
    /// Updates lives display
    /// </summary>
    private void UpdateLivesDisplay()
    {
        if (livesText == null || gameManager == null) return;
        
        int currentLives = gameManager.CurrentLives;
        livesText.text = $"Lives: {currentLives}";
        
        // Update health bar
        if (healthBar != null)
        {
            float healthPercentage = (float)currentLives / 3f;
            healthBar.fillAmount = healthPercentage;
            
            // Change color based on health
            if (healthPercentage > 0.6f)
                healthBar.color = Color.green;
            else if (healthPercentage > 0.3f)
                healthBar.color = Color.yellow;
            else
                healthBar.color = Color.red;
        }
    }
    
    /// <summary>
    /// Updates time display
    /// </summary>
    private void UpdateTimeDisplay()
    {
        if (timeText == null || gameManager == null) return;
        
        float currentTime = gameManager.CurrentTime;
        int minutes = Mathf.FloorToInt(currentTime / 60);
        int seconds = Mathf.FloorToInt(currentTime % 60);
        timeText.text = $"Time: {minutes:00}:{seconds:00}";
        
        // Change color when time is running low
        if (currentTime < 10f)
        {
            timeText.color = Color.red;
            // Flash effect
            StartCoroutine(FlashText(timeText));
        }
        else if (currentTime < 30f)
        {
            timeText.color = Color.yellow;
        }
        else
        {
            timeText.color = Color.white;
        }
    }
    
    /// <summary>
    /// Updates level display
    /// </summary>
    private void UpdateLevelDisplay()
    {
        if (levelText == null || gameManager == null) return;
        
        int currentLevel = gameManager.CurrentLevel;
        if (currentLevel != lastLevel)
        {
            // Level up animation
            StartCoroutine(AnimateLevelUp(lastLevel, currentLevel));
            lastLevel = currentLevel;
        }
        
        levelText.text = $"Level: {currentLevel}";
    }
    
    /// <summary>
    /// Updates progress bar
    /// </summary>
    private void UpdateProgressBar()
    {
        if (progressBar == null || gameManager == null) return;
        
        // Calculate progress based on current score and target
        float progress = (float)gameManager.CurrentScore / 1000f; // Assuming 1000 is target
        progressBar.value = Mathf.Clamp01(progress);
        
        // Animate progress bar
        if (progressAnimator != null)
        {
            progressAnimator.SetFloat("Progress", progress);
        }
    }
    
    /// <summary>
    /// Updates combo display
    /// </summary>
    private void UpdateComboDisplay()
    {
        if (comboText == null) return;
        
        // Get combo from game manager (this would need to be implemented)
        int currentCombo = 0; // gameManager.GetCurrentCombo();
        
        if (currentCombo != lastCombo)
        {
            if (currentCombo > lastCombo)
            {
                // Combo increase animation
                StartCoroutine(AnimateComboIncrease(lastCombo, currentCombo));
            }
            lastCombo = currentCombo;
        }
        
        if (currentCombo > 1)
        {
            comboText.text = $"Combo x{currentCombo}!";
            comboText.gameObject.SetActive(true);
            
            // Update combo bar
            if (comboBar != null)
            {
                comboBar.value = Mathf.Clamp01((float)currentCombo / 10f);
            }
        }
        else
        {
            comboText.gameObject.SetActive(false);
            if (comboBar != null)
            {
                comboBar.value = 0;
            }
        }
    }
    
    /// <summary>
    /// Animates score change
    /// </summary>
    /// <param name="fromScore">Starting score</param>
    /// <param name="toScore">Target score</param>
    private IEnumerator AnimateScoreChange(int fromScore, int toScore)
    {
        float duration = 0.5f;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            int currentScore = Mathf.RoundToInt(Mathf.Lerp(fromScore, toScore, t));
            
            if (scoreText != null)
            {
                scoreText.text = $"Score: {currentScore:N0}";
            }
            
            yield return null;
        }
        
        // Final value
        if (scoreText != null)
        {
            scoreText.text = $"Score: {toScore:N0}";
        }
        
        // Play score animation
        if (scoreAnimator != null)
        {
            scoreAnimator.SetTrigger("ScoreIncrease");
        }
        
        // Play particles
        if (scoreParticles != null)
        {
            scoreParticles.Play();
        }
        
        // Play sound
        PlaySound(scoreSound);
    }
    
    /// <summary>
    /// Animates combo increase
    /// </summary>
    /// <param name="fromCombo">Starting combo</param>
    /// <param name="toCombo">Target combo</param>
    private IEnumerator AnimateComboIncrease(int fromCombo, int toCombo)
    {
        if (comboAnimator != null)
        {
            comboAnimator.SetTrigger("ComboIncrease");
        }
        
        // Play combo particles
        if (comboParticles != null)
        {
            comboParticles.Play();
        }
        
        // Play combo sound
        PlaySound(comboSound);
        
        // Show combo glow
        if (comboGlow != null)
        {
            StartCoroutine(FlashImage(comboGlow, Color.yellow, 0.5f));
        }
        
        yield return new WaitForSeconds(0.5f);
    }
    
    /// <summary>
    /// Animates level up
    /// </summary>
    /// <param name="fromLevel">Starting level</param>
    /// <param name="toLevel">Target level</param>
    private IEnumerator AnimateLevelUp(int fromLevel, int toLevel)
    {
        // Show level up animation
        if (levelUpAnimationPrefab != null)
        {
            GameObject levelUpAnim = Instantiate(levelUpAnimationPrefab, transform);
            Destroy(levelUpAnim, 3f);
        }
        
        // Play level up particles
        if (levelUpParticles != null)
        {
            levelUpParticles.Play();
        }
        
        // Play level up sound
        PlaySound(levelUpSound);
        
        // Show level up glow
        if (levelUpGlow != null)
        {
            StartCoroutine(FlashImage(levelUpGlow, Color.gold, 1f));
        }
        
        // Screen flash
        if (screenFlash != null)
        {
            StartCoroutine(FlashImage(screenFlash, Color.white, 0.3f));
        }
        
        yield return new WaitForSeconds(1f);
    }
    
    /// <summary>
    /// Flashes text color
    /// </summary>
    /// <param name="text">Text to flash</param>
    private IEnumerator FlashText(Text text)
    {
        Color originalColor = text.color;
        float duration = 0.5f;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.PingPong(elapsed * 4f, 1f);
            text.color = Color.Lerp(originalColor, Color.red, t);
            yield return null;
        }
        
        text.color = originalColor;
    }
    
    /// <summary>
    /// Flashes image color
    /// </summary>
    /// <param name="image">Image to flash</param>
    /// <param name="flashColor">Color to flash</param>
    /// <param name="duration">Flash duration</param>
    private IEnumerator FlashImage(Image image, Color flashColor, float duration)
    {
        Color originalColor = image.color;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            image.color = Color.Lerp(originalColor, flashColor, Mathf.Sin(t * Mathf.PI));
            yield return null;
        }
        
        image.color = originalColor;
    }
    
    /// <summary>
    /// Sets up progress indicators
    /// </summary>
    private void SetupProgressIndicators()
    {
        if (progressContainer == null || progressIndicatorPrefab == null) return;
        
        // Clear existing indicators
        foreach (Transform child in progressContainer)
        {
            Destroy(child.gameObject);
        }
        progressIndicators.Clear();
        
        // Create new indicators
        for (int i = 0; i < 5; i++)
        {
            GameObject indicator = Instantiate(progressIndicatorPrefab, progressContainer);
            Image indicatorImage = indicator.GetComponent<Image>();
            if (indicatorImage != null)
            {
                progressIndicators.Add(indicatorImage);
            }
        }
    }
    
    /// <summary>
    /// Initializes animations
    /// </summary>
    private void InitializeAnimations()
    {
        // Initialize animator parameters
        if (scoreAnimator != null)
        {
            scoreAnimator.SetFloat("Progress", 0f);
        }
        
        if (comboAnimator != null)
        {
            comboAnimator.SetFloat("Combo", 0f);
        }
        
        if (levelAnimator != null)
        {
            levelAnimator.SetInteger("Level", 1);
        }
    }
    
    /// <summary>
    /// Processes animation queue
    /// </summary>
    private void ProcessAnimationQueue()
    {
        if (animationQueue.Count > 0 && !isAnimating)
        {
            UIAnimation animation = animationQueue.Dequeue();
            StartCoroutine(ProcessAnimation(animation));
        }
    }
    
    /// <summary>
    /// Processes a single animation
    /// </summary>
    /// <param name="animation">Animation to process</param>
    private IEnumerator ProcessAnimation(UIAnimation animation)
    {
        isAnimating = true;
        
        switch (animation.type)
        {
            case AnimationType.ScoreIncrease:
                yield return StartCoroutine(AnimateScoreChange(lastScore, animation.value));
                break;
            case AnimationType.ComboIncrease:
                yield return StartCoroutine(AnimateComboIncrease(lastCombo, animation.value));
                break;
            case AnimationType.LevelUp:
                yield return StartCoroutine(AnimateLevelUp(lastLevel, animation.value));
                break;
            case AnimationType.AchievementUnlock:
                yield return StartCoroutine(ShowAchievementNotification(animation.message));
                break;
        }
        
        isAnimating = false;
    }
    
    /// <summary>
    /// Shows achievement notification
    /// </summary>
    /// <param name="message">Achievement message</param>
    private IEnumerator ShowAchievementNotification(string message)
    {
        if (achievementNotificationPrefab != null)
        {
            GameObject notification = Instantiate(achievementNotificationPrefab, transform);
            Text notificationText = notification.GetComponentInChildren<Text>();
            if (notificationText != null)
            {
                notificationText.text = message;
            }
            
            // Play achievement particles
            if (achievementParticles != null)
            {
                achievementParticles.Play();
            }
            
            // Play achievement sound
            PlaySound(achievementSound);
            
            yield return new WaitForSeconds(3f);
            Destroy(notification);
        }
    }
    
    /// <summary>
    /// Plays a sound effect
    /// </summary>
    /// <param name="clip">Sound clip to play</param>
    private void PlaySound(AudioClip clip)
    {
        if (uiAudioSource != null && clip != null)
        {
            uiAudioSource.PlayOneShot(clip);
        }
    }
    
    /// <summary>
    /// Shows main menu
    /// </summary>
    public void ShowMainMenu()
    {
        HideAllPanels();
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(true);
        }
    }
    
    /// <summary>
    /// Shows game panel
    /// </summary>
    public void ShowGamePanel()
    {
        HideAllPanels();
        if (gamePanel != null)
        {
            gamePanel.SetActive(true);
        }
    }
    
    /// <summary>
    /// Shows pause panel
    /// </summary>
    public void ShowPausePanel()
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
        }
    }
    
    /// <summary>
    /// Shows game over panel
    /// </summary>
    public void ShowGameOverPanel()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }
    
    /// <summary>
    /// Shows settings panel
    /// </summary>
    public void ShowSettingsPanel()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
    }
    
    /// <summary>
    /// Shows achievements panel
    /// </summary>
    public void ShowAchievementsPanel()
    {
        if (achievementsPanel != null)
        {
            achievementsPanel.SetActive(true);
            PopulateAchievements();
        }
    }
    
    /// <summary>
    /// Shows leaderboard panel
    /// </summary>
    public void ShowLeaderboardPanel()
    {
        if (leaderboardPanel != null)
        {
            leaderboardPanel.SetActive(true);
            PopulateLeaderboard();
        }
    }
    
    /// <summary>
    /// Hides all panels
    /// </summary>
    private void HideAllPanels()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (gamePanel != null) gamePanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (achievementsPanel != null) achievementsPanel.SetActive(false);
        if (leaderboardPanel != null) leaderboardPanel.SetActive(false);
    }
    
    /// <summary>
    /// Populates achievements list
    /// </summary>
    private void PopulateAchievements()
    {
        if (achievementContainer == null || achievementItemPrefab == null || achievementManager == null)
            return;
        
        // Clear existing items
        foreach (Transform child in achievementContainer)
        {
            Destroy(child.gameObject);
        }
        
        // Add achievement items
        List<Achievement> achievements = achievementManager.GetAllAchievements();
        foreach (Achievement achievement in achievements)
        {
            GameObject item = Instantiate(achievementItemPrefab, achievementContainer);
            // Configure achievement item UI
            // This would need to be implemented based on your achievement item prefab
        }
    }
    
    /// <summary>
    /// Populates leaderboard
    /// </summary>
    private void PopulateLeaderboard()
    {
        if (leaderboardContainer == null || leaderboardItemPrefab == null)
            return;
        
        // Clear existing items
        foreach (Transform child in leaderboardContainer)
        {
            Destroy(child.gameObject);
        }
        
        // Add leaderboard items
        // This would need to be implemented based on your leaderboard system
    }
    
    /// <summary>
    /// Loads settings from game data
    /// </summary>
    private void LoadSettings()
    {
        if (gameData == null) return;
        
        if (soundVolumeSlider != null)
            soundVolumeSlider.value = gameData.soundVolume;
        if (musicVolumeSlider != null)
            musicVolumeSlider.value = gameData.musicVolume;
        if (soundToggle != null)
            soundToggle.isOn = gameData.soundEnabled;
        if (musicToggle != null)
            musicToggle.isOn = gameData.musicEnabled;
        if (vibrationToggle != null)
            vibrationToggle.isOn = gameData.vibrationEnabled;
    }
    
    // Event handlers
    private void OnScoreChanged(int newScore)
    {
        // Score change is handled in UpdateUI
    }
    
    private void OnLivesChanged(int newLives)
    {
        // Lives change is handled in UpdateUI
    }
    
    private void OnLevelChanged(int newLevel)
    {
        // Level change is handled in UpdateUI
    }
    
    private void OnGameModeChanged(ARGameManager.GameMode newMode)
    {
        // Game mode change handling
        Debug.Log($"Game mode changed to: {newMode}");
    }
    
    private void OnAchievementUnlocked(Achievement achievement)
    {
        // Show achievement notification
        StartCoroutine(ShowAchievementNotification($"Achievement Unlocked: {achievement.name}"));
    }
    
    private void OnAchievementProgress(Achievement achievement)
    {
        // Update achievement progress
        Debug.Log($"Achievement progress: {achievement.name} - {achievement.currentProgress}/{achievement.targetValue}");
    }
    
    // Button event handlers
    private void OnPlayButtonClicked()
    {
        PlaySound(buttonClickSound);
        ShowGamePanel();
        if (gameManager != null)
        {
            gameManager.RestartGame();
        }
    }
    
    private void OnPauseButtonClicked()
    {
        PlaySound(buttonClickSound);
        if (gameManager != null)
        {
            gameManager.TogglePause();
        }
    }
    
    private void OnRestartButtonClicked()
    {
        PlaySound(buttonClickSound);
        if (gameManager != null)
        {
            gameManager.RestartGame();
        }
    }
    
    private void OnSettingsButtonClicked()
    {
        PlaySound(buttonClickSound);
        ShowSettingsPanel();
    }
    
    private void OnAchievementsButtonClicked()
    {
        PlaySound(buttonClickSound);
        ShowAchievementsPanel();
    }
    
    private void OnLeaderboardButtonClicked()
    {
        PlaySound(buttonClickSound);
        ShowLeaderboardPanel();
    }
    
    // Settings event handlers
    private void OnSoundVolumeChanged(float value)
    {
        if (gameData != null)
        {
            gameData.soundVolume = value;
        }
    }
    
    private void OnMusicVolumeChanged(float value)
    {
        if (gameData != null)
        {
            gameData.musicVolume = value;
        }
    }
    
    private void OnSoundToggleChanged(bool value)
    {
        if (gameData != null)
        {
            gameData.soundEnabled = value;
        }
    }
    
    private void OnMusicToggleChanged(bool value)
    {
        if (gameData != null)
        {
            gameData.musicEnabled = value;
        }
    }
    
    private void OnVibrationToggleChanged(bool value)
    {
        if (gameData != null)
        {
            gameData.vibrationEnabled = value;
        }
    }
    
    void OnDestroy()
    {
        // Unsubscribe from events
        ARGameManager.OnScoreChanged -= OnScoreChanged;
        ARGameManager.OnLivesChanged -= OnLivesChanged;
        ARGameManager.OnLevelChanged -= OnLevelChanged;
        ARGameManager.OnGameModeChanged -= OnGameModeChanged;
        
        AchievementManager.OnAchievementUnlocked -= OnAchievementUnlocked;
        AchievementManager.OnAchievementProgress -= OnAchievementProgress;
    }
}