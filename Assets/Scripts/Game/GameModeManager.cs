using UnityEngine;
using System.Collections.Generic;
using System;

/// <summary>
/// Manages different game modes and their specific rules and mechanics.
/// Handles mode transitions, scoring variations, and mode-specific features.
/// </summary>
public class GameModeManager : MonoBehaviour
{
    [Header("Game Mode Settings")]
    [SerializeField] private List<GameModeData> availableGameModes = new List<GameModeData>();
    [SerializeField] private ARGameManager.GameMode currentMode = ARGameManager.GameMode.FreePlay;
    [SerializeField] private bool enableModeRotation = false;
    [SerializeField] private float modeRotationInterval = 300f; // 5 minutes
    
    [Header("Mode-Specific Settings")]
    [SerializeField] private TimeAttackSettings timeAttackSettings;
    [SerializeField] private PrecisionSettings precisionSettings;
    [SerializeField] private ComboSettings comboSettings;
    [SerializeField] private SurvivalSettings survivalSettings;
    
    [Header("UI References")]
    [SerializeField] private UnityEngine.UI.Text modeNameText;
    [SerializeField] private UnityEngine.UI.Text modeDescriptionText;
    [SerializeField] private UnityEngine.UI.Text modeTimerText;
    [SerializeField] private UnityEngine.UI.Slider modeProgressBar;
    [SerializeField] private GameObject modeTransitionPanel;
    
    private ARGameManager gameManager;
    private float modeStartTime;
    private float modeTimer;
    private bool isModeActive = false;
    private Dictionary<ARGameManager.GameMode, int> modePlayCounts = new Dictionary<ARGameManager.GameMode, int>();
    
    // Events
    public static event Action<ARGameManager.GameMode> OnGameModeStarted;
    public static event Action<ARGameManager.GameMode> OnGameModeEnded;
    public static event Action<ARGameManager.GameMode, ARGameManager.GameMode> OnGameModeChanged;
    
    [System.Serializable]
    public class GameModeData
    {
        public ARGameManager.GameMode mode;
        public string name;
        public string description;
        public string icon;
        public bool isUnlocked = true;
        public int unlockLevel = 1;
        public int timeLimit = 60;
        public int targetScore = 1000;
        public bool hasLives = false;
        public int startingLives = 3;
        public Color modeColor = Color.white;
        public List<ModeRule> rules = new List<ModeRule>();
    }
    
    [System.Serializable]
    public class ModeRule
    {
        public string ruleName;
        public string description;
        public RuleType type;
        public float value;
        public bool isActive = true;
    }
    
    [System.Serializable]
    public class TimeAttackSettings
    {
        public float timeLimit = 60f;
        public int targetScore = 1000;
        public int timeBonus = 10;
        public int speedMultiplier = 2;
        public bool showCountdown = true;
        public Color urgencyColor = Color.red;
    }
    
    [System.Serializable]
    public class PrecisionSettings
    {
        public float precisionThreshold = 0.1f;
        public int precisionBonus = 100;
        public int missPenalty = -25;
        public bool requirePerfectPlacement = true;
        public Color precisionColor = Color.blue;
    }
    
    [System.Serializable]
    public class ComboSettings
    {
        public int minComboLength = 3;
        public float comboTimeWindow = 5f;
        public int comboMultiplier = 2;
        public int maxComboMultiplier = 10;
        public Color comboColor = Color.yellow;
    }
    
    [System.Serializable]
    public class SurvivalSettings
    {
        public int startingLives = 3;
        public float lifeLossInterval = 10f;
        public int lifeLossPenalty = 1;
        public int survivalBonus = 50;
        public Color survivalColor = Color.green;
    }
    
    public enum RuleType
    {
        TimeLimit,
        ScoreTarget,
        Lives,
        ComboRequired,
        PrecisionRequired,
        SpeedRequired
    }
    
    void Start()
    {
        InitializeGameModes();
        gameManager = FindObjectOfType<ARGameManager>();
        if (gameManager == null)
        {
            Debug.LogError("[GameModeManager] ARGameManager not found!");
            return;
        }
        
        // Subscribe to game manager events
        ARGameManager.OnGameModeChanged += OnGameModeChangedHandler;
        
        // Start with default mode
        StartGameMode(currentMode);
    }
    
    void Update()
    {
        if (isModeActive)
        {
            UpdateModeTimer();
            CheckModeConditions();
        }
    }
    
    /// <summary>
    /// Initializes all available game modes
    /// </summary>
    private void InitializeGameModes()
    {
        if (availableGameModes.Count == 0)
        {
            CreateDefaultGameModes();
        }
        
        // Initialize mode play counts
        foreach (ARGameManager.GameMode mode in System.Enum.GetValues(typeof(ARGameManager.GameMode)))
        {
            modePlayCounts[mode] = 0;
        }
        
        Debug.Log($"[GameModeManager] Initialized {availableGameModes.Count} game modes");
    }
    
