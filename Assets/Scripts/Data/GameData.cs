using UnityEngine;
using System;
using System.Collections.Generic;

/// <summary>
/// Game data structure for persistent storage.
/// Contains all player progress, statistics, and unlocked content.
/// </summary>
[System.Serializable]
public class GameData
{
    [Header("Player Statistics")]
    public int totalGamesPlayed = 0;
    public int totalScore = 0;
    public int highScore = 0;
    public int totalObjectsPlaced = 0;
    public int totalPlayTime = 0; // in seconds
    
    [Header("Current Game State")]
    public int currentScore = 0;
    public int currentLevel = 1;
    public int currentLives = 3;
    public float currentTime = 60f;
    
    [Header("Achievement Data")]
    public List<Achievement> unlockedAchievements = new List<Achievement>();
    public int totalAchievementsUnlocked = 0;
    
    [Header("Game Mode Statistics")]
    public int gameModesPlayed = 0;
    public Dictionary<string, int> gameModeStats = new Dictionary<string, int>();
    public string favoriteGameMode = "FreePlay";
    
    [Header("Performance Statistics")]
    public int maxCombo = 0;
    public int fastestPlacement = 0; // objects placed in 10 seconds
    public int specialFormations = 0; // line/circle formations created
    public int perfectPlacements = 0; // objects placed on detected planes
    
    [Header("Session Data")]
    public DateTime lastPlayDate = DateTime.Now;
    public int currentSessionScore = 0;
    public int currentSessionObjects = 0;
    public float currentSessionTime = 0f;
    
    [Header("Settings")]
    public bool soundEnabled = true;
    public bool musicEnabled = true;
    public float soundVolume = 1f;
    public float musicVolume = 0.7f;
    public bool vibrationEnabled = true;
    public bool showTutorial = true;
    
    [Header("Unlockables")]
    public List<string> unlockedObjects = new List<string>();
    public List<string> unlockedThemes = new List<string>();
    public List<string> unlockedEffects = new List<string>();
    
    [Header("Daily Challenges")]
    public DateTime lastDailyChallenge = DateTime.MinValue;
    public int dailyChallengeStreak = 0;
    public int dailyChallengesCompleted = 0;
    public List<DailyChallenge> completedDailyChallenges = new List<DailyChallenge>();
    
    [Header("Leaderboard Data")]
    public int weeklyScore = 0;
    public int monthlyScore = 0;
    public int allTimeRank = 0;
    public int weeklyRank = 0;
    public int monthlyRank = 0;
    
    /// <summary>
    /// Constructor with default values
    /// </summary>
    public GameData()
    {
        InitializeDefaultValues();
    }
    
    /// <summary>
    /// Initializes default values for new players
    /// </summary>
    private void InitializeDefaultValues()
    {
        // Initialize default unlocked objects
        unlockedObjects.Add("Cube");
        unlockedObjects.Add("Sphere");
        
        // Initialize default themes
        unlockedThemes.Add("Default");
        
        // Initialize default effects
        unlockedEffects.Add("Basic");
        
        // Initialize game mode stats
        gameModeStats["FreePlay"] = 0;
        gameModeStats["TimeAttack"] = 0;
        gameModeStats["Precision"] = 0;
        gameModeStats["Combo"] = 0;
        gameModeStats["Survival"] = 0;
    }
    
    /// <summary>
    /// Updates statistics after a game session
    /// </summary>
    /// <param name="score">Final score</param>
    /// <param name="objectsPlaced">Objects placed</param>
    /// <param name="playTime">Play time in seconds</param>
    /// <param name="gameMode">Game mode played</param>
    public void UpdateSessionStats(int score, int objectsPlaced, float playTime, string gameMode)
    {
        // Update totals
        totalScore += score;
        totalObjectsPlaced += objectsPlaced;
        totalPlayTime += Mathf.RoundToInt(playTime);
        
        // Update high score
        if (score > highScore)
        {
            highScore = score;
        }
        
        // Update game mode stats
        if (gameModeStats.ContainsKey(gameMode))
        {
            gameModeStats[gameMode]++;
        }
        else
        {
            gameModeStats[gameMode] = 1;
        }
        
        // Update favorite game mode
        UpdateFavoriteGameMode();
        
        // Update session data
        currentSessionScore = score;
        currentSessionObjects = objectsPlaced;
        currentSessionTime = playTime;
        lastPlayDate = DateTime.Now;
        
        // Update daily challenge data
        UpdateDailyChallengeData();
    }
    
