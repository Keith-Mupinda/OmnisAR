using UnityEngine;

public class ViewSelect : MonoBehaviour
{
    public GameObject ActiveView;
    public GameObject InactiveView1;
    public GameObject InactiveView2;
    public GameObject InactiveView3;
    

    public void Toggle()
    {
        ActiveView.SetActive(true);
        InactiveView1.SetActive(false);
        InactiveView2.SetActive(false);
        InactiveView3.SetActive(false);
    }
}
