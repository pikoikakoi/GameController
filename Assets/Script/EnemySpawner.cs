using UnityEngine;

public class EnemySpawner : SpawnerBase
{
    public GameObject[] prefabs;
    public float startInterval = 2.5f;
    public float minInterval = 0.8f;
    public float timeToMaxDifficulty = 180f; // detik

    float elapsed;

    protected override void OnGameStart()
    {
        base.OnGameStart();
        elapsed = 0f;
    }

    void Update()
    {
        if (!isPlaying || prefabs.Length == 0) return;

        elapsed += Time.deltaTime;
        timer += Time.deltaTime;

        float t = Mathf.Clamp01(elapsed / timeToMaxDifficulty);
        float interval = Mathf.Lerp(startInterval, minInterval, t);

        if (timer >= interval)
        {
            timer = 0f;
            var prefab = prefabs[Random.Range(0, prefabs.Length)];
            PoolManager.Instance.Get(prefab, RandomSpawnPos(), Quaternion.identity);
        }
    }
}