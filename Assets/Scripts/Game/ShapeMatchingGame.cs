using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System;

/// <summary>
/// Shape matching game where players must place objects in their corresponding target shapes.
/// Correct matches give points, incorrect matches lose points.
/// </summary>
public class ShapeMatchingGame : MonoBehaviour
{
    [Header("Game Settings")]
    [SerializeField] private float targetGenerationInterval = 5f;
    [SerializeField] private int correctMatchPoints = 10;
    [SerializeField] private int incorrectMatchPenalty = -5;
    [SerializeField] private int maxTargetsOnScreen = 3;
    [SerializeField] private float targetLifetime = 15f;
    
    [Header("Target Shapes")]
    [SerializeField] private GameObject circleTargetPrefab;
    [SerializeField] private GameObject triangleTargetPrefab;
    [SerializeField] private GameObject squareTargetPrefab;
    
    [Header("Object Types")]
    [SerializeField] private GameObject circleObjectPrefab;
    [SerializeField] private GameObject triangleObjectPrefab;
    [SerializeField] private GameObject squareObjectPrefab;
    
    [Header("UI References")]
    [SerializeField] private Text currentTargetText;
    [SerializeField] private Text scoreText;
    [SerializeField] private Text streakText;
    [SerializeField] private Image targetShapeImage;
    [SerializeField] private Slider progressBar;
    [SerializeField] private GameObject correctMatchEffect;
    [SerializeField] private GameObject incorrectMatchEffect;
    
    [Header("Audio")]
    [SerializeField] private AudioClip correctMatchSound;
    [SerializeField] private AudioClip incorrectMatchSound;
    [SerializeField] private AudioClip newTargetSound;
    [SerializeField] private AudioClip streakSound;
    [SerializeField] private AudioClip levelCompleteSound;
    
    [Header("Visual Effects")]
    [SerializeField] private ParticleSystem correctParticles;
    [SerializeField] private ParticleSystem incorrectParticles;
    [SerializeField] private ParticleSystem streakParticles;
    [SerializeField] private Color correctColor = Color.green;
    [SerializeField] private Color incorrectColor = Color.red;
    
    // Game State
    private ShapeType currentTargetShape;
    private int currentScore = 0;
    private int currentStreak = 0;
    private int bestStreak = 0;
    private int correctMatches = 0;
    private int incorrectMatches = 0;
    private bool isGameActive = true;
    
    // Target Management
    private List<GameObject> activeTargets = new List<GameObject>();
    private List<GameObject> placedObjects = new List<GameObject>();
    private Dictionary<ShapeType, GameObject> targetPrefabs;
    private Dictionary<ShapeType, GameObject> objectPrefabs;
    private Dictionary<ShapeType, Sprite> shapeSprites;
    
    // Events
    public static event Action<ShapeType> OnNewTargetGenerated;
    public static event Action<bool, ShapeType> OnMatchResult;
    public static event Action<int> OnScoreChanged;
    public static event Action<int> OnStreakChanged;
    public static event Action<int> OnLevelComplete;
    
    public enum ShapeType
    {
        Circle,
        Triangle,
        Square
    }
    
    void Start()
    {
        InitializeGame();
        SetupDictionaries();
        StartCoroutine(GenerateTargets());
    }
    
    void Update()
    {
        if (isGameActive)
        {
            UpdateUI();
            CheckTargetLifetime();
        }
    }
    
    /// <summary>
    /// Initializes the shape matching game
    /// </summary>
    private void InitializeGame()
    {
        currentScore = 0;
        currentStreak = 0;
        bestStreak = 0;
        correctMatches = 0;
        incorrectMatches = 0;
        isGameActive = true;
        
        // Generate first target
        GenerateNewTarget();
        
        Debug.Log("[ShapeMatchingGame] Game initialized");
    }
    