    /// <summary>
    /// Updates the favorite game mode based on play frequency
    /// </summary>
    private void UpdateFavoriteGameMode()
    {
        string mostPlayed = "FreePlay";
        int maxPlays = 0;
        
        foreach (var kvp in gameModeStats)
        {
            if (kvp.Value > maxPlays)
            {
                maxPlays = kvp.Value;
                mostPlayed = kvp.Key;
            }
        }
        
        favoriteGameMode = mostPlayed;
    }
    
    /// <summary>
    /// Updates daily challenge data
    /// </summary>
    private void UpdateDailyChallengeData()
    {
        DateTime today = DateTime.Today;
        
        if (lastDailyChallenge.Date == today)
        {
            // Already completed today's challenge
            return;
        }
        else if (lastDailyChallenge.Date == today.AddDays(-1))
        {
            // Continuing streak
            dailyChallengeStreak++;
        }
        else
        {
            // Streak broken
            dailyChallengeStreak = 1;
        }
        
        lastDailyChallenge = today;
        dailyChallengesCompleted++;
    }
    
    /// <summary>
    /// Updates performance statistics
    /// </summary>
    /// <param name="combo">Current combo</param>
    /// <param name="fastPlacement">Fast placement count</param>
    /// <param name="formations">Special formations created</param>
    /// <param name="perfect">Perfect placements</param>
    public void UpdatePerformanceStats(int combo, int fastPlacement, int formations, int perfect)
    {
        if (combo > maxCombo)
            maxCombo = combo;
        
        if (fastPlacement > fastestPlacement)
            fastestPlacement = fastPlacement;
        
        specialFormations += formations;
        perfectPlacements += perfect;
    }
    
    /// <summary>
    /// Unlocks a new object
    /// </summary>
    /// <param name="objectName">Name of the object to unlock</param>
    public void UnlockObject(string objectName)
    {
        if (!unlockedObjects.Contains(objectName))
        {
            unlockedObjects.Add(objectName);
            Debug.Log($"Unlocked new object: {objectName}");
        }
    }
    
    /// <summary>
    /// Unlocks a new theme
    /// </summary>
    /// <param name="themeName">Name of the theme to unlock</param>
    public void UnlockTheme(string themeName)
    {
        if (!unlockedThemes.Contains(themeName))
        {
            unlockedThemes.Add(themeName);
            Debug.Log($"Unlocked new theme: {themeName}");
        }
    }
    
    /// <summary>
    /// Unlocks a new effect
    /// </summary>
    /// <param name="effectName">Name of the effect to unlock</param>
    public void UnlockEffect(string effectName)
    {
        if (!unlockedEffects.Contains(effectName))
        {
            unlockedEffects.Add(effectName);
            Debug.Log($"Unlocked new effect: {effectName}");
        }
    }
    
    /// <summary>
    /// Checks if an object is unlocked
    /// </summary>
    /// <param name="objectName">Name of the object to check</param>
    /// <returns>True if unlocked</returns>
    public bool IsObjectUnlocked(string objectName)
    {
        return unlockedObjects.Contains(objectName);
    }
    
    /// <summary>
    /// Checks if a theme is unlocked
    /// </summary>
    /// <param name="themeName">Name of the theme to check</param>
    /// <returns>True if unlocked</returns>
    public bool IsThemeUnlocked(string themeName)
    {
        return unlockedThemes.Contains(themeName);
    }
    
    /// <summary>
    /// Checks if an effect is unlocked
    /// </summary>
    /// <param name="effectName">Name of the effect to check</param>
    /// <returns>True if unlocked</returns>
    public bool IsEffectUnlocked(string effectName)
    {
        return unlockedEffects.Contains(effectName);
    }
    
    /// <summary>
    /// Gets the total number of unlocked items
    /// </summary>
    /// <returns>Total unlocked items count</returns>
    public int GetTotalUnlockedItems()
    {
        return unlockedObjects.Count + unlockedThemes.Count + unlockedEffects.Count;
    }
    
