using UnityEngine;

public class ConveyorZone : MonoBehaviour
{
    [Header("Conveyor Settings")]
    public float startingSpeed = 2f;
    public float maxSpeed = 8f;
    public float speedIncreaseRate = 0.1f; // units per second

    private float currentSpeed;

    private void Start()
    {
        currentSpeed = startingSpeed;
    }

    private void Update()
    {
        currentSpeed += speedIncreaseRate * Time.deltaTime;
        currentSpeed = Mathf.Clamp(currentSpeed, startingSpeed, maxSpeed);
    }

    private void OnTriggerStay(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;

        if (rb != null)
        {
            Vector3 velocity = rb.velocity;

            // Conveyor moves along positive Z
            velocity.z = currentSpeed;

            rb.velocity = velocity;
        }
    }
}
