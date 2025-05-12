using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.UI;
using System.Collections.Generic;

public class ObjectPlacer : MonoBehaviour
{
    public ARRaycastManager raycastManager;
    public GameObject waterPrefab;
    public GameObject acidPrefab;

    private GameObject selectedPrefab;
    private GameObject placedWater;
    private GameObject placedAcid;

    private List<ARRaycastHit> hits = new List<ARRaycastHit>();

    public void SelectWaterPrefab() => selectedPrefab = waterPrefab;
    public void SelectAcidPrefab() => selectedPrefab = acidPrefab;

    void Update()
    {
        if (Input.touchCount > 0 && selectedPrefab != null)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began && raycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
            {
                Pose pose = hits[0].pose;

                if (selectedPrefab == waterPrefab && placedWater == null)
                    placedWater = Instantiate(waterPrefab, pose.position, pose.rotation);
                else if (selectedPrefab == acidPrefab && placedAcid == null)
                    placedAcid = Instantiate(acidPrefab, pose.position, pose.rotation);

                selectedPrefab = null; // prevent multiple placements
            }
        }
    }
}
