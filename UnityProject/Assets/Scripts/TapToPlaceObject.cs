using UnityEngine;

/// <summary>
/// Listens for a tap; if the PlacementCursor reports a valid plane hit,
/// instantiates the provided prefab at the hit pose.
/// </summary>
public class TapToPlaceObject : MonoBehaviour
{
    [Tooltip("Prefab to instantiate when the user taps a valid plane")]
    public GameObject placementPrefab;

    [Tooltip("Reference to the PlacementCursor in the scene")]
    public PlacementCursor placementCursor;

    [Tooltip("If true, place only one instance then disable this component")]
    public bool placeOnlyOnce = false;

    private void Update()
    {
        if (Input.touchCount == 0)
        {
            return;
        }

        Touch touch = Input.GetTouch(0);
        if (touch.phase != TouchPhase.Began)
        {
            return;
        }

        if (placementCursor == null || placementPrefab == null)
        {
            return;
        }

        if (!placementCursor.IsRaycastHit)
        {
            return;
        }

        Pose pose = placementCursor.CurrentPose;
        Object.Instantiate(placementPrefab, pose.position, pose.rotation);

        if (placeOnlyOnce)
        {
            enabled = false;
        }
    }
}


