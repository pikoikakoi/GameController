using UnityEngine;

public class BubbleSpawner : SpawnerBase
{
    public GameObject bubblePrefab;
    public float minInterval = 3f;   // paling cepat
    public float maxInterval = 6f;   // paling lama, tidak akan lebih dari ini

    float nextInterval;

    protected override void OnGameStart()
    {
        base.OnGameStart();
        nextInterval = Random.Range(minInterval, maxInterval);
    }

    void Update()
    {
        if (!isPlaying) return;

        timer += Time.deltaTime;
        if (timer >= nextInterval)
        {
            timer = 0f;
            nextInterval = Random.Range(minInterval, maxInterval);
            PoolManager.Instance.Get(bubblePrefab, RandomSpawnPos(), Quaternion.identity);
        }
    }
}