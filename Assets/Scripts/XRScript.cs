using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class XRScript : MonoBehaviour
{
    [SerializeField] ARTrackedImageManager imageManager;
    [SerializeField] GameObject menuRoot; // screen-space canvas, starts disabled

    void OnEnable()
{
    Debug.Log("MenuSpawner enabled. Manager assigned: " + (imageManager != null));
    imageManager.trackablesChanged.AddListener(OnChanged);
}

void OnChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args)
{
    Debug.Log("Tracking event: added=" + args.added.Count + " updated=" + args.updated.Count);
    foreach (var img in args.added)
        Debug.Log("Image detected: " + img.referenceImage.name);
    if (args.added.Count > 0) menuRoot.SetActive(true);
}
    void OnDisable() => imageManager.trackablesChanged.RemoveListener(OnChanged);

void Update()
{
    if (Time.frameCount % 120 != 0) return; // log about every 2 seconds
    Debug.Log("manager enabled=" + imageManager.enabled
        + " | library set=" + (imageManager.referenceLibrary != null)
        + " | subsystem running=" + (imageManager.subsystem != null && imageManager.subsystem.running)
        + " | tracked images=" + imageManager.trackables.count);
}

    
}