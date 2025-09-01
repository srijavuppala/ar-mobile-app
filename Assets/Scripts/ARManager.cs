using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

/// <summary>
/// Main AR manager that handles AR session lifecycle and configuration.
/// This script coordinates all AR-related components and manages the overall AR experience.
/// </summary>
public class ARManager : MonoBehaviour
{
    [Header("AR Components")]
    [SerializeField] private ARSession arSession;
    [SerializeField] private ARSessionOrigin arSessionOrigin;
    [SerializeField] private ARPlaneManager arPlaneManager;
    [SerializeField] private ARRaycastManager arRaycastManager;
    
    [Header("Plane Detection Settings")]
    [SerializeField] private GameObject planePrefab;
    [SerializeField] private Material planeMaterial;
    [SerializeField] private bool showPlanes = true;
    [SerializeField] private PlaneDetectionMode planeDetectionMode = PlaneDetectionMode.Horizontal;
    
    [Header("Debug Settings")]
    [SerializeField] private bool enableDebugLogs = true;
    [SerializeField] private bool showPlaneBoundaries = true;
    
    [Header("Performance Settings")]
    [SerializeField] private int maxPlanes = 20;
    [SerializeField] private float planeUpdateInterval = 0.1f;
    
    private bool isARSessionActive = false;
    private float lastPlaneUpdateTime = 0f;
    
    void Start()
    {
        InitializeAR();
        SetupPlaneDetection();
    }
    
    void Update()
    {
        UpdatePlaneVisibility();
        CheckARSessionStatus();
    }
    
    /// <summary>
    /// Initializes AR components and session
    /// </summary>
    private void InitializeAR()
    {
        // Find AR components if not assigned
        if (arSession == null)
            arSession = FindObjectOfType<ARSession>();
        if (arSessionOrigin == null)
            arSessionOrigin = FindObjectOfType<ARSessionOrigin>();
        if (arPlaneManager == null)
            arPlaneManager = FindObjectOfType<ARPlaneManager>();
        if (arRaycastManager == null)
            arRaycastManager = FindObjectOfType<ARRaycastManager>();
        
        // Validate AR components
        if (arSession == null)
        {
            LogError("AR Session not found! Please add an AR Session to your scene.");
            return;
        }
        
        if (arSessionOrigin == null)
        {
            LogError("AR Session Origin not found! Please add an AR Session Origin to your scene.");
            return;
        }
        
        // Subscribe to AR session events
        if (arSession != null)
        {
            arSession.stateChanged += OnARSessionStateChanged;
        }
        
        LogInfo("AR Manager initialized successfully.");
    }
    
    /// <summary>
    /// Sets up plane detection configuration
    /// </summary>
    private void SetupPlaneDetection()
    {
        if (arPlaneManager == null)
        {
            LogError("AR Plane Manager not found!");
            return;
        }
        
        // Configure plane detection
        arPlaneManager.requestedDetectionMode = planeDetectionMode;
        
        // Set plane prefab if assigned
        if (planePrefab != null)
        {
            arPlaneManager.planePrefab = planePrefab;
        }
        
        // Configure plane material
        if (planeMaterial != null && planePrefab != null)
        {
            Renderer planeRenderer = planePrefab.GetComponent<Renderer>();
            if (planeRenderer != null)
            {
                planeRenderer.material = planeMaterial;
            }
        }
        
        LogInfo($"Plane detection configured: {planeDetectionMode}");
    }
    
    /// <summary>
    /// Updates plane visibility based on settings
    /// </summary>
    private void UpdatePlaneVisibility()
    {
        if (arPlaneManager == null || Time.time - lastPlaneUpdateTime < planeUpdateInterval)
            return;
        
        lastPlaneUpdateTime = Time.time;
        
        // Update visibility of all tracked planes
        foreach (var plane in arPlaneManager.trackables)
        {
            if (plane.gameObject != null)
            {
                plane.gameObject.SetActive(showPlanes);
            }
        }
    }
    
