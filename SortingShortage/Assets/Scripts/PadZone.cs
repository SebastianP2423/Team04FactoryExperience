using UnityEngine;
using UnityEngine.SceneManagement;

public class PadZone : MonoBehaviour
{
    public BoxType.Type acceptedType;

    public ScoreManager scoreManager;

    private void OnTriggerEnter(Collider other)
    {
        BoxType box = other.GetComponent<BoxType>();

        if (box == null)
            return;

        if (box.boxType == acceptedType)
        {
            scoreManager.AddScore(10);

            Debug.Log("Correct Box!");
        }
        else
        {
            scoreManager.AddScore(-5);

            Debug.Log("Wrong Box!");
        }

        Destroy(other.gameObject);
    }
}