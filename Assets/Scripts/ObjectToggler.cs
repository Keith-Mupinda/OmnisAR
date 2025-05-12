using UnityEngine;

public class ObjectToggler : MonoBehaviour
{
    public GameObject itemToToggle;
    private bool isActive = false;

    public void toggleFunction()
    {
        

        if(isActive==false)
        {
            itemToToggle.SetActive(true);
            isActive = true;
        }
        else
            {
                itemToToggle.SetActive(false);
                isActive = false;
            }
    }


}
