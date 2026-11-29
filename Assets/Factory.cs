using UnityEngine;

public class Factory : MonoBehaviour
{
    public GameObject applePrefab;
    public GameObject bombPrefab;

    public float spawnInterval = 2f;
    public float spawnX = 3f;
    public float spawnZ = 3f;
    public float spawnY = 5f;

    [Range(0f, 1f)]
    public float bombChance = 0.2f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnObject), 1f, spawnInterval);
    }

    void SpawnObject()
    {
        Vector3 spawnPosition = new Vector3(
            Random.Range(-spawnX, spawnX),
            spawnY,
            Random.Range(-spawnZ, spawnZ)
        );

        if (Random.value < bombChance)
        {
            Instantiate(bombPrefab, spawnPosition, Quaternion.identity);
        }
        else
        {
            Instantiate(applePrefab, spawnPosition, Quaternion.identity);
        }
    }
}