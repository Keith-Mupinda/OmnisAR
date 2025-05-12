using UnityEngine;
using UnityEngine.UI;

public class TestTubeInteraction : MonoBehaviour
{
    public enum TestTubeType { Water, Acid }
    public TestTubeType tubeType;
    
    public GameObject explosionPrefab;
    public GameObject correctPopupPrefab;
    
    private TestTubeInteraction otherTube;
    private Vector3 previousPosition;
    private bool isMoving = false;
    
    private void Start()
    {
        previousPosition = transform.position;
    }
    
    private void Update()
    {
        // Determine if this tube is moving
        if (Vector3.Distance(transform.position, previousPosition) > 0.01f)
        {
            isMoving = true;
        }
        else
        {
            isMoving = false;
        }
        
        previousPosition = transform.position;
    }
    
    private void OnTriggerEnter(Collider other)
    {
        // Check if the other object is also a test tube
        TestTubeInteraction otherTestTube = other.GetComponent<TestTubeInteraction>();
        if (otherTestTube != null)
        {
            otherTube = otherTestTube;
            
            // If this tube is moving (being dragged by user)
            if (isMoving)
            {
                if (tubeType == TestTubeType.Water && otherTestTube.tubeType == TestTubeType.Acid)
                {
                    // Water being added to acid - Explosion!
                    TriggerExplosion();
                }
                else if (tubeType == TestTubeType.Acid && otherTestTube.tubeType == TestTubeType.Water)
                {
                    // Acid being added to water - Correct!
                    ShowCorrectPopup();
                }
            }
        }
    }
    
    private void TriggerExplosion()
    {
        // Instantiate explosion effect at the contact point
        GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        Destroy(explosion, 2f); // Clean up after animation
    }
    
    private void ShowCorrectPopup()
    {
        // Show the correct popup
        GameObject popup = Instantiate(correctPopupPrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity);
        Destroy(popup, 2f); // Clean up after displaying
    }
}