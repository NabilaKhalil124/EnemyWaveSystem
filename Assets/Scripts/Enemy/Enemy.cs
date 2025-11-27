using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Enemy : MonoBehaviour
{
    public NavMeshAgent Agent { get; private set; }
    public Transform Target { get; private set; }

    private IEnemyState currentState;
    private readonly ChaseState chaseState = new ChaseState();
    private bool alive = false;

    private void Awake()
    {
        Agent = GetComponent<NavMeshAgent>();
    }

    public void Initialize(Transform target)
    {
        Target = target;
    }

    public void Activate(Vector3 position)
    {
        alive = true;
        Target = Target;
        transform.position = position;

        if (Agent != null)
        {
            Agent.enabled = true;
        }

        ChangeState(chaseState);
        gameObject.SetActive(true);

        GameEvents.OnEnemySpawned?.Invoke(this);
    }

    public void Deactivate()
    {
        alive = false;

        ChangeState(null);

        Target = null;

        if (Agent != null && Agent.isActiveAndEnabled && Agent.isOnNavMesh)
            Agent.ResetPath();

        gameObject.SetActive(false);
    }

    private void Update()
    {
        if (!alive || currentState == null)
            return;

        HandleClickKill();

        if (currentState == null)
            return;

        if (currentState is ChaseState && (Target == null || Agent == null))
            return;

        HandleClickKill();
        if (this != null)
        {
            currentState.Tick(this);
        }
    }

    private void ChangeState(IEnemyState next)
    {
        currentState?.Exit(this);
        currentState = next;
        currentState?.Enter(this);
    }

    private void HandleClickKill()
    {
        if (!Input.GetMouseButtonDown(0)) return;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            if (hit.collider != null && hit.collider.gameObject == this.gameObject)
            {
                Die();
            }
        }
    }

    private void Die()
    {
        if (!alive) return;

        alive = false;

        if (Agent != null && Agent.isActiveAndEnabled && Agent.isOnNavMesh)
            Agent.ResetPath();

        GameEvents.OnEnemyDied?.Invoke(this);

        Deactivate();
    }

    public void ForceDeactivate()
    {
        if (alive)
        {
            alive = false;
            GameEvents.OnEnemyDied?.Invoke(this);
        }
        Deactivate();
    }
}
