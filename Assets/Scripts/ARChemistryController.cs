using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARChemistryController : MonoBehaviour
{
    [Header("AR Components")]
    public ARRaycastManager raycastManager;
    public ARPlaneManager planeManager;
    
    [Header("Test Tube Prefabs")]
    public GameObject waterTestTubePrefab;
    public GameObject acidTestTubePrefab;
    
    [Header("UI Elements")]
    public Button waterTestTubeButton;
    public Button acidTestTubeButton;
    
    private GameObject selectedPrefab;
    private List<ARRaycastHit> raycastHits = new List<ARRaycastHit>();
    
    // Keep track of placed objects
    private GameObject waterTestTube;
    private GameObject acidTestTube;
    
    // Object currently being manipulated
    private GameObject currentlyManipulatedObject;
    private Vector2 initialTouchPosition;
    private float initialDistance;
    private float initialRotation;
    private bool isManipulating = false;
    
    private void Start()
    {
        // Set up button listeners
        waterTestTubeButton.onClick.AddListener(() => {
            selectedPrefab = waterTestTubePrefab;
        });
        
        acidTestTubeButton.onClick.AddListener(() => {
            selectedPrefab = acidTestTubePrefab;
        });
    }
    
    private void Update()
    {
        HandleInput();
    }
    
    private void HandleInput()
    {
        // No input? Early return
        if (Input.touchCount == 0) return;
        
        Touch touch = Input.GetTouch(0);
        
        if (touch.phase == TouchPhase.Began)
        {
            // First check if we're trying to manipulate an existing object
            Ray ray = Camera.main.ScreenPointToRay(touch.position);
            RaycastHit hit;
            
            if (Physics.Raycast(ray, out hit))
            {
                // Check if we hit one of our test tubes
                TestTubeInteraction testTube = hit.collider.GetComponent<TestTubeInteraction>();
                if (testTube != null)
                {
                    // Start manipulating this object
                    currentlyManipulatedObject = hit.collider.gameObject;
                    isManipulating = true;
                    return;
                }
            }
            
            // If not manipulating existing object and we have a selected prefab, place it
            if (selectedPrefab != null && !isManipulating)
            {
                // Only place if we haven't placed this type yet
                bool canPlace = false;
                
                if (selectedPrefab == waterTestTubePrefab && waterTestTube == null)
                {
                    canPlace = true;
                }
                else if (selectedPrefab == acidTestTubePrefab && acidTestTube == null)
                {
                    canPlace = true;
                }
                
                if (canPlace && raycastManager.Raycast(touch.position, raycastHits, TrackableType.PlaneWithinPolygon))
                {
                    Pose placementPose = raycastHits[0].pose;
                    GameObject newObject = Instantiate(selectedPrefab, placementPose.position, placementPose.rotation);
                    
                    // Store reference
                    if (selectedPrefab == waterTestTubePrefab)
                    {
                        waterTestTube = newObject;
                    }
                    else
                    {
                        acidTestTube = newObject;
                    }
                }
            }
        }
        else if (touch.phase == TouchPhase.Moved && isManipulating)
        {
            // Move the object along the plane
            Ray ray = Camera.main.ScreenPointToRay(touch.position);
            RaycastHit hit;
            
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, LayerMask.GetMask("ARPlane")))
            {
                currentlyManipulatedObject.transform.position = hit.point;
            }
        }
        else if (touch.phase == TouchPhase.Ended)
        {
            // Stop manipulating
            isManipulating = false;
            currentlyManipulatedObject = null;
        }
        
        // Handle multi-touch for scaling and rotation
        if (Input.touchCount == 2 && currentlyManipulatedObject != null)
        {
            Touch touch0 = Input.GetTouch(0);
            Touch touch1 = Input.GetTouch(1);
            
            if (touch0.phase == TouchPhase.Began || touch1.phase == TouchPhase.Began)
            {
                // Initialize values for scaling and rotation
                initialDistance = Vector2.Distance(touch0.position, touch1.position);
                initialRotation = Mathf.Atan2(touch1.position.y - touch0.position.y, touch1.position.x - touch0.position.x) * Mathf.Rad2Deg;
            }
            else if (touch0.phase == TouchPhase.Moved || touch1.phase == TouchPhase.Moved)
            {
                // Calculate current values
                float currentDistance = Vector2.Distance(touch0.position, touch1.position);
                float currentRotation = Mathf.Atan2(touch1.position.y - touch0.position.y, touch1.position.x - touch0.position.x) * Mathf.Rad2Deg;
                
                // Scale the object
                float scaleFactor = currentDistance / initialDistance;
                currentlyManipulatedObject.transform.localScale = new Vector3(
                    Mathf.Clamp(currentlyManipulatedObject.transform.localScale.x * scaleFactor, 0.5f, 2.0f),
                    Mathf.Clamp(currentlyManipulatedObject.transform.localScale.y * scaleFactor, 0.5f, 2.0f),
                    Mathf.Clamp(currentlyManipulatedObject.transform.localScale.z * scaleFactor, 0.5f, 2.0f)
                );
                
                // Rotate the object
                float rotationDelta = currentRotation - initialRotation;
                currentlyManipulatedObject.transform.Rotate(Vector3.up, rotationDelta);
                
                // Update initial values
                initialDistance = currentDistance;
                initialRotation = currentRotation;
            }
        }
    }
    
    // Call this to reset the placement
    public void ResetPlacement()
    {
        if (waterTestTube != null)
        {
            Destroy(waterTestTube);
            waterTestTube = null;
        }
        
        if (acidTestTube != null)
        {
            Destroy(acidTestTube);
            acidTestTube = null;
        }
        
        selectedPrefab = null;
    }
}
