using UnityEngine;

public class MouseSelector : MonoBehaviour
{
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("Mouse Click Detected");

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                Debug.Log("Hit Object: " + hit.collider.name);

                BoxSelector box =
                    hit.collider.GetComponent<BoxSelector>();

                if (box != null)
                {
                    Debug.Log("BOX FOUND");
                    box.Select();
                }
                else
                {
                    Debug.Log("NO BOX SELECTOR ON OBJECT");
                }
            }
            else
            {
                Debug.Log("RAY HIT NOTHING");
            }
        }
    }
}
