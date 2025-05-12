using UnityEngine;

public class DirectionBasedInteraction : MonoBehaviour
{
    public GameObject waterTestTube;
    public GameObject acidTestTube;
    public GameObject explosionEffect;
    public GameObject correctPopup;

    private Vector3 lastWaterPos;
    private Vector3 lastAcidPos;
    private bool hasReacted = false;

    void Update()
    {
        if (waterTestTube == null || acidTestTube == null || hasReacted)
            return;

        float distance = Vector3.Distance(waterTestTube.transform.position, acidTestTube.transform.position);
        if (distance < 2.2f) // proximity threshold
        {
            Vector3 waterMovement = waterTestTube.transform.position - lastWaterPos;
            Vector3 acidMovement = acidTestTube.transform.position - lastAcidPos;

            if (waterMovement.magnitude > 0.001f && acidMovement.magnitude < 0.001f)
            {
                Instantiate(explosionEffect, acidTestTube.transform.position, Quaternion.identity);
                hasReacted = true;
            }
            else if (acidMovement.magnitude > 0.001f && waterMovement.magnitude < 0.001f)
            {
                Instantiate(correctPopup, acidTestTube.transform.position + Vector3.up * 0.1f, Quaternion.identity);
                hasReacted = true;
            }
        }

        lastWaterPos = waterTestTube.transform.position;
        lastAcidPos = acidTestTube.transform.position;
    }
}
