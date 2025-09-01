using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

/// <summary>
/// Utility functions for AR development and debugging.
/// Provides common AR operations and helper methods.
/// </summary>
public static class ARUtilities
{
    /// <summary>
    /// Checks if the current device supports AR
    /// </summary>
    /// <returns>True if AR is supported</returns>
    public static bool IsARSupported()
    {
        #if UNITY_ANDROID
        return ARSession.state != ARSessionState.Unsupported;
        #elif UNITY_IOS
        return ARSession.state != ARSessionState.Unsupported;
        #else
        return false;
        #endif
    }
    
    /// <summary>
    /// Gets a human-readable string for AR session state
    /// </summary>
    /// <param name="state">The AR session state</param>
    /// <returns>Human-readable state description</returns>
    public static string GetSessionStateDescription(ARSessionState state)
    {
        switch (state)
        {
            case ARSessionState.SessionTracking:
                return "AR is tracking successfully";
            case ARSessionState.SessionPaused:
                return "AR session is paused";
            case ARSessionState.SessionInterrupted:
                return "AR session is interrupted";
            case ARSessionState.NotTracking:
                return "AR is not tracking";
            case ARSessionState.Ready:
                return "AR is ready to start tracking";
            case ARSessionState.Unsupported:
                return "AR is not supported on this device";
            case ARSessionState.None:
                return "AR session not initialized";
            default:
                return "Unknown AR state";
        }
    }
    
    /// <summary>
    /// Gets a color for AR session state (useful for UI)
    /// </summary>
    /// <param name="state">The AR session state</param>
    /// <returns>Color representing the state</returns>
    public static Color GetSessionStateColor(ARSessionState state)
    {
        switch (state)
        {
            case ARSessionState.SessionTracking:
                return Color.green;
            case ARSessionState.SessionPaused:
            case ARSessionState.SessionInterrupted:
                return Color.yellow;
            case ARSessionState.NotTracking:
                return Color.orange;
            case ARSessionState.Ready:
                return Color.blue;
            case ARSessionState.Unsupported:
                return Color.red;
            default:
                return Color.gray;
        }
    }
    
    /// <summary>
    /// Calculates the distance between two poses
    /// </summary>
    /// <param name="pose1">First pose</param>
    /// <param name="pose2">Second pose</param>
    /// <returns>Distance in meters</returns>
    public static float CalculateDistance(Pose pose1, Pose pose2)
    {
        return Vector3.Distance(pose1.position, pose2.position);
    }
    
    /// <summary>
    /// Calculates the angle between two poses
    /// </summary>
    /// <param name="pose1">First pose</param>
    /// <param name="pose2">Second pose</param>
    /// <returns>Angle in degrees</returns>
    public static float CalculateAngle(Pose pose1, Pose pose2)
    {
        Vector3 direction1 = pose1.rotation * Vector3.forward;
        Vector3 direction2 = pose2.rotation * Vector3.forward;
        return Vector3.Angle(direction1, direction2);
    }
    
