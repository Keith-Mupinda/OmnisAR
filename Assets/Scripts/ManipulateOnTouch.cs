using UnityEngine;

public class ManipulateOnTouch : MonoBehaviour
{
    private bool isInteracting = false;
    private Vector2 prevTouchPos;

    void Update()
    {
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            Ray ray = Camera.main.ScreenPointToRay(touch.position);
            RaycastHit hit;

            if (touch.phase == TouchPhase.Began)
            {
                if (Physics.Raycast(ray, out hit) && hit.transform == transform)
                {
                    isInteracting = true;
                    prevTouchPos = touch.position;
                }
            }
            else if (touch.phase == TouchPhase.Moved && isInteracting)
            {
                Vector2 delta = touch.position - prevTouchPos;
                transform.position += Camera.main.transform.right * delta.x * 0.001f +
                                      Camera.main.transform.up * delta.y * 0.001f;
                prevTouchPos = touch.position;
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                isInteracting = false;
            }
        }
        else if (Input.touchCount == 2 && isInteracting)
        {
            Touch t0 = Input.GetTouch(0);
            Touch t1 = Input.GetTouch(1);

            float prevDist = (t0.position - t0.deltaPosition - (t1.position - t1.deltaPosition)).magnitude;
            float currDist = (t0.position - t1.position).magnitude;
            float scaleFactor = currDist / prevDist;

            transform.localScale *= scaleFactor;
        }
    }
}
