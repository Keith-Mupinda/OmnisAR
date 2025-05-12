using System;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class PrefabCreator : MonoBehaviour
{
    [SerializeField] private GameObject dronePrefab;
    [SerializeField] private Vector3 prefabOffset;

    
    private GameObject drone;
    private ARTrackedImageManager aRTrackedImageManager;

    [Obsolete]
    private void OnEnable()
    {
        aRTrackedImageManager = gameObject.GetComponent<ARTrackedImageManager>();

        aRTrackedImageManager.trackedImagesChanged += OnImageChanged;

    }

    [Obsolete]
    private void OnImageChanged(ARTrackedImagesChangedEventArgs obj)
    {
        foreach (ARTrackedImage image in obj.added)
        {
            drone = Instantiate(dronePrefab, image.transform);
            drone.transform.position += prefabOffset;
            
        }
    }
}