    /// <summary>
    /// Gets player level based on total score
    /// </summary>
    /// <returns>Player level</returns>
    public int GetPlayerLevel()
    {
        return Mathf.FloorToInt(totalScore / 1000f) + 1;
    }
    
    /// <summary>
    /// Gets experience points for current level
    /// </summary>
    /// <returns>Experience points</returns>
    public int GetCurrentLevelXP()
    {
        return totalScore % 1000;
    }
    
    /// <summary>
    /// Gets experience points needed for next level
    /// </summary>
    /// <returns>Experience points needed</returns>
    public int GetXPNeededForNextLevel()
    {
        return 1000 - GetCurrentLevelXP();
    }
    
    /// <summary>
    /// Gets play time in hours
    /// </summary>
    /// <returns>Play time in hours</returns>
    public float GetPlayTimeInHours()
    {
        return totalPlayTime / 3600f;
    }
    
    /// <summary>
    /// Gets average score per game
    /// </summary>
    /// <returns>Average score</returns>
    public float GetAverageScore()
    {
        return totalGamesPlayed > 0 ? (float)totalScore / totalGamesPlayed : 0f;
    }
    
    /// <summary>
    /// Gets average objects placed per game
    /// </summary>
    /// <returns>Average objects placed</returns>
    public float GetAverageObjectsPlaced()
    {
        return totalGamesPlayed > 0 ? (float)totalObjectsPlaced / totalGamesPlayed : 0f;
    }
    
    /// <summary>
    /// Gets accuracy percentage (perfect placements / total placements)
    /// </summary>
    /// <returns>Accuracy percentage</returns>
    public float GetAccuracyPercentage()
    {
        return totalObjectsPlaced > 0 ? (float)perfectPlacements / totalObjectsPlaced * 100f : 0f;
    }
    
    /// <summary>
    /// Resets all data (for testing)
    /// </summary>
    public void ResetAllData()
    {
        totalGamesPlayed = 0;
        totalScore = 0;
        highScore = 0;
        totalObjectsPlaced = 0;
        totalPlayTime = 0;
        currentScore = 0;
        currentLevel = 1;
        currentLives = 3;
        currentTime = 60f;
        unlockedAchievements.Clear();
        totalAchievementsUnlocked = 0;
        gameModesPlayed = 0;
        gameModeStats.Clear();
        favoriteGameMode = "FreePlay";
        maxCombo = 0;
        fastestPlacement = 0;
        specialFormations = 0;
        perfectPlacements = 0;
        lastPlayDate = DateTime.Now;
        currentSessionScore = 0;
        currentSessionObjects = 0;
        currentSessionTime = 0f;
        lastDailyChallenge = DateTime.MinValue;
        dailyChallengeStreak = 0;
        dailyChallengesCompleted = 0;
        completedDailyChallenges.Clear();
        weeklyScore = 0;
        monthlyScore = 0;
        allTimeRank = 0;
        weeklyRank = 0;
        monthlyRank = 0;
        
        InitializeDefaultValues();
        
        Debug.Log("All game data reset!");
    }
    
    /// <summary>
    /// Creates a summary of player statistics
    /// </summary>
    /// <returns>Statistics summary string</returns>
    public string GetStatisticsSummary()
    {
        return $"Player Level: {GetPlayerLevel()}\n" +
               $"Total Score: {totalScore:N0}\n" +
               $"High Score: {highScore:N0}\n" +
               $"Games Played: {totalGamesPlayed}\n" +
               $"Objects Placed: {totalObjectsPlaced}\n" +
               $"Play Time: {GetPlayTimeInHours():F1} hours\n" +
               $"Achievements: {totalAchievementsUnlocked}\n" +
               $"Max Combo: {maxCombo}\n" +
               $"Accuracy: {GetAccuracyPercentage():F1}%";
    }
}

/// <summary>
/// Daily challenge data structure
/// </summary>
[System.Serializable]
public class DailyChallenge
{
    public string id;
    public string name;
    public string description;
    public int targetValue;
    public int reward;
    public DateTime date;
    public bool completed;
}

/// <summary>
/// Leaderboard entry data structure
/// </summary>
[System.Serializable]
public class LeaderboardEntry
{
    public string playerName;
    public int score;
    public int rank;
    public DateTime date;
    public string gameMode;
}