using UnityEngine;
using System.Collections.Generic;

public abstract class SpawnerBase : MonoBehaviour
{
    protected bool isPlaying;
    protected float timer;

    [Header("Boundaries")]
    public float extraMarginTop = 0.5f;     // ruang untuk UI (timer, bar oksigen)
    public float extraMarginBottom = 0.2f;

    // cache supaya bounds tidak dihitung ulang setiap spawn
    static readonly Dictionary<GameObject, Vector2> offsetCache = new();

    protected virtual void OnEnable()  { GameManager.OnStateChanged += HandleState; }
    protected virtual void OnDisable() { GameManager.OnStateChanged -= HandleState; }

    void HandleState(GameState state)
    {
        isPlaying = state == GameState.Ingame;
        if (isPlaying) OnGameStart();
    }

    protected virtual void OnGameStart() { timer = 0f; }

    // jarak dari pivot ke tepi bawah (x) dan ke tepi atas (y)
    Vector2 GetVerticalOffsets(GameObject prefab)
    {
        if (offsetCache.TryGetValue(prefab, out var cached)) return cached;

        float down = 0f, up = 0f;
        var renderers = prefab.GetComponentsInChildren<SpriteRenderer>();
        float pivotY = prefab.transform.position.y;

        foreach (var r in renderers)
        {
            down = Mathf.Max(down, pivotY - r.bounds.min.y);
            up   = Mathf.Max(up,   r.bounds.max.y - pivotY);
        }

        var result = new Vector2(down, up);
        offsetCache[prefab] = result;
        return result;
    }

    protected Vector3 RandomSpawnPos(float padding = 0.5f)
    {
        var cam = Camera.main;
        float right  = cam.ViewportToWorldPoint(new Vector3(1, 0, 0)).x + padding;
        float bottom = cam.ViewportToWorldPoint(new Vector3(0, 0, 0)).y + padding;
        float top    = cam.ViewportToWorldPoint(new Vector3(0, 1, 0)).y - padding;
        return new Vector3(right, Random.Range(bottom, top), 0f);
    }
}