using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class XRScript : MonoBehaviour
{
    public ARTrackedImageManager imageManager;
    [SerializeField] private GameObject menuRoot;

    void OnEnable()
    {
        imageManager.trackablesChanged.AddListener(OnChanged);
    }

    void OnChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        if (args.added.Count > 0) menuRoot.SetActive(true);
    }

    void OnDisable() 
    {
        imageManager.trackablesChanged.RemoveListener(OnChanged);
    }
}