using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

/// <summary>
/// Keeps a reticle aligned to detected AR planes by raycasting from the screen center.
/// Exposes whether a valid hit exists and the current hit pose.
/// </summary>
public class PlacementCursor : MonoBehaviour
{
    [Tooltip("Reference to the ARRaycastManager on AR Session Origin")]
    public ARRaycastManager raycastManager;

    [Tooltip("Optional child object to show/hide as the cursor visual")]
    public GameObject cursorVisual;

    public bool IsRaycastHit { get; private set; }
    public Pose CurrentPose { get; private set; }

    private static readonly List<ARRaycastHit> sharedHits = new List<ARRaycastHit>();

    private void Awake()
    {
        if (cursorVisual == null)
        {
            cursorVisual = gameObject;
        }
    }

    private void Update()
    {
        if (raycastManager == null)
        {
            return;
        }

        Vector2 screenCenter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);

        if (raycastManager.Raycast(screenCenter, sharedHits, TrackableType.PlaneWithinPolygon))
        {
            IsRaycastHit = true;
            ARRaycastHit hit = sharedHits[0];
            CurrentPose = hit.pose;

            // Position
            transform.position = CurrentPose.position;

            // Orient the cursor to lie flat on the plane and face camera-forward projected onto the plane
            Vector3 up = hit.pose.up;
            Vector3 cameraForward = Camera.main != null ? Camera.main.transform.forward : transform.forward;
            Vector3 projectedForward = Vector3.ProjectOnPlane(cameraForward, up).normalized;
            if (projectedForward.sqrMagnitude < 0.0001f)
            {
                projectedForward = hit.pose.forward;
            }
            transform.rotation = Quaternion.LookRotation(projectedForward, up);

            if (cursorVisual != null && cursorVisual != gameObject)
            {
                cursorVisual.SetActive(true);
            }
        }
        else
        {
            IsRaycastHit = false;
            if (cursorVisual != null && cursorVisual != gameObject)
            {
                cursorVisual.SetActive(false);
            }
        }
    }
}


