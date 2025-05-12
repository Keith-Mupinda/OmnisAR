using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EarthRotationController : MonoBehaviour
{
    public GameObject PlanetObject;
    public Vector3 RotationVector;

    private void Update()
    {
        PlanetObject.transform.Rotate(RotationVector * Time.deltaTime);
    }
}
