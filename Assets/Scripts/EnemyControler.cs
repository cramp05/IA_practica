using UnityEngine;
using UnityEngine.AI;

public class EnemyControler : MonoBehaviour
{
    public enum States
    {
        Patrolling,
        Chasing,
        Attacking,
    }

    public States currentState;

    private NavMeshAgent _agent;

    [SerializeField] private Transform[] _patrolProints;
    [SerializeField] private int _patrolIndex;
    
    void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        currentState = States.Patrolling;

        SetRandomPatrolPoint();
    }

    void Update()
    {
        switch (currentState)
        {
            case States.Patrolling:
                Patrol();
                break;
            case States.Chasing:
                Chasing();
                break;
            case States.Attacking:
                Attacking();
                break;        
        }
    }

    void Patrol()
    {
        if(_agent.remainingDistance < 0.5f)
        {
            SetRandomPatrolPoint();
        }
    }

    void Chasing()
    {

    }

    void Attacking()
    {

    }

    void SetRandomPatrolPoint()
    {
        _patrolIndex = Random.Range(0, _patrolProints.Length);
        _agent.SetDestination(_patrolProints[_patrolIndex].position);

    }


}