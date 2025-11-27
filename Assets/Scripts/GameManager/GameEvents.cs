using System;

public static class GameEvents
{
    public static Action<int> OnWaveStarted;
    public static Action<int> OnActiveEnemyCount;
    public static Action<Enemy> OnEnemySpawned;
    public static Action<Enemy> OnEnemyDied;
}