    /// <summary>
    /// Sets up prefab and sprite dictionaries
    /// </summary>
    private void SetupDictionaries()
    {
        targetPrefabs = new Dictionary<ShapeType, GameObject>
        {
            { ShapeType.Circle, circleTargetPrefab },
            { ShapeType.Triangle, triangleTargetPrefab },
            { ShapeType.Square, squareTargetPrefab }
        };
        
        objectPrefabs = new Dictionary<ShapeType, GameObject>
        {
            { ShapeType.Circle, circleObjectPrefab },
            { ShapeType.Triangle, triangleObjectPrefab },
            { ShapeType.Square, squareObjectPrefab }
        };
        
        // Load shape sprites (you'll need to assign these in the inspector)
        shapeSprites = new Dictionary<ShapeType, Sprite>();
        // shapeSprites[ShapeType.Circle] = circleSprite;
        // shapeSprites[ShapeType.Triangle] = triangleSprite;
        // shapeSprites[ShapeType.Square] = squareSprite;
    }
    
    /// <summary>
    /// Generates new targets at regular intervals
    /// </summary>
    private IEnumerator GenerateTargets()
    {
        while (isGameActive)
        {
            yield return new WaitForSeconds(targetGenerationInterval);
            
            if (activeTargets.Count < maxTargetsOnScreen)
            {
                GenerateNewTarget();
            }
        }
    }
    
    /// <summary>
    /// Generates a new random target shape
    /// </summary>
    private void GenerateNewTarget()
    {
        // Generate random shape
        Array shapeTypes = Enum.GetValues(typeof(ShapeType));
        currentTargetShape = (ShapeType)shapeTypes.GetValue(UnityEngine.Random.Range(0, shapeTypes.Length));
        
        // Create target on a random plane
        CreateTargetOnPlane(currentTargetShape);
        
        // Update UI
        UpdateTargetDisplay();
        
        // Play sound
        PlaySound(newTargetSound);
        
        // Fire event
        OnNewTargetGenerated?.Invoke(currentTargetShape);
        
        Debug.Log($"New target generated: {currentTargetShape}");
    }
    
    /// <summary>
    /// Creates a target shape on a detected plane
    /// </summary>
    /// <param name="shapeType">Type of shape to create</param>
    private void CreateTargetOnPlane(ShapeType shapeType)
    {
        // Find AR plane manager
        ARPlaneManager planeManager = FindObjectOfType<ARPlaneManager>();
        if (planeManager == null)
        {
            Debug.LogWarning("[ShapeMatchingGame] AR Plane Manager not found!");
            return;
        }
        
        // Get a random plane
        var planes = new List<ARPlane>();
        foreach (var plane in planeManager.trackables)
        {
            planes.Add(plane);
        }
        
        if (planes.Count == 0)
        {
            Debug.LogWarning("[ShapeMatchingGame] No planes detected!");
            return;
        }
        
        // Select random plane
        ARPlane selectedPlane = planes[UnityEngine.Random.Range(0, planes.Count)];
        
        // Generate random position on plane
        Vector3 planeCenter = selectedPlane.transform.position;
        Vector3 planeSize = selectedPlane.size;
        
        float randomX = UnityEngine.Random.Range(-planeSize.x / 2, planeSize.x / 2);
        float randomZ = UnityEngine.Random.Range(-planeSize.z / 2, planeSize.z / 2);
        
        Vector3 targetPosition = planeCenter + new Vector3(randomX, 0.01f, randomZ);
        
        // Create target
        GameObject targetPrefab = targetPrefabs[shapeType];
        if (targetPrefab != null)
        {
            GameObject target = Instantiate(targetPrefab, targetPosition, selectedPlane.transform.rotation);
            target.transform.SetParent(selectedPlane.transform);
            
            // Add target component
            ShapeTarget targetComponent = target.GetComponent<ShapeTarget>();
            if (targetComponent == null)
            {
                targetComponent = target.AddComponent<ShapeTarget>();
            }
            
            targetComponent.Initialize(shapeType, targetLifetime);
            targetComponent.OnTargetExpired += OnTargetExpired;
            
            activeTargets.Add(target);
            
            // Start lifetime countdown
            StartCoroutine(DestroyTargetAfterTime(target, targetLifetime));
        }
    }
    
