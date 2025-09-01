using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

/// <summary>
/// Handles the placement cursor that shows where objects will be placed.
/// The cursor follows detected planes and provides visual feedback to the user.
/// </summary>
public class PlacementCursor : MonoBehaviour
{
    [Header("Cursor Settings")]
    [SerializeField] private GameObject cursorPrefab;
    [SerializeField] private float cursorHeight = 0.01f;
    [SerializeField] private bool showCursor = true;
    
    [Header("AR Components")]
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private ARPlaneManager planeManager;
    
    private GameObject cursorInstance;
    private bool isCursorActive = false;
    
    void Start()
    {
        // Create cursor instance if prefab is assigned
        if (cursorPrefab != null)
        {
            cursorInstance = Instantiate(cursorPrefab);
            cursorInstance.SetActive(false);
        }
        
        // Find AR components if not assigned
        if (raycastManager == null)
            raycastManager = FindObjectOfType<ARRaycastManager>();
        if (planeManager == null)
            planeManager = FindObjectOfType<ARPlaneManager>();
    }
    
    void Update()
    {
        UpdateCursorPosition();
    }
    
    /// <summary>
    /// Updates the cursor position based on screen center raycast
    /// </summary>
    private void UpdateCursorPosition()
    {
        if (!showCursor || raycastManager == null || cursorInstance == null)
            return;
            
        // Create ray from screen center
        Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);
        List<ARRaycastHit> hits = new List<ARRaycastHit>();
        
        // Perform raycast
        if (raycastManager.Raycast(screenCenter, hits, TrackableType.PlaneWithinPolygon))
        {
            // Get the first valid hit
            ARRaycastHit hit = hits[0];
            
            // Position cursor at hit point with slight height offset
            Vector3 cursorPosition = hit.pose.position + Vector3.up * cursorHeight;
            cursorInstance.transform.position = cursorPosition;
            cursorInstance.transform.rotation = hit.pose.rotation;
            
            // Show cursor
            if (!isCursorActive)
            {
                cursorInstance.SetActive(true);
                isCursorActive = true;
            }
        }
        else
        {
            // Hide cursor if no valid surface detected
            if (isCursorActive)
            {
                cursorInstance.SetActive(false);
                isCursorActive = false;
            }
        }
    }
    
    /// <summary>
    /// Gets the current cursor position and rotation
    /// </summary>
    /// <returns>Pose of the cursor, or null if cursor is not active</returns>
    public Pose? GetCursorPose()
    {
        if (!isCursorActive || cursorInstance == null)
            return null;
            
        return new Pose(cursorInstance.transform.position, cursorInstance.transform.rotation);
    }
    
    /// <summary>
    /// Checks if cursor is currently active and on a valid surface
    /// </summary>
    /// <returns>True if cursor is active and positioned on a plane</returns>
    public bool IsCursorActive()
    {
        return isCursorActive;
    }
    
    /// <summary>
    /// Sets the cursor visibility
    /// </summary>
    /// <param name="visible">Whether to show the cursor</param>
    public void SetCursorVisibility(bool visible)
    {
        showCursor = visible;
        if (cursorInstance != null)
        {
            cursorInstance.SetActive(visible && isCursorActive);
        }
    }
}