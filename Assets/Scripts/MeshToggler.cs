using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MeshToggler : MonoBehaviour
{
    public GameObject TurbineObject;
    private bool isAvtive = true;

    public void Toggle()
    {
        if(isAvtive)
        {
            TurbineObject.SetActive(false);
            isAvtive = false;
        }
        else
        {
            TurbineObject.SetActive(true);
            isAvtive = true;
        }
    }
}