    /// <summary>
    /// Destroys target after specified time
    /// </summary>
    /// <param name="target">Target to destroy</param>
    /// <param name="lifetime">Lifetime in seconds</param>
    private IEnumerator DestroyTargetAfterTime(GameObject target, float lifetime)
    {
        yield return new WaitForSeconds(lifetime);
        
        if (target != null && activeTargets.Contains(target))
        {
            activeTargets.Remove(target);
            Destroy(target);
        }
    }
    
    /// <summary>
    /// Handles object placement and matching
    /// </summary>
    /// <param name="placedObject">The object that was placed</param>
    /// <param name="placementPosition">Position where object was placed</param>
    public void OnObjectPlaced(GameObject placedObject, Vector3 placementPosition)
    {
        if (!isGameActive) return;
        
        // Determine object type
        ShapeType objectType = GetObjectType(placedObject);
        
        // Check if placed on a target
        ShapeTarget target = GetTargetAtPosition(placementPosition);
        
        if (target != null)
        {
            // Check if match is correct
            bool isCorrectMatch = (objectType == target.ShapeType);
            
            if (isCorrectMatch)
            {
                HandleCorrectMatch(target, placedObject);
            }
            else
            {
                HandleIncorrectMatch(target, placedObject);
            }
            
            // Remove target
            activeTargets.Remove(target.gameObject);
            Destroy(target.gameObject);
        }
        else
        {
            // Placed object but not on target - neutral placement
            HandleNeutralPlacement(placedObject);
        }
        
        // Add to placed objects list
        placedObjects.Add(placedObject);
    }
    
    /// <summary>
    /// Gets the shape type of a placed object
    /// </summary>
    /// <param name="obj">Object to check</param>
    /// <returns>Shape type of the object</returns>
    private ShapeType GetObjectType(GameObject obj)
    {
        // Check object name or tag to determine type
        string objectName = obj.name.ToLower();
        
        if (objectName.Contains("circle") || objectName.Contains("sphere"))
            return ShapeType.Circle;
        else if (objectName.Contains("triangle") || objectName.Contains("pyramid"))
            return ShapeType.Triangle;
        else if (objectName.Contains("square") || objectName.Contains("cube"))
            return ShapeType.Square;
        
        // Default fallback
        return ShapeType.Circle;
    }
    
    /// <summary>
    /// Gets target at specified position
    /// </summary>
    /// <param name="position">Position to check</param>
    /// <returns>Target at position, or null if none</returns>
    private ShapeTarget GetTargetAtPosition(Vector3 position)
    {
        float detectionRadius = 0.5f; // Adjust based on your target size
        
        foreach (GameObject target in activeTargets)
        {
            if (target != null)
            {
                float distance = Vector3.Distance(position, target.transform.position);
                if (distance <= detectionRadius)
                {
                    return target.GetComponent<ShapeTarget>();
                }
            }
        }
        
        return null;
    }
    
    /// <summary>
    /// Handles correct match
    /// </summary>
    /// <param name="target">Target that was matched</param>
    /// <param name="object">Object that was placed</param>
    private void HandleCorrectMatch(ShapeTarget target, GameObject placedObject)
    {
        // Update score and streak
        currentScore += correctMatchPoints;
        currentStreak++;
        correctMatches++;
        
        if (currentStreak > bestStreak)
        {
            bestStreak = currentStreak;
        }
        
        // Visual feedback
        ShowCorrectMatchEffect(target.transform.position);
        PlayParticles(correctParticles, target.transform.position);
        
        // Audio feedback
        if (currentStreak > 1)
        {
            PlaySound(streakSound);
            PlayParticles(streakParticles, target.transform.position);
        }
        else
        {
            PlaySound(correctMatchSound);
        }
        
        // Fire events
        OnMatchResult?.Invoke(true, target.ShapeType);
        OnScoreChanged?.Invoke(currentScore);
        OnStreakChanged?.Invoke(currentStreak);
        
        // Check for level completion
        CheckLevelCompletion();
        
        Debug.Log($"Correct match! Score: {currentScore}, Streak: {currentStreak}");
    }
    
