using UnityEngine;
using System.Collections;
public class EnemyWaveManager : MonoBehaviour
{
    public static EnemyWaveManager Instance { get; private set; }

    [SerializeField] float spawnInterval = 0.05f;
    [SerializeField] float nextWaveDelay = 5f;
    [SerializeField] float spawnRadius = 9f;
    [SerializeField] Transform playerTarget;

    private int currentWave = 0;
    private bool waitingForNext = false;
    private Coroutine spawnCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        Instance = this;
    }

    private void Start()
    {
        GameEvents.OnEnemyDied += OnEnemyDied;
    }

    private void OnDestroy()
    {
        GameEvents.OnEnemyDied -= OnEnemyDied;
    }

    public void ForceStartNextWave()
    {
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }

        currentWave++;
        spawnCoroutine = StartCoroutine(SpawnWaveCoroutine(CalculateEnemiesForWave(currentWave)));
        GameEvents.OnWaveStarted?.Invoke(currentWave);
    }

    private IEnumerator SpawnWaveCoroutine(int count)
    {
        waitingForNext = false;

        for (int i = 0; i < count; i++)
        {
            Vector2 r = Random.insideUnitCircle * spawnRadius;
            Vector3 spawnPos = new Vector3(r.x, 0f, r.y);

            EnemyPool.Instance.SpawnRandomEnemy(spawnPos, playerTarget);

            yield return new WaitForSeconds(spawnInterval);
        }

        spawnCoroutine = null;
    }

    private void OnEnemyDied(Enemy e)
    {
        CheckWaveCompletion();
    }

    private void CheckWaveCompletion()
    {
        int active = EnemyPool.Instance.ActiveCount;
        GameEvents.OnActiveEnemyCount?.Invoke(active);

        if (active == 0)
        {
            //Only start delayed next wave if AutoWave is on
            if (GameManager.Instance.AutoWave && !waitingForNext)
            {
                waitingForNext = true;
                StartCoroutine(DelayedNextWave());
            }
        }
    }

    private IEnumerator DelayedNextWave()
    {
        yield return new WaitForSeconds(nextWaveDelay);
        waitingForNext = false;

        if (GameManager.Instance.AutoWave)
            ForceStartNextWave();
    }

    public void DestroyActiveWave()
    {
        EnemyPool.Instance.DeactivateAllActive();
        CheckWaveCompletion();
    }

    private int CalculateEnemiesForWave(int wave)
    {
        return 30 + (wave - 1) * 10;
    }

    public void ResetWaitingFlag()
    {
        waitingForNext = false;
    }

    public void CheckAutoResume()
    {
        if (GameManager.Instance.AutoWave &&
            spawnCoroutine == null &&
            EnemyPool.Instance.ActiveCount == 0)
        {
            ForceStartNextWave();
        }
    }

}
