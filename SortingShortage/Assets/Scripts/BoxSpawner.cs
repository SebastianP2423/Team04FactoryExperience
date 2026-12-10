using UnityEngine;

public class BoxSpawner : MonoBehaviour
{
    public GameObject[] boxPrefabs;

    public float spawnRate = 2f;
    public int boxPenaltyAmmount = 5;

    private void Start()
    {
        InvokeRepeating(nameof(SpawnBox), 1f, spawnRate);
    }

    void SpawnBox()
    {
        int randomBox =
            Random.Range(0, boxPrefabs.Length);

        Instantiate(
            boxPrefabs[randomBox],
            transform.position,
            Quaternion.identity);
    }
    public void BoxSpawnPenalty() // This ties the public variable we can tweak in editor for testing how many boxes spawn as a penalty.
    {
        for (int i = 0; i < boxPenaltyAmmount; i++)
        {
            SpawnBox();
            //
        }


    }
}