    /// <summary>
    /// Handles incorrect match
    /// </summary>
    /// <param name="target">Target that was matched</param>
    /// <param name="object">Object that was placed</param>
    private void HandleIncorrectMatch(ShapeTarget target, GameObject placedObject)
    {
        // Update score and reset streak
        currentScore += incorrectMatchPenalty;
        currentStreak = 0;
        incorrectMatches++;
        
        // Ensure score doesn't go below 0
        currentScore = Mathf.Max(0, currentScore);
        
        // Visual feedback
        ShowIncorrectMatchEffect(target.transform.position);
        PlayParticles(incorrectParticles, target.transform.position);
        
        // Audio feedback
        PlaySound(incorrectMatchSound);
        
        // Fire events
        OnMatchResult?.Invoke(false, target.ShapeType);
        OnScoreChanged?.Invoke(currentScore);
        OnStreakChanged?.Invoke(currentStreak);
        
        Debug.Log($"Incorrect match! Score: {currentScore}, Streak reset");
    }
    
    /// <summary>
    /// Handles neutral placement (not on target)
    /// </summary>
    /// <param name="placedObject">Object that was placed</param>
    private void HandleNeutralPlacement(GameObject placedObject)
    {
        // No score change for neutral placements
        Debug.Log("Object placed but not on target");
    }
    
    /// <summary>
    /// Shows correct match visual effect
    /// </summary>
    /// <param name="position">Position to show effect</param>
    private void ShowCorrectMatchEffect(Vector3 position)
    {
        if (correctMatchEffect != null)
        {
            GameObject effect = Instantiate(correctMatchEffect, position, Quaternion.identity);
            Destroy(effect, 2f);
        }
        
        // Screen flash effect
        StartCoroutine(ScreenFlash(correctColor));
    }
    
    /// <summary>
    /// Shows incorrect match visual effect
    /// </summary>
    /// <param name="position">Position to show effect</param>
    private void ShowIncorrectMatchEffect(Vector3 position)
    {
        if (incorrectMatchEffect != null)
        {
            GameObject effect = Instantiate(incorrectMatchEffect, position, Quaternion.identity);
            Destroy(effect, 2f);
        }
        
        // Screen flash effect
        StartCoroutine(ScreenFlash(incorrectColor));
    }
    
    /// <summary>
    /// Screen flash effect
    /// </summary>
    /// <param name="color">Flash color</param>
    private IEnumerator ScreenFlash(Color color)
    {
        // This would need to be implemented with a UI overlay
        // For now, just log the effect
        Debug.Log($"Screen flash: {color}");
        yield return new WaitForSeconds(0.1f);
    }
    
    /// <summary>
    /// Plays particle effect at position
    /// </summary>
    /// <param name="particles">Particle system to play</param>
    /// <param name="position">Position to play at</param>
    private void PlayParticles(ParticleSystem particles, Vector3 position)
    {
        if (particles != null)
        {
            particles.transform.position = position;
            particles.Play();
        }
    }
    
