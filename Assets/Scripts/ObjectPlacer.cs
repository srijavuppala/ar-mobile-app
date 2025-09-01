using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

/// <summary>
/// Handles object placement in AR space based on user touch input.
/// Works in conjunction with PlacementCursor to provide intuitive object placement.
/// </summary>
public class ObjectPlacer : MonoBehaviour
{
    [Header("Placement Settings")]
    [SerializeField] private GameObject[] placeableObjects;
    [SerializeField] private int currentObjectIndex = 0;
    [SerializeField] private float placementHeight = 0.01f;
    [SerializeField] private bool allowMultiplePlacements = true;
    [SerializeField] private int maxPlacements = 10;
    
    [Header("AR Components")]
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private PlacementCursor placementCursor;
    
    [Header("UI References")]
    [SerializeField] private UnityEngine.UI.Button nextObjectButton;
    [SerializeField] private UnityEngine.UI.Button previousObjectButton;
    [SerializeField] private UnityEngine.UI.Text objectNameText;
    
    private List<GameObject> placedObjects = new List<GameObject>();
    
    void Start()
    {
        // Find AR components if not assigned
        if (raycastManager == null)
            raycastManager = FindObjectOfType<ARRaycastManager>();
        if (placementCursor == null)
            placementCursor = FindObjectOfType<PlacementCursor>();
            
        // Setup UI buttons
        if (nextObjectButton != null)
            nextObjectButton.onClick.AddListener(NextObject);
        if (previousObjectButton != null)
            previousObjectButton.onClick.AddListener(PreviousObject);
            
        UpdateObjectUI();
    }
    
    void Update()
    {
        HandleTouchInput();
    }
    
    /// <summary>
    /// Handles touch input for object placement
    /// </summary>
    private void HandleTouchInput()
    {
        // Check for touch input
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            
            // Only process touch down events
            if (touch.phase == TouchPhase.Began)
            {
                PlaceObjectAtTouch(touch.position);
            }
        }
        
        // Also handle mouse input for testing in editor
        #if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0))
        {
            PlaceObjectAtTouch(Input.mousePosition);
        }
        #endif
    }
    
    /// <summary>
    /// Places an object at the touch position
    /// </summary>
    /// <param name="screenPosition">Screen position of the touch</param>
    private void PlaceObjectAtTouch(Vector2 screenPosition)
    {
        if (placeableObjects == null || placeableObjects.Length == 0)
        {
            Debug.LogWarning("No placeable objects assigned!");
            return;
        }
        
        if (currentObjectIndex >= placeableObjects.Length)
        {
            Debug.LogWarning("Current object index is out of range!");
            return;
        }
        
        // Check if we can place more objects
        if (!allowMultiplePlacements && placedObjects.Count > 0)
        {
            Debug.Log("Multiple placements not allowed!");
            return;
        }
        
        if (placedObjects.Count >= maxPlacements)
        {
            Debug.Log("Maximum number of placements reached!");
            return;
        }
        
        // Perform raycast from touch position
        List<ARRaycastHit> hits = new List<ARRaycastHit>();
        
        if (raycastManager.Raycast(screenPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            // Get the first valid hit
            ARRaycastHit hit = hits[0];
            
            // Create object at hit position
            GameObject objectToPlace = placeableObjects[currentObjectIndex];
            Vector3 placementPosition = hit.pose.position + Vector3.up * placementHeight;
            
            GameObject placedObject = Instantiate(objectToPlace, placementPosition, hit.pose.rotation);
            placedObjects.Add(placedObject);
            
            // Add some visual feedback
            StartCoroutine(PlacementFeedback(placedObject));
            
            Debug.Log($"Placed {objectToPlace.name} at position {placementPosition}");
        }
        else
        {
            Debug.Log("No valid surface detected for placement!");
        }
    }
    
    /// <summary>
    /// Provides visual feedback when an object is placed
    /// </summary>
    /// <param name="placedObject">The object that was just placed</param>
    private System.Collections.IEnumerator PlacementFeedback(GameObject placedObject)
    {
        // Scale animation for feedback
        Vector3 originalScale = placedObject.transform.localScale;
        Vector3 targetScale = originalScale * 1.2f;
        
        // Scale up
        float duration = 0.1f;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            placedObject.transform.localScale = Vector3.Lerp(originalScale, targetScale, t);
            yield return null;
        }
        
        // Scale back down
        elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            placedObject.transform.localScale = Vector3.Lerp(targetScale, originalScale, t);
            yield return null;
        }
        
        placedObject.transform.localScale = originalScale;
    }
    
    /// <summary>
    /// Switches to the next placeable object
    /// </summary>
    public void NextObject()
    {
        if (placeableObjects == null || placeableObjects.Length == 0)
            return;
            
        currentObjectIndex = (currentObjectIndex + 1) % placeableObjects.Length;
        UpdateObjectUI();
    }
    
    /// <summary>
    /// Switches to the previous placeable object
    /// </summary>
    public void PreviousObject()
    {
        if (placeableObjects == null || placeableObjects.Length == 0)
            return;
            
        currentObjectIndex = (currentObjectIndex - 1 + placeableObjects.Length) % placeableObjects.Length;
        UpdateObjectUI();
    }
    
    /// <summary>
    /// Updates the UI to reflect the current object selection
    /// </summary>
    private void UpdateObjectUI()
    {
        if (objectNameText != null && placeableObjects != null && placeableObjects.Length > 0)
        {
            objectNameText.text = placeableObjects[currentObjectIndex].name;
        }
    }
    
    /// <summary>
    /// Clears all placed objects
    /// </summary>
    public void ClearAllObjects()
    {
        foreach (GameObject obj in placedObjects)
        {
            if (obj != null)
                Destroy(obj);
        }
        placedObjects.Clear();
        Debug.Log("All placed objects cleared!");
    }
    
    /// <summary>
    /// Gets the number of currently placed objects
    /// </summary>
    /// <returns>Number of placed objects</returns>
    public int GetPlacedObjectCount()
    {
        return placedObjects.Count;
    }
    
    /// <summary>
    /// Sets the current object index
    /// </summary>
    /// <param name="index">Index of the object to select</param>
    public void SetCurrentObjectIndex(int index)
    {
        if (placeableObjects != null && index >= 0 && index < placeableObjects.Length)
        {
            currentObjectIndex = index;
            UpdateObjectUI();
        }
    }
}