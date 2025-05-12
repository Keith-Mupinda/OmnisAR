using UnityEngine;
using UnityEngine.EventSystems;

public class ARObjectManipulator : MonoBehaviour
{
    private Vector2 prevTouchPos1, prevTouchPos2;
    private float initialDistance;
    private Vector3 initialScale;

    private Vector2 prevTouchPos;

    private bool isInteracting = false;

    void Update()
    {
        // Check if finger is touching this specific object
        /*if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                isInteracting = IsTouchingThisObject(touch.position);
            }

            if (isInteracting && touch.phase == TouchPhase.Moved)
            {
                // Move the object on screen-space drag (adjust as needed)
                Vector3 touchDelta = new Vector3(touch.deltaPosition.x, 0, touch.deltaPosition.y);
                transform.position += touchDelta * Time.deltaTime * 0.005f;
            }

            if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                isInteracting = false;
            }
        }*/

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

        // Two-finger gestures for Rotate and Scale
        if (Input.touchCount == 2)
        {
            Touch touch1 = Input.GetTouch(0);
            Touch touch2 = Input.GetTouch(1);

            if (touch1.phase == TouchPhase.Began || touch2.phase == TouchPhase.Began)
            {
                isInteracting = IsTouchingThisObject((touch1.position + touch2.position) / 2f);
                initialDistance = Vector2.Distance(touch1.position, touch2.position);
                initialScale = transform.localScale;
            }

            if (isInteracting && (touch1.phase == TouchPhase.Moved || touch2.phase == TouchPhase.Moved))
            {
                // Rotation
                Vector2 currDir = touch2.position - touch1.position;
                Vector2 prevDir = (touch2.position - touch2.deltaPosition) - (touch1.position - touch1.deltaPosition);
                float angle = Vector2.SignedAngle(prevDir, currDir);
                transform.Rotate(0, -angle, 0);  // Y-axis rotation

                // Scaling
                float currDistance = Vector2.Distance(touch1.position, touch2.position);
                if (!Mathf.Approximately(initialDistance, 0))
                {
                    float scaleFactor = currDistance / initialDistance;
                    transform.localScale = initialScale * scaleFactor;
                }
            }

            if (touch1.phase == TouchPhase.Ended || touch2.phase == TouchPhase.Ended ||
                touch1.phase == TouchPhase.Canceled || touch2.phase == TouchPhase.Canceled)
            {
                isInteracting = false;
            }
        }
    }

    private bool IsTouchingThisObject(Vector2 screenPosition)
    {
        Ray ray = Camera.main.ScreenPointToRay(screenPosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            return hit.transform == this.transform;
        }

        return false;
    }
}