    /// <summary>
    /// Creates default game modes
    /// </summary>
    private void CreateDefaultGameModes()
    {
        // Free Play Mode
        availableGameModes.Add(new GameModeData
        {
            mode = ARGameManager.GameMode.FreePlay,
            name = "Free Play",
            description = "Place objects freely and explore AR space",
            icon = "🎮",
            isUnlocked = true,
            unlockLevel = 1,
            timeLimit = 0, // No time limit
            targetScore = 0, // No score target
            hasLives = false,
            startingLives = 0,
            modeColor = Color.white,
            rules = new List<ModeRule>
            {
                new ModeRule { ruleName = "No Time Limit", description = "Play as long as you want", type = RuleType.TimeLimit, value = 0 },
                new ModeRule { ruleName = "No Score Target", description = "No specific score to reach", type = RuleType.ScoreTarget, value = 0 }
            }
        });
        
        // Time Attack Mode
        availableGameModes.Add(new GameModeData
        {
            mode = ARGameManager.GameMode.TimeAttack,
            name = "Time Attack",
            description = "Score as many points as possible within the time limit",
            icon = "⏰",
            isUnlocked = true,
            unlockLevel = 1,
            timeLimit = 60,
            targetScore = 1000,
            hasLives = false,
            startingLives = 0,
            modeColor = Color.red,
            rules = new List<ModeRule>
            {
                new ModeRule { ruleName = "Time Limit", description = "60 seconds to score points", type = RuleType.TimeLimit, value = 60 },
                new ModeRule { ruleName = "Speed Bonus", description = "Faster placement = more points", type = RuleType.SpeedRequired, value = 2 }
            }
        });
        
        // Precision Mode
        availableGameModes.Add(new GameModeData
        {
            mode = ARGameManager.GameMode.Precision,
            name = "Precision",
            description = "Place objects with perfect accuracy on detected planes",
            icon = "🎯",
            isUnlocked = true,
            unlockLevel = 2,
            timeLimit = 90,
            targetScore = 500,
            hasLives = true,
            startingLives = 3,
            modeColor = Color.blue,
            rules = new List<ModeRule>
            {
                new ModeRule { ruleName = "Perfect Placement", description = "Must place on detected planes", type = RuleType.PrecisionRequired, value = 0.1f },
                new ModeRule { ruleName = "Miss Penalty", description = "Missing planes costs points", type = RuleType.PrecisionRequired, value = -25 }
            }
        });
        
        // Combo Mode
        availableGameModes.Add(new GameModeData
        {
            mode = ARGameManager.GameMode.Combo,
            name = "Combo Master",
            description = "Build massive combos by placing objects quickly",
            icon = "⚡",
            isUnlocked = true,
            unlockLevel = 3,
            timeLimit = 120,
            targetScore = 2000,
            hasLives = false,
            startingLives = 0,
            modeColor = Color.yellow,
            rules = new List<ModeRule>
            {
                new ModeRule { ruleName = "Combo Required", description = "Must maintain 3x combo minimum", type = RuleType.ComboRequired, value = 3 },
                new ModeRule { ruleName = "Combo Multiplier", description = "Higher combos = more points", type = RuleType.ComboRequired, value = 2 }
            }
        });
        
        // Survival Mode
        availableGameModes.Add(new GameModeData
        {
            mode = ARGameManager.GameMode.Survival,
            name = "Survival",
            description = "Survive as long as possible with limited lives",
            icon = "💀",
            isUnlocked = true,
            unlockLevel = 4,
            timeLimit = 0, // No time limit
            targetScore = 0, // No score target
            hasLives = true,
            startingLives = 3,
            modeColor = Color.green,
            rules = new List<ModeRule>
            {
                new ModeRule { ruleName = "Limited Lives", description = "Start with 3 lives", type = RuleType.Lives, value = 3 },
                new ModeRule { ruleName = "Life Loss", description = "Lose life every 10 seconds", type = RuleType.Lives, value = 10 }
            }
        });
    }
    
    /// <summary>
    /// Starts a specific game mode
    /// </summary>
    /// <param name="mode">Game mode to start</param>
    public void StartGameMode(ARGameManager.GameMode mode)
    {
        GameModeData modeData = GetGameModeData(mode);
        if (modeData == null)
        {
            Debug.LogError($"[GameModeManager] Game mode data not found for {mode}");
            return;
        }
        
        if (!modeData.isUnlocked)
        {
            Debug.LogWarning($"[GameModeManager] Game mode {mode} is locked!");
            return;
        }
        
        // End current mode if active
        if (isModeActive)
        {
            EndCurrentMode();
        }
        
        // Set new mode
        currentMode = mode;
        isModeActive = true;
        modeStartTime = Time.time;
        modeTimer = modeData.timeLimit;
        
        // Update game manager
        if (gameManager != null)
        {
            gameManager.ChangeGameMode(mode);
        }
        
        // Update UI
        UpdateModeUI(modeData);
        
        // Increment play count
        modePlayCounts[mode]++;
        
        // Fire events
        OnGameModeStarted?.Invoke(mode);
        
        Debug.Log($"[GameModeManager] Started game mode: {modeData.name}");
    }
    
