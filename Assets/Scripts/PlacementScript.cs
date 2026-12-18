using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class PlacementScript : MonoBehaviour
{
    [SerializeField] ARRaycastManager raycastManager;
    [SerializeField] GameObject reticle;
    [SerializeField] GameObject modelPrefab;
    [SerializeField] AudioSource placeSound;

    static readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();

    GameObject placed;
    Pose currentPose;
    bool poseValid;
    bool placingMode;

    void Update()
    {
        if (!placingMode)
        {
            reticle.SetActive(false);
            return;
        }

        var centre = new Vector2(Screen.width / 2f, Screen.height / 2f);

        poseValid = raycastManager.Raycast(centre, hits, TrackableType.PlaneWithinPolygon);

        if (poseValid)
        {
            currentPose = hits[0].pose;

            reticle.transform.SetPositionAndRotation(currentPose.position, currentPose.rotation);
        }

        reticle.SetActive(poseValid && placed == null);
    }

    public void SetPlacingMode(bool on)
    {
        placingMode = on;

        if (!on)
            reticle.SetActive(false);
    }

    public void Place()
    {
        if (!placingMode || !poseValid || placed != null)
            return;

        placed = Instantiate(
            modelPrefab,
            currentPose.position,
            currentPose.rotation
        );

        var renderers = placed.GetComponentsInChildren<Renderer>();

        if (renderers.Length > 0)
        {
            Bounds b = renderers[0].bounds;

            foreach (var r in renderers)
                b.Encapsulate(r.bounds);

            float lift = currentPose.position.y - b.min.y;

            placed.transform.position += Vector3.up * lift;
        }
        
        placeSound.Play();
    }

    public void ResetModel()
    {
        if (placed != null)
            Destroy(placed);

        placed = null;
    }

    public void RotateLeft()
    {
        if (placed != null)
            placed.transform.Rotate(0f, -5f, 0f);
    }

    public void RotateRight()
    {
        if (placed != null)
            placed.transform.Rotate(0f, 5f, 0f);
    }
}