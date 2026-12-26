using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;
    public float minInterval = 1.2f;
    public float maxInterval = 2.5f;
    private float timer;
    private float nextSpawnTime;

    void Start()
    {
        nextSpawnTime = Random.Range(minInterval, maxInterval);
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= nextSpawnTime)
        {
            Instantiate(obstaclePrefab, transform.position, Quaternion.identity);
            timer = 0f;
            nextSpawnTime = Random.Range(minInterval, maxInterval);
        }
    }
}