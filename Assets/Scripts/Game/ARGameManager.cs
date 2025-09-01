using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System;

/// <summary>
/// Main game manager for the AR game with scoring, achievements, and game logic.
/// Handles all game mechanics, progression, and data persistence.
/// </summary>
public class ARGameManager : MonoBehaviour
{
    [Header("Game Settings")]
    [SerializeField] private int startingLives = 3;
    [SerializeField] private float gameTimeLimit = 60f;
    [SerializeField] private int targetScore = 1000;
    [SerializeField] private bool enableTimeLimit = true;
    
    [Header("Scoring System")]
    [SerializeField] private int basePlacementScore = 10;
    [SerializeField] private int comboMultiplier = 2;
    [SerializeField] private int perfectPlacementBonus = 50;
    [SerializeField] private int speedBonus = 25;
    
    [Header("Game Modes")]
    [SerializeField] private GameMode currentGameMode = GameMode.FreePlay;
    [SerializeField] private List<GameModeData> gameModes = new List<GameModeData>();
    
    [Header("UI References")]
    [SerializeField] private Text scoreText;
    [SerializeField] private Text livesText;
    [SerializeField] private Text timeText;
    [SerializeField] private Text levelText;
    [SerializeField] private Slider progressBar;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject achievementPanel;
    
    [Header("AR Components")]
    [SerializeField] private ObjectPlacer objectPlacer;
    [SerializeField] private ARManager arManager;
    
    // Game State
    private int currentScore = 0;
    private int currentLives;
    private int currentLevel = 1;
    private float currentTime;
    private bool isGameActive = false;
    private bool isPaused = false;
    private int comboCount = 0;
    private float lastPlacementTime = 0f;
    private List<GameObject> placedObjects = new List<GameObject>();
    
    // Achievement System
    private AchievementManager achievementManager;
    private List<Achievement> unlockedAchievements = new List<Achievement>();
    
    // Data Persistence
    private GameData gameData;
    private const string SAVE_KEY = "ARGameData";
    
    // Events
    public static event Action<int> OnScoreChanged;
    public static event Action<int> OnLivesChanged;
    public static event Action<int> OnLevelChanged;
    public static event Action<Achievement> OnAchievementUnlocked;
    public static event Action<GameMode> OnGameModeChanged;
    
    public enum GameMode
    {
        FreePlay,
        TimeAttack,
        Precision,
        Combo,
        Survival
    }
    
    [System.Serializable]
    public class GameModeData
    {
        public GameMode mode;
        public string name;
        public string description;
        public int timeLimit;
        public int targetScore;
        public bool hasLives;
        public int startingLives;
    }
    
    void Start()
    {
        InitializeGame();
        LoadGameData();
        SetupEventListeners();
    }
    
    void Update()
    {
        if (isGameActive && !isPaused)
        {
            UpdateGameTime();
            CheckGameConditions();
            UpdateUI();
        }
        
        HandleInput();
    }
    
    /// <summary>
    /// Initializes the game systems
    /// </summary>
    private void InitializeGame()
    {
        // Initialize game state
        currentLives = startingLives;
        currentTime = gameTimeLimit;
        currentScore = 0;
        currentLevel = 1;
        isGameActive = true;
        
        // Initialize achievement manager
        achievementManager = GetComponent<AchievementManager>();
        if (achievementManager == null)
        {
            achievementManager = gameObject.AddComponent<AchievementManager>();
        }
        
        // Initialize game data
        gameData = new GameData();
        
        // Find AR components
        if (objectPlacer == null)
            objectPlacer = FindObjectOfType<ObjectPlacer>();
        if (arManager == null)
            arManager = FindObjectOfType<ARManager>();
        
        Debug.Log("[ARGameManager] Game initialized successfully!");
    }
    
