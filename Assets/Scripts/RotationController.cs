using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.PlayerLoop;

public class RotationController : MonoBehaviour
{
   public Vector3 rotationVector;

   private void Update()
   {
        transform.Rotate(rotationVector * Time.deltaTime);
   }
}
