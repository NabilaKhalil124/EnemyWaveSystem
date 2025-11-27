using UnityEngine;

public class ChaseState : IEnemyState
{
    public void Enter(Enemy enemy) { }

    public void Exit(Enemy enemy)
    {
        if (enemy.Agent != null &&
            enemy.Agent.isActiveAndEnabled &&
            enemy.Agent.isOnNavMesh)
        {
            enemy.Agent.ResetPath();
        }
    }

    public void Tick(Enemy enemy)
    {
        if (enemy.Agent == null) return;
        if (!enemy.Agent.isActiveAndEnabled) return;
        if (enemy.Target == null) return;
        if (!enemy.Agent.isOnNavMesh) return;

        enemy.Agent.SetDestination(enemy.Target.position);
    }
}