    /// <summary>
    /// Checks AR session status and logs relevant information
    /// </summary>
    private void CheckARSessionStatus()
    {
        if (arSession == null)
            return;
        
        bool wasActive = isARSessionActive;
        isARSessionActive = (arSession.state == ARSessionState.SessionTracking);
        
        if (wasActive != isARSessionActive)
        {
            if (isARSessionActive)
            {
                LogInfo("AR Session is now tracking!");
            }
            else
            {
                LogWarning($"AR Session state: {arSession.state}");
            }
        }
    }
    
    /// <summary>
    /// Handles AR session state changes
    /// </summary>
    /// <param name="stateChangeEvent">The state change event</param>
    private void OnARSessionStateChanged(ARSessionStateChangedEventArgs stateChangeEvent)
    {
        LogInfo($"AR Session state changed: {stateChangeEvent.state}");
        
        switch (stateChangeEvent.state)
        {
            case ARSessionState.SessionTracking:
                LogInfo("AR tracking is active!");
                break;
            case ARSessionState.SessionPaused:
                LogWarning("AR session paused");
                break;
            case ARSessionState.SessionInterrupted:
                LogWarning("AR session interrupted");
                break;
            case ARSessionState.NotTracking:
                LogWarning("AR session not tracking");
                break;
            case ARSessionState.Ready:
                LogInfo("AR session ready");
                break;
            case ARSessionState.Unsupported:
                LogError("AR is not supported on this device!");
                break;
        }
    }
    
    /// <summary>
    /// Toggles plane visibility
    /// </summary>
    public void TogglePlaneVisibility()
    {
        showPlanes = !showPlanes;
        LogInfo($"Plane visibility: {(showPlanes ? "ON" : "OFF")}");
    }
    
    /// <summary>
    /// Sets plane detection mode
    /// </summary>
    /// <param name="mode">The plane detection mode to set</param>
    public void SetPlaneDetectionMode(PlaneDetectionMode mode)
    {
        if (arPlaneManager != null)
        {
            arPlaneManager.requestedDetectionMode = mode;
            planeDetectionMode = mode;
            LogInfo($"Plane detection mode set to: {mode}");
        }
    }
    
    /// <summary>
    /// Resets the AR session
    /// </summary>
    public void ResetARSession()
    {
        if (arSession != null)
        {
            arSession.Reset();
            LogInfo("AR session reset");
        }
    }
    
    /// <summary>
    /// Gets the current AR session state
    /// </summary>
    /// <returns>Current AR session state</returns>
    public ARSessionState GetARSessionState()
    {
        return arSession != null ? arSession.state : ARSessionState.None;
    }
    
    /// <summary>
    /// Checks if AR is currently tracking
    /// </summary>
    /// <returns>True if AR is tracking</returns>
    public bool IsARTracking()
    {
        return isARSessionActive;
    }
    
    /// <summary>
    /// Gets the number of currently tracked planes
    /// </summary>
    /// <returns>Number of tracked planes</returns>
    public int GetTrackedPlaneCount()
    {
        return arPlaneManager != null ? arPlaneManager.trackables.count : 0;
    }
    
    /// <summary>
    /// Logs info messages if debug logging is enabled
    /// </summary>
    /// <param name="message">Message to log</param>
    private void LogInfo(string message)
    {
        if (enableDebugLogs)
        {
            Debug.Log($"[ARManager] {message}");
        }
    }
    
    /// <summary>
    /// Logs warning messages if debug logging is enabled
    /// </summary>
    /// <param name="message">Message to log</param>
    private void LogWarning(string message)
    {
        if (enableDebugLogs)
        {
            Debug.LogWarning($"[ARManager] {message}");
        }
    }
    
    /// <summary>
    /// Logs error messages
    /// </summary>
    /// <param name="message">Message to log</param>
    private void LogError(string message)
    {
        Debug.LogError($"[ARManager] {message}");
    }
    
    void OnDestroy()
    {
        // Unsubscribe from events
        if (arSession != null)
        {
            arSession.stateChanged -= OnARSessionStateChanged;
        }
    }
}