    /// <summary>
    /// Ends the current game mode
    /// </summary>
    public void EndCurrentMode()
    {
        if (!isModeActive) return;
        
        GameModeData modeData = GetGameModeData(currentMode);
        if (modeData != null)
        {
            Debug.Log($"[GameModeManager] Ended game mode: {modeData.name}");
        }
        
        isModeActive = false;
        OnGameModeEnded?.Invoke(currentMode);
    }
    
    /// <summary>
    /// Changes to a different game mode
    /// </summary>
    /// <param name="newMode">New game mode</param>
    public void ChangeGameMode(ARGameManager.GameMode newMode)
    {
        if (newMode == currentMode) return;
        
        ARGameManager.GameMode oldMode = currentMode;
        EndCurrentMode();
        StartGameMode(newMode);
        
        OnGameModeChanged?.Invoke(oldMode, newMode);
    }
    
    /// <summary>
    /// Cycles through available game modes
    /// </summary>
    public void CycleGameMode()
    {
        List<ARGameManager.GameMode> unlockedModes = GetUnlockedModes();
        if (unlockedModes.Count <= 1) return;
        
        int currentIndex = unlockedModes.IndexOf(currentMode);
        int nextIndex = (currentIndex + 1) % unlockedModes.Count;
        
        ChangeGameMode(unlockedModes[nextIndex]);
    }
    
    /// <summary>
    /// Updates the mode timer
    /// </summary>
    private void UpdateModeTimer()
    {
        if (modeTimer > 0)
        {
            modeTimer -= Time.deltaTime;
            
            if (modeTimer <= 0)
            {
                modeTimer = 0;
                OnModeTimeUp();
            }
        }
    }
    
    /// <summary>
    /// Checks mode-specific conditions
    /// </summary>
    private void CheckModeConditions()
    {
        GameModeData modeData = GetGameModeData(currentMode);
        if (modeData == null) return;
        
        // Check mode-specific rules
        foreach (ModeRule rule in modeData.rules)
        {
            if (!rule.isActive) continue;
            
            switch (rule.type)
            {
                case RuleType.Lives:
                    CheckLivesRule(rule);
                    break;
                case RuleType.ComboRequired:
                    CheckComboRule(rule);
                    break;
                case RuleType.PrecisionRequired:
                    CheckPrecisionRule(rule);
                    break;
            }
        }
    }
    
    /// <summary>
    /// Checks lives-based rules
    /// </summary>
    /// <param name="rule">Rule to check</param>
    private void CheckLivesRule(ModeRule rule)
    {
        if (currentMode == ARGameManager.GameMode.Survival)
        {
            float timeSinceStart = Time.time - modeStartTime;
            if (timeSinceStart > 0 && Mathf.FloorToInt(timeSinceStart) % rule.value == 0)
            {
                // Lose life every X seconds in survival mode
                if (gameManager != null)
                {
                    gameManager.LoseLife();
                }
            }
        }
    }
    
    /// <summary>
    /// Checks combo-based rules
    /// </summary>
    /// <param name="rule">Rule to check</param>
    private void CheckComboRule(ModeRule rule)
    {
        if (currentMode == ARGameManager.GameMode.Combo)
        {
            // Check if combo is maintained (this would need to be implemented in game manager)
            // For now, just log the rule
            Debug.Log($"[GameModeManager] Combo rule active: {rule.description}");
        }
    }
    
    /// <summary>
    /// Checks precision-based rules
    /// </summary>
    /// <param name="rule">Rule to check</param>
    private void CheckPrecisionRule(ModeRule rule)
    {
        if (currentMode == ARGameManager.GameMode.Precision)
        {
            // Check precision requirements (this would need to be implemented in game manager)
            Debug.Log($"[GameModeManager] Precision rule active: {rule.description}");
        }
    }
    
    /// <summary>
    /// Handles mode time up event
    /// </summary>
    private void OnModeTimeUp()
    {
        Debug.Log($"[GameModeManager] Time up for mode: {currentMode}");
        
        // End the game or transition to next mode
        if (gameManager != null)
        {
            gameManager.EndGame();
        }
    }
    
