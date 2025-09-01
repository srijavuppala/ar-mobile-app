using UnityEngine;
using System.Collections.Generic;
using System;

/// <summary>
/// Manages achievements, unlocks, and progression tracking.
/// Handles all achievement logic and provides rewards for player accomplishments.
/// </summary>
public class AchievementManager : MonoBehaviour
{
    [Header("Achievement Settings")]
    [SerializeField] private List<Achievement> allAchievements = new List<Achievement>();
    [SerializeField] private bool enableAchievements = true;
    [SerializeField] private float achievementCheckInterval = 1f;
    
    private List<Achievement> unlockedAchievements = new List<Achievement>();
    private float lastCheckTime = 0f;
    
    // Events
    public static event Action<Achievement> OnAchievementUnlocked;
    public static event Action<Achievement> OnAchievementProgress;
    
    void Start()
    {
        InitializeAchievements();
        LoadUnlockedAchievements();
    }
    
    void Update()
    {
        if (enableAchievements && Time.time - lastCheckTime >= achievementCheckInterval)
        {
            // Achievement checking is handled by external calls
            lastCheckTime = Time.time;
        }
    }
    
    /// <summary>
    /// Initializes all available achievements
    /// </summary>
    private void InitializeAchievements()
    {
        if (allAchievements.Count == 0)
        {
            CreateDefaultAchievements();
        }
        
        Debug.Log($"[AchievementManager] Initialized {allAchievements.Count} achievements");
    }
    
