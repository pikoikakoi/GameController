using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance { get; private set; }

    // prefab -> antrean objek yang sedang tidak dipakai
    private readonly Dictionary<GameObject, Queue<GameObject>> pools = new();
    // instance -> prefab asalnya, supaya Release tahu harus kembali ke pool mana
    private readonly Dictionary<GameObject, GameObject> origins = new();

    void Awake()
    {
        Instance = this;
    }

    public GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (!pools.TryGetValue(prefab, out var queue))
        {
            queue = new Queue<GameObject>();
            pools[prefab] = queue;
        }

        GameObject obj = null;
        while (queue.Count > 0 && obj == null)
            obj = queue.Dequeue();

        if (obj == null)
        {
            obj = Instantiate(prefab, position, rotation, transform);
            origins[obj] = prefab;
            return obj;
        }

        // posisi diatur SEBELUM SetActive, supaya OnEnable dan Rigidbody2D
        // membaca posisi yang sudah benar
        obj.transform.SetPositionAndRotation(position, rotation);
        obj.SetActive(true);
        return obj;
    }

    public void Release(GameObject obj)
    {
        if (!obj.activeSelf) return; // cegah release ganda

        if (!origins.TryGetValue(obj, out var prefab))
        {
            Destroy(obj); // bukan objek dari pool
            return;
        }

        obj.SetActive(false);
        pools[prefab].Enqueue(obj);
    }
}