    /// <summary>
    /// Converts screen coordinates to world position using AR raycast
    /// </summary>
    /// <param name="screenPosition">Screen position</param>
    /// <param name="raycastManager">AR Raycast Manager</param>
    /// <param name="worldPosition">Output world position</param>
    /// <returns>True if raycast hit a valid surface</returns>
    public static bool ScreenToWorldPosition(Vector2 screenPosition, ARRaycastManager raycastManager, out Vector3 worldPosition)
    {
        worldPosition = Vector3.zero;
        
        if (raycastManager == null)
            return false;
        
        var hits = new System.Collections.Generic.List<ARRaycastHit>();
        
        if (raycastManager.Raycast(screenPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            worldPosition = hits[0].pose.position;
            return true;
        }
        
        return false;
    }
    
    /// <summary>
    /// Gets the center of the screen in screen coordinates
    /// </summary>
    /// <returns>Center screen position</returns>
    public static Vector2 GetScreenCenter()
    {
        return new Vector2(Screen.width / 2f, Screen.height / 2f);
    }
    
    /// <summary>
    /// Checks if a position is within a certain distance of any tracked plane
    /// </summary>
    /// <param name="position">Position to check</param>
    /// <param name="planeManager">AR Plane Manager</param>
    /// <param name="maxDistance">Maximum distance to consider</param>
    /// <returns>True if position is near a plane</returns>
    public static bool IsPositionNearPlane(Vector3 position, ARPlaneManager planeManager, float maxDistance = 0.1f)
    {
        if (planeManager == null)
            return false;
        
        foreach (var plane in planeManager.trackables)
        {
            if (Vector3.Distance(position, plane.transform.position) <= maxDistance)
            {
                return true;
            }
        }
        
        return false;
    }
    
    /// <summary>
    /// Gets the closest tracked plane to a given position
    /// </summary>
    /// <param name="position">Position to check</param>
    /// <param name="planeManager">AR Plane Manager</param>
    /// <returns>Closest plane, or null if none found</returns>
    public static ARPlane GetClosestPlane(Vector3 position, ARPlaneManager planeManager)
    {
        if (planeManager == null)
            return null;
        
        ARPlane closestPlane = null;
        float closestDistance = float.MaxValue;
        
        foreach (var plane in planeManager.trackables)
        {
            float distance = Vector3.Distance(position, plane.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestPlane = plane;
            }
        }
        
        return closestPlane;
    }
    
    /// <summary>
    /// Formats a distance value for display
    /// </summary>
    /// <param name="distance">Distance in meters</param>
    /// <returns>Formatted distance string</returns>
    public static string FormatDistance(float distance)
    {
        if (distance < 1f)
        {
            return $"{distance * 100f:F0} cm";
        }
        else
        {
            return $"{distance:F1} m";
        }
    }
    
    /// <summary>
    /// Formats an angle value for display
    /// </summary>
    /// <param name="angle">Angle in degrees</param>
    /// <returns>Formatted angle string</returns>
    public static string FormatAngle(float angle)
    {
        return $"{angle:F0}°";
    }
    
    /// <summary>
    /// Creates a debug line renderer for visualizing rays
    /// </summary>
    /// <param name="start">Start position</param>
    /// <param name="end">End position</param>
    /// <param name="color">Line color</param>
    /// <param name="duration">How long to show the line</param>
    /// <returns>Created line renderer</returns>
    public static LineRenderer CreateDebugLine(Vector3 start, Vector3 end, Color color, float duration = 1f)
    {
        GameObject lineObject = new GameObject("DebugLine");
        LineRenderer lineRenderer = lineObject.AddComponent<LineRenderer>();
        
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.color = color;
        lineRenderer.startWidth = 0.01f;
        lineRenderer.endWidth = 0.01f;
        lineRenderer.positionCount = 2;
        lineRenderer.useWorldSpace = true;
        
        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);
        
        // Destroy after duration
        Object.Destroy(lineObject, duration);
        
        return lineRenderer;
    }
    
    /// <summary>
    /// Logs AR session information for debugging
    /// </summary>
    /// <param name="session">AR Session to log</param>
    public static void LogSessionInfo(ARSession session)
    {
        if (session == null)
        {
            Debug.Log("[ARUtilities] AR Session is null");
            return;
        }
        
        Debug.Log($"[ARUtilities] AR Session State: {session.state}");
        Debug.Log($"[ARUtilities] AR Supported: {IsARSupported()}");
        Debug.Log($"[ARUtilities] State Description: {GetSessionStateDescription(session.state)}");
    }
    
    /// <summary>
    /// Logs plane information for debugging
    /// </summary>
    /// <param name="planeManager">AR Plane Manager to log</param>
    public static void LogPlaneInfo(ARPlaneManager planeManager)
    {
        if (planeManager == null)
        {
            Debug.Log("[ARUtilities] AR Plane Manager is null");
            return;
        }
        
        int planeCount = planeManager.trackables.count;
        Debug.Log($"[ARUtilities] Tracked Planes: {planeCount}");
        
        foreach (var plane in planeManager.trackables)
        {
            Debug.Log($"[ARUtilities] Plane: {plane.trackableId} - Size: {plane.size} - Position: {plane.transform.position}");
        }
    }
}