    /// <summary>
    /// Creates default achievements for the game
    /// </summary>
    private void CreateDefaultAchievements()
    {
        // Score-based achievements
        allAchievements.Add(new Achievement
        {
            id = "first_score",
            name = "First Steps",
            description = "Score your first 100 points",
            icon = "🏆",
            category = AchievementCategory.Score,
            targetValue = 100,
            rewardType = AchievementRewardType.Score,
            rewardValue = 50,
            isUnlocked = false
        });
        
        allAchievements.Add(new Achievement
        {
            id = "score_master",
            name = "Score Master",
            description = "Reach 1000 points in a single game",
            icon = "💯",
            category = AchievementCategory.Score,
            targetValue = 1000,
            rewardType = AchievementRewardType.Score,
            rewardValue = 200,
            isUnlocked = false
        });
        
        allAchievements.Add(new Achievement
        {
            id = "high_scorer",
            name = "High Scorer",
            description = "Reach 5000 points in a single game",
            icon = "🎯",
            category = AchievementCategory.Score,
            targetValue = 5000,
            rewardType = AchievementRewardType.Score,
            rewardValue = 500,
            isUnlocked = false
        });
        
        // Placement-based achievements
        allAchievements.Add(new Achievement
        {
            id = "first_placement",
            name = "First Placement",
            description = "Place your first object",
            icon = "🎲",
            category = AchievementCategory.Placement,
            targetValue = 1,
            rewardType = AchievementRewardType.Score,
            rewardValue = 25,
            isUnlocked = false
        });
        
        allAchievements.Add(new Achievement
        {
            id = "object_placer",
            name = "Object Placer",
            description = "Place 10 objects",
            icon = "📦",
            category = AchievementCategory.Placement,
            targetValue = 10,
            rewardType = AchievementRewardType.Score,
            rewardValue = 100,
            isUnlocked = false
        });
        
        allAchievements.Add(new Achievement
        {
            id = "master_placer",
            name = "Master Placer",
            description = "Place 50 objects",
            icon = "🏗️",
            category = AchievementCategory.Placement,
            targetValue = 50,
            rewardType = AchievementRewardType.Score,
            rewardValue = 300,
            isUnlocked = false
        });
        
        // Combo achievements
        allAchievements.Add(new Achievement
        {
            id = "combo_starter",
            name = "Combo Starter",
            description = "Achieve a 3x combo",
            icon = "⚡",
            category = AchievementCategory.Combo,
            targetValue = 3,
            rewardType = AchievementRewardType.Score,
            rewardValue = 75,
            isUnlocked = false
        });
        
        allAchievements.Add(new Achievement
        {
            id = "combo_master",
            name = "Combo Master",
            description = "Achieve a 10x combo",
            icon = "🔥",
            category = AchievementCategory.Combo,
            targetValue = 10,
            rewardType = AchievementRewardType.Score,
            rewardValue = 250,
            isUnlocked = false
        });
        
        // Level-based achievements
        allAchievements.Add(new Achievement
        {
            id = "level_up",
            name = "Level Up",
            description = "Reach level 2",
            icon = "⬆️",
            category = AchievementCategory.Level,
            targetValue = 2,
            rewardType = AchievementRewardType.Score,
            rewardValue = 100,
            isUnlocked = false
        });
        
        allAchievements.Add(new Achievement
        {
            id = "level_master",
            name = "Level Master",
            description = "Reach level 5",
            icon = "🌟",
            category = AchievementCategory.Level,
            targetValue = 5,
            rewardType = AchievementRewardType.Score,
            rewardValue = 400,
            isUnlocked = false
        });
        
        // Time-based achievements
        allAchievements.Add(new Achievement
        {
            id = "speed_demon",
            name = "Speed Demon",
            description = "Place 5 objects in 10 seconds",
            icon = "⚡",
            category = AchievementCategory.Speed,
            targetValue = 5,
            rewardType = AchievementRewardType.Score,
            rewardValue = 150,
            isUnlocked = false
        });
        
        allAchievements.Add(new Achievement
        {
            id = "lightning_fast",
            name = "Lightning Fast",
            description = "Place 10 objects in 20 seconds",
            icon = "🌩️",
            category = AchievementCategory.Speed,
            targetValue = 10,
            rewardType = AchievementRewardType.Score,
            rewardValue = 300,
            isUnlocked = false
        });
        
        // Special achievements
        allAchievements.Add(new Achievement
        {
            id = "perfectionist",
            name = "Perfectionist",
            description = "Place 5 objects perfectly on detected planes",
            icon = "🎯",
            category = AchievementCategory.Special,
            targetValue = 5,
            rewardType = AchievementRewardType.Score,
            rewardValue = 200,
            isUnlocked = false
        });
        
        allAchievements.Add(new Achievement
        {
            id = "architect",
            name = "Architect",
            description = "Create a line formation with 5 objects",
            icon = "📐",
            category = AchievementCategory.Special,
            targetValue = 1,
            rewardType = AchievementRewardType.Score,
            rewardValue = 500,
            isUnlocked = false
        });
        
        allAchievements.Add(new Achievement
        {
            id = "circle_master",
            name = "Circle Master",
            description = "Create a circle formation with 6 objects",
            icon = "⭕",
            category = AchievementCategory.Special,
            targetValue = 1,
            rewardType = AchievementRewardType.Score,
            rewardValue = 750,
            isUnlocked = false
        });
        
        // Game mode achievements
        allAchievements.Add(new Achievement
        {
            id = "mode_explorer",
            name = "Mode Explorer",
            description = "Play all game modes",
            icon = "🎮",
            category = AchievementCategory.GameMode,
            targetValue = 5,
            rewardType = AchievementRewardType.Score,
            rewardValue = 300,
            isUnlocked = false
        });
        
        allAchievements.Add(new Achievement
        {
            id = "time_attack_master",
            name = "Time Attack Master",
            description = "Complete Time Attack mode",
            icon = "⏰",
            category = AchievementCategory.GameMode,
            targetValue = 1,
            rewardType = AchievementRewardType.Score,
            rewardValue = 200,
            isUnlocked = false
        });
        
        // Collection achievements
        allAchievements.Add(new Achievement
        {
            id = "collector",
            name = "Collector",
            description = "Unlock 10 achievements",
            icon = "🏅",
            category = AchievementCategory.Collection,
            targetValue = 10,
            rewardType = AchievementRewardType.Score,
            rewardValue = 1000,
            isUnlocked = false
        });
        
        allAchievements.Add(new Achievement
        {
            id = "achievement_hunter",
            name = "Achievement Hunter",
            description = "Unlock all achievements",
            icon = "👑",
            category = AchievementCategory.Collection,
            targetValue = allAchievements.Count,
            rewardType = AchievementRewardType.Score,
            rewardValue = 5000,
            isUnlocked = false
        });
    }
    
