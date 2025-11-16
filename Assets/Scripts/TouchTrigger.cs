using UnityEngine;

public class TouchTrigger : MonoBehaviour
{
    RaycastHit hit;

    void Update()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            // Only detect when touch begins
            if (touch.phase == TouchPhase.Began)
            {
                // Create ray from touch position
                Ray ray = Camera.main.ScreenPointToRay(touch.position);

                // Check if ray hits this object
                if (Physics.Raycast(ray, out hit))
                {
                    if (hit.transform == transform)
                    {
                        OnObjectTouched();
                    }
                }
            }
        }
        // Mouse testing in Editor
        if (Input.GetMouseButtonDown(0)) // Left mouse click
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.transform == transform)
                {
                    Debug.Log("SUCCESS: Object clicked! - " + gameObject.name);

                    // VISUAL FEEDBACK - Change color to green
                    GetComponent<Renderer>().material.color = Color.green;

                    // Reset after 0.5 seconds
                    Invoke("ResetAppearance", 0.1f);
                }
            }
        }
    }

    void ResetAppearance()
    {
        // Reset to original appearance
        GetComponent<Renderer>().material.color = Color.white;
        transform.localScale = Vector3.one;
    }

    void OnObjectTouched()
    {
        Debug.Log("Object was touched!");
        // Add your touch response here
    }
}
