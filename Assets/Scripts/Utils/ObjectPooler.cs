using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// INDIAN BUS SIMULATOR - Object Pooler
/// Reuse traffic vehicles, passengers, particles - critical for 120 FPS
/// No Instantiate/Destroy during gameplay
/// </summary>
public class ObjectPooler : MonoBehaviour
{
    public static ObjectPooler Instance { get; private set; }

    [System.Serializable]
    public class Pool
    {
        public string tag;
        public GameObject prefab;
        public int size;
        public bool expandable = true;
    }

    [Header("=== POOLS ===")]
    public List<Pool> pools;
    public Dictionary<string, Queue<GameObject>> poolDictionary;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        poolDictionary = new Dictionary<string, Queue<GameObject>>();

        foreach (Pool pool in pools)
        {
            Queue<GameObject> objectPool = new Queue<GameObject>();

            for (int i = 0; i < pool.size; i++)
            {
                GameObject obj = Instantiate(pool.prefab, transform);
                obj.SetActive(false);
                objectPool.Enqueue(obj);
            }

            poolDictionary[pool.tag] = objectPool;
        }
    }

    public GameObject Spawn(string tag, Vector3 position, Quaternion rotation)
    {
        if (!poolDictionary.ContainsKey(tag))
        {
            Debug.LogWarning($"Pool with tag {tag} doesn't exist.");
            return null;
        }

        Queue<GameObject> pool = poolDictionary[tag];
        GameObject obj;

        if (pool.Count == 0)
        {
            // Expand pool if needed
            Pool poolDef = pools.Find(p => p.tag == tag);
            if (poolDef != null && poolDef.expandable)
            {
                obj = Instantiate(poolDef.prefab, position, rotation);
                Debug.LogWarning($"Pool {tag} expanded!");
            }
            else
            {
                return null;
            }
        }
        else
        {
            obj = pool.Dequeue();
            obj.transform.position = position;
            obj.transform.rotation = rotation;
        }

        obj.SetActive(true);

        // Notify object it's been spawned
        IPoolable poolable = obj.GetComponent<IPoolable>();
        poolable?.OnSpawnFromPool();

        return obj;
    }

    public void Despawn(string tag, GameObject obj, float delay = 0f)
    {
        if (delay > 0f)
        {
            StartCoroutine(DespawnDelayed(tag, obj, delay));
            return;
        }

        IPoolable poolable = obj.GetComponent<IPoolable>();
        poolable?.OnDespawnToPool();

        obj.SetActive(false);
        poolDictionary[tag].Enqueue(obj);
    }

    System.Collections.IEnumerator DespawnDelayed(string tag, GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (obj != null)
            Despawn(tag, obj);
    }
}

/// <summary>
/// Interface for objects that can be pooled
/// </summary>
public interface IPoolable
{
    void OnSpawnFromPool();
    void OnDespawnToPool();
}
