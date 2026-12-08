using UnityEngine;

public class BoxSpawner : MonoBehaviour
{
    public GameObject[] boxPrefabs;

    public float spawnRate = 2f;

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
}