    /// <summary>
    /// Sets up event listeners for game events
    /// </summary>
    private void SetupEventListeners()
    {
        // Subscribe to object placement events
        if (objectPlacer != null)
        {
            // We'll need to modify ObjectPlacer to fire events
            // objectPlacer.OnObjectPlaced += OnObjectPlaced;
        }
        
        // Subscribe to AR events
        if (arManager != null)
        {
            // arManager.OnPlaneDetected += OnPlaneDetected;
        }
    }
    
    /// <summary>
    /// Handles input for game controls
    /// </summary>
    private void HandleInput()
    {
        // Pause/Resume game
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            TogglePause();
        }
        
        // Restart game
        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartGame();
        }
        
        // Change game mode (for testing)
        if (Input.GetKeyDown(KeyCode.M))
        {
            CycleGameMode();
        }
    }
    
    /// <summary>
    /// Updates game time and checks for time-based events
    /// </summary>
    private void UpdateGameTime()
    {
        if (enableTimeLimit && currentGameMode != GameMode.FreePlay)
        {
            currentTime -= Time.deltaTime;
            
            if (currentTime <= 0)
            {
                currentTime = 0;
                EndGame();
            }
        }
    }
    
    /// <summary>
    /// Checks various game conditions and triggers events
    /// </summary>
    private void CheckGameConditions()
    {
        // Check for level progression
        CheckLevelProgression();
        
        // Check for achievements
        CheckAchievements();
        
        // Check for combo bonuses
        CheckComboSystem();
    }
    
    /// <summary>
    /// Updates the UI elements
    /// </summary>
    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {currentScore:N0}";
        
        if (livesText != null)
            livesText.text = $"Lives: {currentLives}";
        
        if (timeText != null)
        {
            int minutes = Mathf.FloorToInt(currentTime / 60);
            int seconds = Mathf.FloorToInt(currentTime % 60);
            timeText.text = $"Time: {minutes:00}:{seconds:00}";
        }
        
        if (levelText != null)
            levelText.text = $"Level: {currentLevel}";
        
        if (progressBar != null)
        {
            float progress = (float)currentScore / targetScore;
            progressBar.value = Mathf.Clamp01(progress);
        }
    }
    
    /// <summary>
    /// Handles object placement scoring and game logic
    /// </summary>
    /// <param name="objectPlaced">The object that was placed</param>
    /// <param name="placementPosition">Position where object was placed</param>
    public void OnObjectPlaced(GameObject objectPlaced, Vector3 placementPosition)
    {
        if (!isGameActive || isPaused) return;
        
        // Calculate score based on game mode and conditions
        int score = CalculatePlacementScore(objectPlaced, placementPosition);
        
        // Add to score
        AddScore(score);
        
        // Update combo
        UpdateCombo();
        
        // Add to placed objects list
        placedObjects.Add(objectPlaced);
        
        // Check for special bonuses
        CheckPlacementBonuses(objectPlaced, placementPosition);
        
        // Fire event
        OnScoreChanged?.Invoke(currentScore);
        
        Debug.Log($"Object placed! Score: +{score}, Total: {currentScore}");
    }
    
    /// <summary>
    /// Calculates score for object placement
    /// </summary>
    /// <param name="objectPlaced">The placed object</param>
    /// <param name="placementPosition">Placement position</param>
    /// <returns>Score to add</returns>
    private int CalculatePlacementScore(GameObject objectPlaced, Vector3 placementPosition)
    {
        int score = basePlacementScore;
        
        // Combo multiplier
        if (comboCount > 1)
        {
            score *= Mathf.Min(comboCount, 5); // Max 5x multiplier
        }
        
        // Speed bonus (placing objects quickly)
        float timeSinceLastPlacement = Time.time - lastPlacementTime;
        if (timeSinceLastPlacement < 2f)
        {
            score += speedBonus;
        }
        
        // Perfect placement bonus (on detected planes)
        if (arManager != null && arManager.IsPositionNearPlane(placementPosition, 0.1f))
        {
            score += perfectPlacementBonus;
        }
        
        // Game mode specific bonuses
        score = ApplyGameModeBonuses(score, objectPlaced, placementPosition);
        
        return score;
    }
    
    /// <summary>
    /// Applies game mode specific bonuses
    /// </summary>
    /// <param name="baseScore">Base score</param>
    /// <param name="objectPlaced">Placed object</param>
    /// <param name="placementPosition">Placement position</param>
    /// <returns>Modified score</returns>
    private int ApplyGameModeBonuses(int baseScore, GameObject objectPlaced, Vector3 placementPosition)
    {
        switch (currentGameMode)
        {
            case GameMode.Precision:
                // Bonus for precise placement
                float distanceFromCenter = Vector3.Distance(placementPosition, Vector3.zero);
                if (distanceFromCenter < 1f)
                {
                    baseScore *= 2;
                }
                break;
                
            case GameMode.Combo:
                // Higher combo bonuses
                if (comboCount > 3)
                {
                    baseScore *= 3;
                }
                break;
                
            case GameMode.Survival:
                // Time-based bonus
                float timeBonus = currentTime / gameTimeLimit;
                baseScore = Mathf.RoundToInt(baseScore * (1 + timeBonus));
                break;
        }
        
        return baseScore;
    }
    
    /// <summary>
    /// Adds score and triggers related events
    /// </summary>
    /// <param name="score">Score to add</param>
    public void AddScore(int score)
    {
        currentScore += score;
        OnScoreChanged?.Invoke(currentScore);
    }
    
    /// <summary>
    /// Updates combo system
    /// </summary>
    private void UpdateCombo()
    {
        float timeSinceLastPlacement = Time.time - lastPlacementTime;
        
        if (timeSinceLastPlacement < 3f)
        {
            comboCount++;
        }
        else
        {
            comboCount = 1;
        }
        
        lastPlacementTime = Time.time;
    }
    
    /// <summary>
    /// Checks for placement bonuses
    /// </summary>
    /// <param name="objectPlaced">Placed object</param>
    /// <param name="placementPosition">Placement position</param>
    private void CheckPlacementBonuses(GameObject objectPlaced, Vector3 placementPosition)
    {
        // Check for special placement patterns
        CheckPlacementPatterns(placementPosition);
        
        // Check for object type bonuses
        CheckObjectTypeBonuses(objectPlaced);
    }
    
    /// <summary>
    /// Checks for special placement patterns
    /// </summary>
    /// <param name="placementPosition">Placement position</param>
    private void CheckPlacementPatterns(Vector3 placementPosition)
    {
        // Check for line formation
        if (IsFormingLine(placementPosition))
        {
            AddScore(100);
            ShowBonusMessage("Line Formation!", Color.blue);
        }
        
        // Check for circle formation
        if (IsFormingCircle(placementPosition))
        {
            AddScore(200);
            ShowBonusMessage("Circle Formation!", Color.purple);
        }
    }
    
    /// <summary>
    /// Checks for object type bonuses
    /// </summary>
    /// <param name="objectPlaced">Placed object</param>
    private void CheckObjectTypeBonuses(GameObject objectPlaced)
    {
        // Different object types give different bonuses
        string objectName = objectPlaced.name.ToLower();
        
        if (objectName.Contains("cube"))
        {
            AddScore(25);
            ShowBonusMessage("Cube Bonus!", Color.red);
        }
        else if (objectName.Contains("sphere"))
        {
            AddScore(30);
            ShowBonusMessage("Sphere Bonus!", Color.blue);
        }
    }
    
    /// <summary>
    /// Checks if objects are forming a line
    /// </summary>
    /// <param name="newPosition">New placement position</param>
    /// <returns>True if forming a line</returns>
    private bool IsFormingLine(Vector3 newPosition)
    {
        if (placedObjects.Count < 3) return false;
        
        // Simple line detection logic
        Vector3[] positions = new Vector3[placedObjects.Count + 1];
        for (int i = 0; i < placedObjects.Count; i++)
        {
            positions[i] = placedObjects[i].transform.position;
        }
        positions[placedObjects.Count] = newPosition;
        
        // Check if positions are roughly in a line
        return CheckLinearAlignment(positions);
    }
    
    /// <summary>
    /// Checks if objects are forming a circle
    /// </summary>
    /// <param name="newPosition">New placement position</param>
    /// <returns>True if forming a circle</returns>
    private bool IsFormingCircle(Vector3 newPosition)
    {
        if (placedObjects.Count < 4) return false;
        
        // Simple circle detection logic
        Vector3 center = Vector3.zero;
        foreach (GameObject obj in placedObjects)
        {
            center += obj.transform.position;
        }
        center += newPosition;
        center /= (placedObjects.Count + 1);
        
        float averageDistance = 0f;
        foreach (GameObject obj in placedObjects)
        {
            averageDistance += Vector3.Distance(obj.transform.position, center);
        }
        averageDistance += Vector3.Distance(newPosition, center);
        averageDistance /= (placedObjects.Count + 1);
        
        // Check if all objects are roughly the same distance from center
        float tolerance = 0.5f;
        foreach (GameObject obj in placedObjects)
        {
            float distance = Vector3.Distance(obj.transform.position, center);
            if (Mathf.Abs(distance - averageDistance) > tolerance)
                return false;
        }
        
        return Mathf.Abs(Vector3.Distance(newPosition, center) - averageDistance) <= tolerance;
    }
    
    /// <summary>
    /// Checks if positions are linearly aligned
    /// </summary>
    /// <param name="positions">Array of positions</param>
    /// <returns>True if aligned</returns>
    private bool CheckLinearAlignment(Vector3[] positions)
    {
        if (positions.Length < 3) return false;
        
        // Calculate the line direction
        Vector3 lineDirection = (positions[1] - positions[0]).normalized;
        
        // Check if all other points are roughly on this line
        float tolerance = 0.3f;
        for (int i = 2; i < positions.Length; i++)
        {
            Vector3 toPoint = positions[i] - positions[0];
            float distance = Vector3.Cross(toPoint, lineDirection).magnitude;
            if (distance > tolerance)
                return false;
        }
        
        return true;
    }
    
    /// <summary>
    /// Shows bonus message on screen
    /// </summary>
    /// <param name="message">Message to show</param>
    /// <param name="color">Color of the message</param>
    private void ShowBonusMessage(string message, Color color)
    {
        // Create floating text effect
        GameObject bonusText = new GameObject("BonusText");
        Text text = bonusText.AddComponent<Text>();
        text.text = message;
        text.color = color;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 24;
        text.fontStyle = FontStyle.Bold;
        
        // Position and animate
        bonusText.transform.SetParent(transform);
        bonusText.transform.position = Camera.main.transform.position + Camera.main.transform.forward * 2f;
        
        // Animate upward and fade out
        StartCoroutine(AnimateBonusText(bonusText));
    }
    
    /// <summary>
    /// Animates bonus text
    /// </summary>
    /// <param name="bonusText">Text object to animate</param>
    private System.Collections.IEnumerator AnimateBonusText(GameObject bonusText)
    {
        Vector3 startPos = bonusText.transform.position;
        Vector3 endPos = startPos + Vector3.up * 2f;
        Color startColor = bonusText.GetComponent<Text>().color;
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 0f);
        
        float duration = 2f;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            
            bonusText.transform.position = Vector3.Lerp(startPos, endPos, t);
            bonusText.GetComponent<Text>().color = Color.Lerp(startColor, endColor, t);
            
            yield return null;
        }
        
        Destroy(bonusText);
    }
    
    /// <summary>
    /// Checks for level progression
    /// </summary>
    private void CheckLevelProgression()
    {
        int newLevel = (currentScore / targetScore) + 1;
        if (newLevel > currentLevel)
        {
            currentLevel = newLevel;
            OnLevelChanged?.Invoke(currentLevel);
            
            // Level up bonuses
            AddScore(500);
            ShowBonusMessage($"Level {currentLevel}!", Color.yellow);
            
            // Increase difficulty
            IncreaseDifficulty();
        }
    }
    
    /// <summary>
    /// Increases game difficulty
    /// </summary>
    private void IncreaseDifficulty()
    {
        // Increase target score for next level
        targetScore = Mathf.RoundToInt(targetScore * 1.5f);
        
        // Decrease time limit (if applicable)
        if (enableTimeLimit)
        {
            gameTimeLimit = Mathf.Max(gameTimeLimit * 0.9f, 30f);
        }
        
        Debug.Log($"Difficulty increased! New target: {targetScore}, Time limit: {gameTimeLimit}");
    }
    
    /// <summary>
    /// Checks for achievement unlocks
    /// </summary>
    private void CheckAchievements()
    {
        if (achievementManager != null)
        {
            List<Achievement> newAchievements = achievementManager.CheckAchievements(this);
            foreach (Achievement achievement in newAchievements)
            {
                if (!unlockedAchievements.Contains(achievement))
                {
                    UnlockAchievement(achievement);
                }
            }
        }
    }
    
    /// <summary>
    /// Unlocks an achievement
    /// </summary>
    /// <param name="achievement">Achievement to unlock</param>
    private void UnlockAchievement(Achievement achievement)
    {
        unlockedAchievements.Add(achievement);
        OnAchievementUnlocked?.Invoke(achievement);
        
        // Show achievement notification
        ShowAchievementNotification(achievement);
        
        // Save game data
        SaveGameData();
        
        Debug.Log($"Achievement unlocked: {achievement.name}!");
    }
    
    /// <summary>
    /// Shows achievement notification
    /// </summary>
    /// <param name="achievement">Achievement to show</param>
    private void ShowAchievementNotification(Achievement achievement)
    {
        // Create achievement notification UI
        if (achievementPanel != null)
        {
            // Show achievement panel with animation
            StartCoroutine(ShowAchievementPanel(achievement));
        }
    }
    
    /// <summary>
    /// Shows achievement panel with animation
    /// </summary>
    /// <param name="achievement">Achievement to display</param>
    private System.Collections.IEnumerator ShowAchievementPanel(Achievement achievement)
    {
        achievementPanel.SetActive(true);
        
        // Animate in
        yield return new WaitForSeconds(3f);
        
        // Animate out
        achievementPanel.SetActive(false);
    }
    
    /// <summary>
    /// Checks combo system for bonuses
    /// </summary>
    private void CheckComboSystem()
    {
        // Reset combo if too much time has passed
        if (Time.time - lastPlacementTime > 5f && comboCount > 0)
        {
            if (comboCount >= 5)
            {
                ShowBonusMessage($"Combo x{comboCount}!", Color.cyan);
            }
            comboCount = 0;
        }
    }
    
    /// <summary>
    /// Changes game mode
    /// </summary>
    /// <param name="newMode">New game mode</param>
    public void ChangeGameMode(GameMode newMode)
    {
        currentGameMode = newMode;
        OnGameModeChanged?.Invoke(newMode);
        
        // Apply game mode settings
        GameModeData modeData = gameModes.Find(m => m.mode == newMode);
        if (modeData != null)
        {
            gameTimeLimit = modeData.timeLimit;
            targetScore = modeData.targetScore;
            currentLives = modeData.hasLives ? modeData.startingLives : -1;
        }
        
        Debug.Log($"Game mode changed to: {newMode}");
    }
    
    /// <summary>
    /// Cycles through available game modes
    /// </summary>
    public void CycleGameMode()
    {
        int currentIndex = (int)currentGameMode;
        int nextIndex = (currentIndex + 1) % System.Enum.GetValues(typeof(GameMode)).Length;
        ChangeGameMode((GameMode)nextIndex);
    }
    
    /// <summary>
    /// Toggles pause state
    /// </summary>
    public void TogglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
        
        if (pausePanel != null)
        {
            pausePanel.SetActive(isPaused);
        }
        
        Debug.Log($"Game {(isPaused ? "paused" : "resumed")}");
    }
    
    /// <summary>
    /// Restarts the game
    /// </summary>
    public void RestartGame()
    {
        // Reset game state
        currentScore = 0;
        currentLives = startingLives;
        currentTime = gameTimeLimit;
        currentLevel = 1;
        comboCount = 0;
        isGameActive = true;
        isPaused = false;
        
        // Clear placed objects
        foreach (GameObject obj in placedObjects)
        {
            if (obj != null)
                Destroy(obj);
        }
        placedObjects.Clear();
        
        // Reset UI
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
        if (pausePanel != null)
            pausePanel.SetActive(false);
        
        // Reset time scale
        Time.timeScale = 1f;
        
        // Fire events
        OnScoreChanged?.Invoke(currentScore);
        OnLivesChanged?.Invoke(currentLives);
        OnLevelChanged?.Invoke(currentLevel);
        
        Debug.Log("Game restarted!");
    }
    
    /// <summary>
    /// Ends the game
    /// </summary>
    public void EndGame()
    {
        isGameActive = false;
        
        // Show game over panel
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        
        // Save final score
        SaveGameData();
        
        // Check for high score
        CheckHighScore();
        
        Debug.Log($"Game ended! Final score: {currentScore}");
    }
    
    /// <summary>
    /// Checks if current score is a high score
    /// </summary>
    private void CheckHighScore()
    {
        if (currentScore > gameData.highScore)
        {
            gameData.highScore = currentScore;
            ShowBonusMessage("NEW HIGH SCORE!", Color.gold);
            SaveGameData();
        }
    }
    
    /// <summary>
    /// Loses a life
    /// </summary>
    public void LoseLife()
    {
        if (currentLives > 0)
        {
            currentLives--;
            OnLivesChanged?.Invoke(currentLives);
            
            if (currentLives <= 0)
            {
                EndGame();
            }
        }
    }
    
    /// <summary>
    /// Saves game data to persistent storage
    /// </summary>
    public void SaveGameData()
    {
        // Update game data
        gameData.currentScore = currentScore;
        gameData.currentLevel = currentLevel;
        gameData.totalGamesPlayed++;
        gameData.totalScore += currentScore;
        gameData.unlockedAchievements = unlockedAchievements;
        
        // Save to PlayerPrefs (in a real game, you might use JSON or binary files)
        string jsonData = JsonUtility.ToJson(gameData);
        PlayerPrefs.SetString(SAVE_KEY, jsonData);
        PlayerPrefs.Save();
        
        Debug.Log("Game data saved!");
    }
    
    /// <summary>
    /// Loads game data from persistent storage
    /// </summary>
    public void LoadGameData()
    {
        if (PlayerPrefs.HasKey(SAVE_KEY))
        {
            string jsonData = PlayerPrefs.GetString(SAVE_KEY);
            gameData = JsonUtility.FromJson<GameData>(jsonData);
            Debug.Log("Game data loaded!");
        }
        else
        {
            gameData = new GameData();
            Debug.Log("No saved data found, starting fresh!");
        }
    }
    
    // Public getters for other systems
    public int CurrentScore => currentScore;
    public int CurrentLives => currentLives;
    public int CurrentLevel => currentLevel;
    public float CurrentTime => currentTime;
    public bool IsGameActive => isGameActive;
    public bool IsPaused => isPaused;
    public GameMode CurrentGameMode => currentGameMode;
    public GameData GameData => gameData;
    public List<Achievement> UnlockedAchievements => unlockedAchievements;
}