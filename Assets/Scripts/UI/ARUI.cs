using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manages the AR application's user interface.
/// Handles object selection, status display, and user controls.
/// </summary>
public class ARUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Text statusText;
    [SerializeField] private Text objectNameText;
    [SerializeField] private Button previousObjectButton;
    [SerializeField] private Button nextObjectButton;
    [SerializeField] private Button clearObjectsButton;
    [SerializeField] private Button togglePlanesButton;
    [SerializeField] private Slider objectScaleSlider;
    [SerializeField] private Toggle multiplePlacementsToggle;
    
    [Header("AR Components")]
    [SerializeField] private ObjectPlacer objectPlacer;
    [SerializeField] private ARManager arManager;
    
    [Header("UI Settings")]
    [SerializeField] private float statusUpdateInterval = 1f;
    [SerializeField] private bool showDebugInfo = true;
    
    private float lastStatusUpdateTime = 0f;
    private string[] statusMessages = {
        "Initializing AR...",
        "Looking for surfaces...",
        "AR Ready - Tap to place objects!",
        "AR Tracking Lost",
        "AR Not Supported"
    };
    
    void Start()
    {
        InitializeUI();
        SetupButtonListeners();
    }
    
    void Update()
    {
        UpdateStatusDisplay();
        UpdateObjectInfo();
    }
    
    /// <summary>
    /// Initializes the UI components
    /// </summary>
    private void InitializeUI()
    {
        // Find AR components if not assigned
        if (objectPlacer == null)
            objectPlacer = FindObjectOfType<ObjectPlacer>();
        if (arManager == null)
            arManager = FindObjectOfType<ARManager>();
        
        // Set initial UI state
        if (statusText != null)
            statusText.text = statusMessages[0];
        
        if (objectNameText != null)
            objectNameText.text = "Selecting Object...";
        
        // Configure slider
        if (objectScaleSlider != null)
        {
            objectScaleSlider.minValue = 0.1f;
            objectScaleSlider.maxValue = 2f;
            objectScaleSlider.value = 1f;
        }
    }
    
    /// <summary>
    /// Sets up button event listeners
    /// </summary>
    private void SetupButtonListeners()
    {
        if (previousObjectButton != null)
            previousObjectButton.onClick.AddListener(OnPreviousObjectClicked);
        
        if (nextObjectButton != null)
            nextObjectButton.onClick.AddListener(OnNextObjectClicked);
        
        if (clearObjectsButton != null)
            clearObjectsButton.onClick.AddListener(OnClearObjectsClicked);
        
        if (togglePlanesButton != null)
            togglePlanesButton.onClick.AddListener(OnTogglePlanesClicked);
        
        if (objectScaleSlider != null)
            objectScaleSlider.onValueChanged.AddListener(OnObjectScaleChanged);
        
        if (multiplePlacementsToggle != null)
            multiplePlacementsToggle.onValueChanged.AddListener(OnMultiplePlacementsToggled);
    }
    
    /// <summary>
    /// Updates the status display based on AR session state
    /// </summary>
    private void UpdateStatusDisplay()
    {
        if (Time.time - lastStatusUpdateTime < statusUpdateInterval)
            return;
        
        lastStatusUpdateTime = Time.time;
        
        if (statusText == null || arManager == null)
            return;
        
        string statusMessage = GetStatusMessage();
        statusText.text = statusMessage;
        
        // Update status text color based on AR state
        if (arManager.IsARTracking())
        {
            statusText.color = Color.green;
        }
        else
        {
            statusText.color = Color.red;
        }
    }
    
    /// <summary>
    /// Gets the appropriate status message based on AR state
    /// </summary>
    /// <returns>Status message string</returns>
    private string GetStatusMessage()
    {
        if (arManager == null)
            return "AR Manager not found";
        
        var sessionState = arManager.GetARSessionState();
        
        switch (sessionState)
        {
            case UnityEngine.XR.ARFoundation.ARSessionState.SessionTracking:
                int planeCount = arManager.GetTrackedPlaneCount();
                return $"AR Ready - {planeCount} surfaces detected";
            
            case UnityEngine.XR.ARFoundation.ARSessionState.SessionPaused:
                return "AR Paused";
            
            case UnityEngine.XR.ARFoundation.ARSessionState.SessionInterrupted:
                return "AR Interrupted";
            
            case UnityEngine.XR.ARFoundation.ARSessionState.NotTracking:
                return "Looking for surfaces...";
            
            case UnityEngine.XR.ARFoundation.ARSessionState.Ready:
                return "AR Ready - Move device to detect surfaces";
            
            case UnityEngine.XR.ARFoundation.ARSessionState.Unsupported:
                return "AR Not Supported on this device";
            
            default:
                return "Initializing AR...";
        }
    }
    
    /// <summary>
    /// Updates object information display
    /// </summary>
    private void UpdateObjectInfo()
    {
        if (objectPlacer == null)
            return;
        
        // Update object count display
        if (showDebugInfo)
        {
            int placedCount = objectPlacer.GetPlacedObjectCount();
            if (objectNameText != null)
            {
                string currentObjectName = "No Objects";
                if (objectPlacer != null)
                {
                    // This would need to be implemented in ObjectPlacer
                    // currentObjectName = objectPlacer.GetCurrentObjectName();
                }
                objectNameText.text = $"{currentObjectName} ({placedCount} placed)";
            }
        }
    }
    
    /// <summary>
    /// Handles previous object button click
    /// </summary>
    private void OnPreviousObjectClicked()
    {
        if (objectPlacer != null)
        {
            objectPlacer.PreviousObject();
        }
    }
    
    /// <summary>
    /// Handles next object button click
    /// </summary>
    private void OnNextObjectClicked()
    {
        if (objectPlacer != null)
        {
            objectPlacer.NextObject();
        }
    }
    
    /// <summary>
    /// Handles clear objects button click
    /// </summary>
    private void OnClearObjectsClicked()
    {
        if (objectPlacer != null)
        {
            objectPlacer.ClearAllObjects();
        }
    }
    
    /// <summary>
    /// Handles toggle planes button click
    /// </summary>
    private void OnTogglePlanesClicked()
    {
        if (arManager != null)
        {
            arManager.TogglePlaneVisibility();
        }
    }
    
    /// <summary>
    /// Handles object scale slider change
    /// </summary>
    /// <param name="value">New scale value</param>
    private void OnObjectScaleChanged(float value)
    {
        // This would need to be implemented to scale placed objects
        Debug.Log($"Object scale changed to: {value}");
    }
    
    /// <summary>
    /// Handles multiple placements toggle change
    /// </summary>
    /// <param name="value">New toggle value</param>
    private void OnMultiplePlacementsToggled(bool value)
    {
        // This would need to be implemented in ObjectPlacer
        Debug.Log($"Multiple placements: {value}");
    }
    
    /// <summary>
    /// Shows a temporary message on the status text
    /// </summary>
    /// <param name="message">Message to show</param>
    /// <param name="duration">Duration to show the message</param>
    public void ShowTemporaryMessage(string message, float duration = 2f)
    {
        if (statusText != null)
        {
            StartCoroutine(ShowTemporaryMessageCoroutine(message, duration));
        }
    }
    
    /// <summary>
    /// Coroutine to show temporary message
    /// </summary>
    /// <param name="message">Message to show</param>
    /// <param name="duration">Duration to show the message</param>
    private System.Collections.IEnumerator ShowTemporaryMessageCoroutine(string message, float duration)
    {
        string originalMessage = statusText.text;
        Color originalColor = statusText.color;
        
        statusText.text = message;
        statusText.color = Color.yellow;
        
        yield return new WaitForSeconds(duration);
        
        statusText.text = originalMessage;
        statusText.color = originalColor;
    }
    
    /// <summary>
    /// Sets the debug info visibility
    /// </summary>
    /// <param name="visible">Whether to show debug info</param>
    public void SetDebugInfoVisibility(bool visible)
    {
        showDebugInfo = visible;
    }
}