    /// <summary>
    /// Checks all achievements and returns newly unlocked ones
    /// </summary>
    /// <param name="gameManager">Reference to the game manager</param>
    /// <returns>List of newly unlocked achievements</returns>
    public List<Achievement> CheckAchievements(ARGameManager gameManager)
    {
        List<Achievement> newlyUnlocked = new List<Achievement>();
        
        if (!enableAchievements || gameManager == null)
            return newlyUnlocked;
        
        foreach (Achievement achievement in allAchievements)
        {
            if (achievement.isUnlocked || unlockedAchievements.Contains(achievement))
                continue;
            
            bool shouldUnlock = false;
            int currentProgress = 0;
            
            // Check achievement based on category
            switch (achievement.category)
            {
                case AchievementCategory.Score:
                    currentProgress = gameManager.CurrentScore;
                    shouldUnlock = currentProgress >= achievement.targetValue;
                    break;
                    
                case AchievementCategory.Placement:
                    currentProgress = gameManager.GameData.totalObjectsPlaced;
                    shouldUnlock = currentProgress >= achievement.targetValue;
                    break;
                    
                case AchievementCategory.Combo:
                    currentProgress = gameManager.GameData.maxCombo;
                    shouldUnlock = currentProgress >= achievement.targetValue;
                    break;
                    
                case AchievementCategory.Level:
                    currentProgress = gameManager.CurrentLevel;
                    shouldUnlock = currentProgress >= achievement.targetValue;
                    break;
                    
                case AchievementCategory.Speed:
                    currentProgress = gameManager.GameData.fastestPlacement;
                    shouldUnlock = currentProgress >= achievement.targetValue;
                    break;
                    
                case AchievementCategory.Special:
                    currentProgress = gameManager.GameData.specialFormations;
                    shouldUnlock = currentProgress >= achievement.targetValue;
                    break;
                    
                case AchievementCategory.GameMode:
                    currentProgress = gameManager.GameData.gameModesPlayed;
                    shouldUnlock = currentProgress >= achievement.targetValue;
                    break;
                    
                case AchievementCategory.Collection:
                    currentProgress = unlockedAchievements.Count;
                    shouldUnlock = currentProgress >= achievement.targetValue;
                    break;
            }
            
            // Update progress
            achievement.currentProgress = currentProgress;
            OnAchievementProgress?.Invoke(achievement);
            
            // Unlock if condition is met
            if (shouldUnlock)
            {
                achievement.isUnlocked = true;
                unlockedAchievements.Add(achievement);
                newlyUnlocked.Add(achievement);
                
                // Apply reward
                ApplyAchievementReward(achievement, gameManager);
                
                // Fire event
                OnAchievementUnlocked?.Invoke(achievement);
                
                Debug.Log($"Achievement unlocked: {achievement.name}!");
            }
        }
        
        return newlyUnlocked;
    }
    
    /// <summary>
    /// Applies the reward for an unlocked achievement
    /// </summary>
    /// <param name="achievement">The unlocked achievement</param>
    /// <param name="gameManager">Reference to the game manager</param>
    private void ApplyAchievementReward(Achievement achievement, ARGameManager gameManager)
    {
        switch (achievement.rewardType)
        {
            case AchievementRewardType.Score:
                gameManager.AddScore(achievement.rewardValue);
                break;
                
            case AchievementRewardType.Life:
                // Add extra life (if game supports it)
                break;
                
            case AchievementRewardType.PowerUp:
                // Apply power-up (if game supports it)
                break;
        }
        
        Debug.Log($"Applied reward: {achievement.rewardValue} {achievement.rewardType}");
    }
    
    /// <summary>
    /// Gets all achievements
    /// </summary>
    /// <returns>List of all achievements</returns>
    public List<Achievement> GetAllAchievements()
    {
        return new List<Achievement>(allAchievements);
    }
    
    /// <summary>
    /// Gets unlocked achievements
    /// </summary>
    /// <returns>List of unlocked achievements</returns>
    public List<Achievement> GetUnlockedAchievements()
    {
        return new List<Achievement>(unlockedAchievements);
    }
    
