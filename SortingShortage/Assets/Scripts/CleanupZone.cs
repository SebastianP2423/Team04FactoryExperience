using UnityEngine;

public class CleanupZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<BoxType>() != null)
        {
            Destroy(other.gameObject);
        }
    }
}
