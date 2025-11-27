using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public bool AutoWave { get; private set; } = true;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        EnemyWaveManager.Instance.ForceStartNextWave();
    }

    public void ToggleAutoWave()
    {
        AutoWave = !AutoWave;
        UIManager.Instance.SetAutoWaveText(AutoWave);

        EnemyWaveManager.Instance.ResetWaitingFlag();

        EnemyWaveManager.Instance.CheckAutoResume();
    }

    public void NextWave()
    {
        EnemyWaveManager.Instance.ForceStartNextWave();
    }

    public void DestroyCurrentWave()
    {
        EnemyWaveManager.Instance.DestroyActiveWave();
    }
}