    /// <summary>
    /// Gets achievements by category
    /// </summary>
    /// <param name="category">Achievement category</param>
    /// <returns>List of achievements in the category</returns>
    public List<Achievement> GetAchievementsByCategory(AchievementCategory category)
    {
        return allAchievements.FindAll(a => a.category == category);
    }
    
    /// <summary>
    /// Gets achievement progress percentage
    /// </summary>
    /// <param name="achievement">Achievement to check</param>
    /// <returns>Progress percentage (0-100)</returns>
    public float GetAchievementProgress(Achievement achievement)
    {
        if (achievement.isUnlocked)
            return 100f;
        
        return Mathf.Clamp01((float)achievement.currentProgress / achievement.targetValue) * 100f;
    }
    
    /// <summary>
    /// Saves unlocked achievements to persistent storage
    /// </summary>
    public void SaveUnlockedAchievements()
    {
        List<string> unlockedIds = new List<string>();
        foreach (Achievement achievement in unlockedAchievements)
        {
            unlockedIds.Add(achievement.id);
        }
        
        string jsonData = JsonUtility.ToJson(new AchievementSaveData { unlockedIds = unlockedIds });
        PlayerPrefs.SetString("UnlockedAchievements", jsonData);
        PlayerPrefs.Save();
        
        Debug.Log("Achievements saved!");
    }
    
    /// <summary>
    /// Loads unlocked achievements from persistent storage
    /// </summary>
    public void LoadUnlockedAchievements()
    {
        if (PlayerPrefs.HasKey("UnlockedAchievements"))
        {
            string jsonData = PlayerPrefs.GetString("UnlockedAchievements");
            AchievementSaveData saveData = JsonUtility.FromJson<AchievementSaveData>(jsonData);
            
            unlockedAchievements.Clear();
            foreach (string id in saveData.unlockedIds)
            {
                Achievement achievement = allAchievements.Find(a => a.id == id);
                if (achievement != null)
                {
                    achievement.isUnlocked = true;
                    unlockedAchievements.Add(achievement);
                }
            }
            
            Debug.Log($"Loaded {unlockedAchievements.Count} unlocked achievements");
        }
    }
    
    /// <summary>
    /// Resets all achievements (for testing)
    /// </summary>
    public void ResetAllAchievements()
    {
        foreach (Achievement achievement in allAchievements)
        {
            achievement.isUnlocked = false;
            achievement.currentProgress = 0;
        }
        
        unlockedAchievements.Clear();
        PlayerPrefs.DeleteKey("UnlockedAchievements");
        
        Debug.Log("All achievements reset!");
    }
    
    /// <summary>
    /// Unlocks a specific achievement (for testing)
    /// </summary>
    /// <param name="achievementId">ID of the achievement to unlock</param>
    public void UnlockAchievement(string achievementId)
    {
        Achievement achievement = allAchievements.Find(a => a.id == achievementId);
        if (achievement != null && !achievement.isUnlocked)
        {
            achievement.isUnlocked = true;
            unlockedAchievements.Add(achievement);
            OnAchievementUnlocked?.Invoke(achievement);
            
            Debug.Log($"Achievement unlocked: {achievement.name}");
        }
    }
}

/// <summary>
/// Achievement data structure
/// </summary>
[System.Serializable]
public class Achievement
{
    public string id;
    public string name;
    public string description;
    public string icon;
    public AchievementCategory category;
    public int targetValue;
    public int currentProgress;
    public AchievementRewardType rewardType;
    public int rewardValue;
    public bool isUnlocked;
    public DateTime unlockDate;
}

/// <summary>
/// Achievement categories
/// </summary>
public enum AchievementCategory
{
    Score,
    Placement,
    Combo,
    Level,
    Speed,
    Special,
    GameMode,
    Collection
}

/// <summary>
/// Achievement reward types
/// </summary>
public enum AchievementRewardType
{
    Score,
    Life,
    PowerUp
}

/// <summary>
/// Achievement save data structure
/// </summary>
[System.Serializable]
public class AchievementSaveData
{
    public List<string> unlockedIds;
}