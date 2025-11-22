using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class DebugImageTracker : MonoBehaviour
{
    [SerializeField] ARTrackedImageManager manager;

    void OnEnable()
    {
        manager.trackedImagesChanged += OnChanged;
    }
    void OnDisable()
    {
        manager.trackedImagesChanged -= OnChanged;
    }

    void OnChanged(ARTrackedImagesChangedEventArgs args)
    {
        foreach (var a in args.added)
            Debug.Log("[AR] added: " + a.referenceImage.name);
        foreach (var u in args.updated)
            Debug.Log("[AR] updated: " + u.referenceImage.name + "   state=" + u.trackingState);
    }
}
