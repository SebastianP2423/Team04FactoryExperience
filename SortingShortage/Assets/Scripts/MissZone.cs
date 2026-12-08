using UnityEngine;

public class MissZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        BoxType box = other.GetComponent<BoxType>();

        if (box == null)
            return;

        GameManager.Instance.AddMiss();

        Destroy(other.gameObject);
    }
}