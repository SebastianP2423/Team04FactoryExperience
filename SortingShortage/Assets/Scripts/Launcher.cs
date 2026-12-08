using UnityEngine;

public class Launcher : MonoBehaviour
{
    public Transform blueTarget;
    public Transform yellowTarget;
    public Transform redTarget;

    public float launchForce = 12f;

    void Update()
    {
        if (BoxSelector.selectedBox == null)
            return;

        if (Input.GetKeyDown(KeyCode.Q))
        {
            LaunchBox(blueTarget);
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            LaunchBox(yellowTarget);
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            LaunchBox(redTarget);
        }
    }

    void LaunchBox(Transform target)
    {
        Rigidbody rb = BoxSelector.selectedBox.GetComponent<Rigidbody>();

        if (rb == null)
            return;

        // Stop conveyor influence
        BoxMovement movement =
            rb.GetComponent<BoxMovement>();

        if (movement != null)
        {
            movement.onConveyor = false;
        }

        // Remove current conveyor velocity
        rb.velocity = Vector3.zero;

        // Direction toward target
        Vector3 direction =
            (target.position - rb.transform.position).normalized;

        // Add a lil height so it arcs onto the pad
        direction += Vector3.up * 0.5f;

        direction.Normalize();

        // Launches
        rb.AddForce(
            direction * launchForce,
            ForceMode.Impulse);

        BoxSelector.selectedBox.Deselect();
        BoxSelector.selectedBox = null;
    }
}