    /// <summary>
    /// Updates mode UI elements
    /// </summary>
    /// <param name="modeData">Mode data to display</param>
    private void UpdateModeUI(GameModeData modeData)
    {
        if (modeNameText != null)
        {
            modeNameText.text = $"{modeData.icon} {modeData.name}";
            modeNameText.color = modeData.modeColor;
        }
        
        if (modeDescriptionText != null)
        {
            modeDescriptionText.text = modeData.description;
        }
        
        if (modeTimerText != null)
        {
            if (modeData.timeLimit > 0)
            {
                int minutes = Mathf.FloorToInt(modeTimer / 60);
                int seconds = Mathf.FloorToInt(modeTimer % 60);
                modeTimerText.text = $"{minutes:00}:{seconds:00}";
            }
            else
            {
                modeTimerText.text = "∞";
            }
        }
        
        if (modeProgressBar != null)
        {
            if (modeData.timeLimit > 0)
            {
                modeProgressBar.value = modeTimer / modeData.timeLimit;
            }
            else
            {
                modeProgressBar.value = 0;
            }
        }
    }
    
    /// <summary>
    /// Gets game mode data for a specific mode
    /// </summary>
    /// <param name="mode">Game mode</param>
    /// <returns>Game mode data</returns>
    public GameModeData GetGameModeData(ARGameManager.GameMode mode)
    {
        return availableGameModes.Find(m => m.mode == mode);
    }
    
    /// <summary>
    /// Gets all available game modes
    /// </summary>
    /// <returns>List of game mode data</returns>
    public List<GameModeData> GetAllGameModes()
    {
        return new List<GameModeData>(availableGameModes);
    }
    
    /// <summary>
    /// Gets unlocked game modes
    /// </summary>
    /// <returns>List of unlocked game modes</returns>
    public List<ARGameManager.GameMode> GetUnlockedModes()
    {
        List<ARGameManager.GameMode> unlocked = new List<ARGameManager.GameMode>();
        foreach (GameModeData modeData in availableGameModes)
        {
            if (modeData.isUnlocked)
            {
                unlocked.Add(modeData.mode);
            }
        }
        return unlocked;
    }
    
    /// <summary>
    /// Unlocks a game mode
    /// </summary>
    /// <param name="mode">Game mode to unlock</param>
    public void UnlockGameMode(ARGameManager.GameMode mode)
    {
        GameModeData modeData = GetGameModeData(mode);
        if (modeData != null && !modeData.isUnlocked)
        {
            modeData.isUnlocked = true;
            Debug.Log($"[GameModeManager] Unlocked game mode: {modeData.name}");
        }
    }
    
    /// <summary>
    /// Gets play count for a specific mode
    /// </summary>
    /// <param name="mode">Game mode</param>
    /// <returns>Play count</returns>
    public int GetModePlayCount(ARGameManager.GameMode mode)
    {
        return modePlayCounts.ContainsKey(mode) ? modePlayCounts[mode] : 0;
    }
    
    /// <summary>
    /// Gets the most played game mode
    /// </summary>
    /// <returns>Most played game mode</returns>
    public ARGameManager.GameMode GetMostPlayedMode()
    {
        ARGameManager.GameMode mostPlayed = ARGameManager.GameMode.FreePlay;
        int maxPlays = 0;
        
        foreach (var kvp in modePlayCounts)
        {
            if (kvp.Value > maxPlays)
            {
                maxPlays = kvp.Value;
                mostPlayed = kvp.Key;
            }
        }
        
        return mostPlayed;
    }
    
    /// <summary>
    /// Handles game mode changed event from game manager
    /// </summary>
    /// <param name="newMode">New game mode</param>
    private void OnGameModeChangedHandler(ARGameManager.GameMode newMode)
    {
        // Update UI when game manager changes mode
        GameModeData modeData = GetGameModeData(newMode);
        if (modeData != null)
        {
            UpdateModeUI(modeData);
        }
    }
    
    /// <summary>
    /// Gets current mode information
    /// </summary>
    /// <returns>Current mode data</returns>
    public GameModeData GetCurrentModeData()
    {
        return GetGameModeData(currentMode);
    }
    
    /// <summary>
    /// Gets current mode
    /// </summary>
    /// <returns>Current game mode</returns>
    public ARGameManager.GameMode GetCurrentMode()
    {
        return currentMode;
    }
    
    /// <summary>
    /// Checks if a mode is currently active
    /// </summary>
    /// <returns>True if mode is active</returns>
    public bool IsModeActive()
    {
        return isModeActive;
    }
    
    /// <summary>
    /// Gets remaining time for current mode
    /// </summary>
    /// <returns>Remaining time in seconds</returns>
    public float GetRemainingTime()
    {
        return modeTimer;
    }
    
    void OnDestroy()
    {
        // Unsubscribe from events
        ARGameManager.OnGameModeChanged -= OnGameModeChangedHandler;
    }
}