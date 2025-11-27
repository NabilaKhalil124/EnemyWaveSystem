using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Text")]
    [SerializeField] TMP_Text waveText;
    [SerializeField] TMP_Text enemyText;
    [SerializeField] TMP_Text fpsText;
    [SerializeField] TMP_Text autoText;
    [SerializeField] TMP_Text toggleAutoWaveText;

    [Header("Buttons")]
    [SerializeField] Button toggleAutoWaveButton;
    [SerializeField] Button nextWaveButton;
    [SerializeField] Button destroyWaveButton;

    private float fpsInterval = 0.25f;
    private float fpsTimeLeft;
    private int fpsFrames;
    private float fpsAccumulator;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        Instance = this;
    }

    private void Start()
    {

        fpsTimeLeft = fpsInterval;

        GameEvents.OnWaveStarted += OnWaveStarted;
        GameEvents.OnActiveEnemyCount += OnActiveEnemyCount;

        UpdateWaveText(0);
        UpdateEnemyText(0);
        SetAutoWaveText(GameManager.Instance.AutoWave);

        toggleAutoWaveButton.onClick.AddListener(() =>
        {
            GameManager.Instance.ToggleAutoWave();
            UpdateToggleButtonText(GameManager.Instance.AutoWave);
        });
        nextWaveButton.onClick.AddListener(() => GameManager.Instance.NextWave());
        destroyWaveButton.onClick.AddListener(() => GameManager.Instance.DestroyCurrentWave());

        UpdateToggleButtonText(GameManager.Instance.AutoWave);
    }

    private void OnDestroy()
    {
        GameEvents.OnWaveStarted -= OnWaveStarted;
        GameEvents.OnActiveEnemyCount -= OnActiveEnemyCount;
    }

    private void Update()
    {
        fpsTimeLeft -= Time.unscaledDeltaTime;
        fpsAccumulator += Time.unscaledDeltaTime;
        fpsFrames++;

        if (fpsTimeLeft <= 0f)
        {
            float fps = fpsFrames / fpsAccumulator;
            if (fpsText != null) fpsText.text = $"FPS: {Mathf.RoundToInt(fps)}";
            fpsTimeLeft = fpsInterval;
            fpsAccumulator = 0f;
            fpsFrames = 0;
        }
    }

    private void OnWaveStarted(int wave) => UpdateWaveText(wave);
    private void OnActiveEnemyCount(int count) => UpdateEnemyText(count);

    private void UpdateWaveText(int waveNumber)
    {
        if (waveText != null) waveText.text = "Wave: " + waveNumber;
    }

    private void UpdateEnemyText(int enemyCount)
    {
        if (enemyText != null) enemyText.text = "Enemies: " + enemyCount;
    }

    public void SetAutoWaveText(bool on)
    {
        if (autoText != null) autoText.text = on ? "Auto: ON" : "Auto: OFF";
    }
    private void UpdateToggleButtonText(bool autoWave)
    {
        if (toggleAutoWaveText != null)
            toggleAutoWaveText.text = autoWave ? "Stop" : "Resume";
    }
}
