using UnityEngine;
using System.Collections.Generic;

public class EnemyPool : MonoBehaviour
{
    public static EnemyPool Instance { get; private set; }

    [SerializeField] Enemy enemyPrefabA;
    [SerializeField] Enemy enemyPrefabB;
    [SerializeField] Enemy enemyPrefabC;

    [SerializeField] int initialPoolSize = 200;

    private readonly Queue<Enemy> pool = new Queue<Enemy>();
    private readonly List<Enemy> activeList = new List<Enemy>();

    private Transform poolParent;

    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);

        Instance = this;

        poolParent = new GameObject("EnemyPoolRoot").transform;
        poolParent.SetParent(transform);
    }

    private void Start()
    {
        PrewarmPool();
        GameEvents.OnEnemyDied += HandleEnemyDied;
    }

    private void PrewarmPool()
    {
        Enemy[] list = { enemyPrefabA, enemyPrefabB, enemyPrefabC };

        for (int i = 0; i < initialPoolSize; i++)
        {
            Enemy prefab = list[i % list.Length];
            Enemy e = Instantiate(prefab, poolParent);
            e.gameObject.SetActive(false);
            pool.Enqueue(e);
        }
    }

    public Enemy SpawnRandomEnemy(Vector3 pos, Transform target)
    {
        Enemy e = GetEnemy();
        if (e == null) return null;

        e.Initialize(target);
        e.Activate(pos);

        activeList.Add(e);
        GameEvents.OnActiveEnemyCount?.Invoke(activeList.Count);

        return e;
    }

    private Enemy GetEnemy()
    {
        if (pool.Count > 0)
            return pool.Dequeue();

        Enemy[] list = { enemyPrefabA, enemyPrefabB, enemyPrefabC };
        return Instantiate(list[Random.Range(0, list.Length)], poolParent);
    }

    private void HandleEnemyDied(Enemy e)
    {
        if (activeList.Contains(e))
        {
            activeList.Remove(e);
            ReturnToPool(e);
            GameEvents.OnActiveEnemyCount?.Invoke(activeList.Count);
        }
    }

    public void ReturnToPool(Enemy e)
    {
        if (e == null) return;

        e.Deactivate();

        if (!pool.Contains(e))
            pool.Enqueue(e);
    }

    public void DeactivateAllActive()
    {
        for (int i = activeList.Count - 1; i >= 0; i--)
        {
            activeList[i].ForceDeactivate();
        }
        activeList.Clear();
        GameEvents.OnActiveEnemyCount?.Invoke(0);
    }

    public int ActiveCount => activeList.Count;
}

