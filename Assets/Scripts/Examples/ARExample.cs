using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

/// <summary>
/// Example script demonstrating various AR Foundation features.
/// This script shows how to use the AR utilities and common AR operations.
/// </summary>
public class ARExample : MonoBehaviour
{
    [Header("AR Components")]
    [SerializeField] private ARSession arSession;
    [SerializeField] private ARPlaneManager arPlaneManager;
    [SerializeField] private ARRaycastManager arRaycastManager;
    
    [Header("Example Settings")]
    [SerializeField] private GameObject exampleObject;
    [SerializeField] private float spawnHeight = 0.1f;
    [SerializeField] private bool enableDebugLogging = true;
    
    [Header("UI References")]
    [SerializeField] private UnityEngine.UI.Text statusText;
    [SerializeField] private UnityEngine.UI.Text planeCountText;
    
    private int placedObjectCount = 0;
    
    void Start()
    {
        InitializeARExample();
    }
    
    void Update()
    {
        HandleInput();
        UpdateUI();
    }
    
    /// <summary>
    /// Initializes the AR example
    /// </summary>
    private void InitializeARExample()
    {
        // Find AR components if not assigned
        if (arSession == null)
            arSession = FindObjectOfType<ARSession>();
        if (arPlaneManager == null)
            arPlaneManager = FindObjectOfType<ARPlaneManager>();
        if (arRaycastManager == null)
            arRaycastManager = FindObjectOfType<ARRaycastManager>();
        
        // Log initial AR information
        if (enableDebugLogging)
        {
            ARUtilities.LogSessionInfo(arSession);
        }
        
        // Subscribe to AR events
        if (arSession != null)
        {
            arSession.stateChanged += OnARSessionStateChanged;
        }
        
        if (arPlaneManager != null)
        {
            arPlaneManager.planesChanged += OnPlanesChanged;
        }
    }
    
    /// <summary>
    /// Handles user input for AR interactions
    /// </summary>
    private void HandleInput()
    {
        // Handle touch input
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            
            if (touch.phase == TouchPhase.Began)
            {
                HandleTouchInput(touch.position);
            }
        }
        