    /// <summary>
    /// Plays sound effect
    /// </summary>
    /// <param name="clip">Audio clip to play</param>
    private void PlaySound(AudioClip clip)
    {
        if (clip != null)
        {
            AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position);
        }
    }
    
    /// <summary>
    /// Updates target display UI
    /// </summary>
    private void UpdateTargetDisplay()
    {
        if (currentTargetText != null)
        {
            currentTargetText.text = $"Place: {currentTargetShape}";
        }
        
        if (targetShapeImage != null && shapeSprites.ContainsKey(currentTargetShape))
        {
            targetShapeImage.sprite = shapeSprites[currentTargetShape];
        }
    }
    
    /// <summary>
    /// Updates UI elements
    /// </summary>
    private void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {currentScore}";
        }
        
        if (streakText != null)
        {
            streakText.text = $"Streak: {currentStreak}";
        }
        
        if (progressBar != null)
        {
            // Update progress based on score or matches
            float progress = (float)correctMatches / (correctMatches + incorrectMatches + 1);
            progressBar.value = progress;
        }
    }
    
    /// <summary>
    /// Checks for level completion
    /// </summary>
    private void CheckLevelCompletion()
    {
        // Example: Complete level after 10 correct matches
        if (correctMatches >= 10)
        {
            CompleteLevel();
        }
    }
    
    /// <summary>
    /// Completes current level
    /// </summary>
    private void CompleteLevel()
    {
        PlaySound(levelCompleteSound);
        OnLevelComplete?.Invoke(currentScore);
        
        Debug.Log($"Level completed! Final score: {currentScore}");
        
        // Reset for next level
        correctMatches = 0;
        incorrectMatches = 0;
    }
    
    /// <summary>
    /// Checks target lifetime and removes expired targets
    /// </summary>
    private void CheckTargetLifetime()
    {
        for (int i = activeTargets.Count - 1; i >= 0; i--)
        {
            if (activeTargets[i] == null)
            {
                activeTargets.RemoveAt(i);
            }
        }
    }
    
    /// <summary>
    /// Handles target expiration
    /// </summary>
    /// <param name="target">Expired target</param>
    private void OnTargetExpired(ShapeTarget target)
    {
        if (activeTargets.Contains(target.gameObject))
        {
            activeTargets.Remove(target.gameObject);
        }
        
        // Generate new target to replace expired one
        GenerateNewTarget();
    }
    
    /// <summary>
    /// Gets current game statistics
    /// </summary>
    /// <returns>Game statistics</returns>
    public GameStatistics GetGameStatistics()
    {
        return new GameStatistics
        {
            score = currentScore,
            streak = currentStreak,
            bestStreak = bestStreak,
            correctMatches = correctMatches,
            incorrectMatches = incorrectMatches,
            accuracy = correctMatches + incorrectMatches > 0 ? (float)correctMatches / (correctMatches + incorrectMatches) : 0f
        };
    }
    
    /// <summary>
    /// Resets the game
    /// </summary>
    public void ResetGame()
    {
        // Clear all targets
        foreach (GameObject target in activeTargets)
        {
            if (target != null)
                Destroy(target);
        }
        activeTargets.Clear();
        
        // Clear all placed objects
        foreach (GameObject obj in placedObjects)
        {
            if (obj != null)
                Destroy(obj);
        }
        placedObjects.Clear();
        
        // Reset game state
        InitializeGame();
    }
    
    /// <summary>
    /// Pauses the game
    /// </summary>
    public void PauseGame()
    {
        isGameActive = false;
    }
    
    /// <summary>
    /// Resumes the game
    /// </summary>
    public void ResumeGame()
    {
        isGameActive = true;
    }
    
    // Public getters
    public ShapeType CurrentTargetShape => currentTargetShape;
    public int CurrentScore => currentScore;
    public int CurrentStreak => currentStreak;
    public int BestStreak => bestStreak;
    public bool IsGameActive => isGameActive;
}

/// <summary>
/// Shape target component
/// </summary>
public class ShapeTarget : MonoBehaviour
{
    public ShapeMatchingGame.ShapeType ShapeType { get; private set; }
    public float Lifetime { get; private set; }
    
    public event Action<ShapeTarget> OnTargetExpired;
    
    private float currentLifetime;
    
    public void Initialize(ShapeMatchingGame.ShapeType shapeType, float lifetime)
    {
        ShapeType = shapeType;
        Lifetime = lifetime;
        currentLifetime = lifetime;
    }
    
    void Update()
    {
        currentLifetime -= Time.deltaTime;
        
        if (currentLifetime <= 0)
        {
            OnTargetExpired?.Invoke(this);
        }
    }
}

/// <summary>
/// Game statistics structure
/// </summary>
[System.Serializable]
public struct GameStatistics
{
    public int score;
    public int streak;
    public int bestStreak;
    public int correctMatches;
    public int incorrectMatches;
    public float accuracy;
}