        // Handle mouse input for testing in editor
        #if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0))
        {
            HandleTouchInput(Input.mousePosition);
        }
        #endif
    }
    
    /// <summary>
    /// Handles touch input for object placement
    /// </summary>
    /// <param name="screenPosition">Screen position of the touch</param>
    private void HandleTouchInput(Vector2 screenPosition)
    {
        if (arRaycastManager == null || exampleObject == null)
            return;
        
        // Perform raycast
        var hits = new System.Collections.Generic.List<ARRaycastHit>();
        
        if (arRaycastManager.Raycast(screenPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            // Get the first valid hit
            ARRaycastHit hit = hits[0];
            
            // Place object at hit position
            Vector3 spawnPosition = hit.pose.position + Vector3.up * spawnHeight;
            GameObject spawnedObject = Instantiate(exampleObject, spawnPosition, hit.pose.rotation);
            
            // Add some visual feedback
            StartCoroutine(AnimateObjectSpawn(spawnedObject));
            
            placedObjectCount++;
            
            if (enableDebugLogging)
            {
                Debug.Log($"Placed object {placedObjectCount} at position: {spawnPosition}");
            }
        }
        else
        {
            if (enableDebugLogging)
            {
                Debug.Log("No valid surface detected for placement");
            }
        }
    }
    
    /// <summary>
    /// Animates object spawn with scale effect
    /// </summary>
    /// <param name="obj">Object to animate</param>
    private System.Collections.IEnumerator AnimateObjectSpawn(GameObject obj)
    {
        Vector3 originalScale = obj.transform.localScale;
        Vector3 targetScale = originalScale * 1.2f;
        
        // Scale up
        float duration = 0.1f;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            obj.transform.localScale = Vector3.Lerp(originalScale, targetScale, t);
            yield return null;
        }
        
        // Scale back down
        elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            obj.transform.localScale = Vector3.Lerp(targetScale, originalScale, t);
            yield return null;
        }
        
        obj.transform.localScale = originalScale;
    }
    
    /// <summary>
    /// Updates UI elements
    /// </summary>
    private void UpdateUI()
    {
        if (statusText != null && arSession != null)
        {
            statusText.text = ARUtilities.GetSessionStateDescription(arSession.state);
            statusText.color = ARUtilities.GetSessionStateColor(arSession.state);
        }
        
        if (planeCountText != null && arPlaneManager != null)
        {
            int planeCount = arPlaneManager.trackables.count;
            planeCountText.text = $"Planes: {planeCount} | Objects: {placedObjectCount}";
        }
    }
    
    /// <summary>
    /// Handles AR session state changes
    /// </summary>
    /// <param name="stateChangeEvent">The state change event</param>
    private void OnARSessionStateChanged(ARSessionStateChangedEventArgs stateChangeEvent)
    {
        if (enableDebugLogging)
        {
            Debug.Log($"[ARExample] Session state changed: {stateChangeEvent.state}");
        }
        
        // Handle specific state changes
        switch (stateChangeEvent.state)
        {
            case ARSessionState.SessionTracking:
                Debug.Log("[ARExample] AR is now tracking!");
                break;
            case ARSessionState.SessionPaused:
                Debug.Log("[ARExample] AR session paused");
                break;
            case ARSessionState.SessionInterrupted:
                Debug.Log("[ARExample] AR session interrupted");
                break;
            case ARSessionState.NotTracking:
                Debug.Log("[ARExample] AR not tracking");
                break;
            case ARSessionState.Ready:
                Debug.Log("[ARExample] AR ready to start tracking");
                break;
            case ARSessionState.Unsupported:
                Debug.LogError("[ARExample] AR not supported on this device!");
                break;
        }
    }
    
    /// <summary>
    /// Handles plane detection changes
    /// </summary>
    /// <param name="planesChangedEvent">The planes changed event</param>
    private void OnPlanesChanged(ARPlanesChangedEventArgs planesChangedEvent)
    {
        if (enableDebugLogging)
        {
            Debug.Log($"[ARExample] Planes changed - Added: {planesChangedEvent.added.Count}, Updated: {planesChangedEvent.updated.Count}, Removed: {planesChangedEvent.removed.Count}");
        }
        
        // Log information about new planes
        foreach (var plane in planesChangedEvent.added)
        {
            Debug.Log($"[ARExample] New plane detected: {plane.trackableId} - Size: {plane.size}");
        }
        
        // Log information about updated planes
        foreach (var plane in planesChangedEvent.updated)
        {
            Debug.Log($"[ARExample] Plane updated: {plane.trackableId} - Size: {plane.size}");
        }
    }
    
    /// <summary>
    /// Demonstrates utility functions
    /// </summary>
    public void DemonstrateUtilities()
    {
        if (arSession == null || arPlaneManager == null)
            return;
        
        // Log session information
        ARUtilities.LogSessionInfo(arSession);
        
        // Log plane information
        ARUtilities.LogPlaneInfo(arPlaneManager);
        
        // Check AR support
        bool isSupported = ARUtilities.IsARSupported();
        Debug.Log($"[ARExample] AR Supported: {isSupported}");
        
        // Get screen center
        Vector2 screenCenter = ARUtilities.GetScreenCenter();
        Debug.Log($"[ARExample] Screen center: {screenCenter}");
        
        // Try to convert screen center to world position
        if (ARUtilities.ScreenToWorldPosition(screenCenter, arRaycastManager, out Vector3 worldPos))
        {
            Debug.Log($"[ARExample] Screen center world position: {worldPos}");
        }
        else
        {
            Debug.Log("[ARExample] Could not convert screen center to world position");
        }
    }
    
    /// <summary>
    /// Clears all placed objects
    /// </summary>
    public void ClearAllObjects()
    {
        // Find all objects with the example object tag or name
        GameObject[] objects = GameObject.FindGameObjectsWithTag("ExampleObject");
        
        foreach (GameObject obj in objects)
        {
            Destroy(obj);
        }
        
        placedObjectCount = 0;
        Debug.Log("[ARExample] All objects cleared");
    }
    
    /// <summary>
    /// Resets the AR session
    /// </summary>
    public void ResetARSession()
    {
        if (arSession != null)
        {
            arSession.Reset();
            Debug.Log("[ARExample] AR session reset");
        }
    }
    
    void OnDestroy()
    {
        // Unsubscribe from events
        if (arSession != null)
        {
            arSession.stateChanged -= OnARSessionStateChanged;
        }
        
        if (arPlaneManager != null)
        {
            arPlaneManager.planesChanged -= OnPlanesChanged;
        }
    }
}