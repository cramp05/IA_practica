using UnityEngine;
using UnityEngine.AI;

public class EnemyControler : MonoBehaviour
{
    public enum States
    {
        Patrolling,
        Chasing,
        Attacking,
        Sarching,
    }

    public States currentState;

    private NavMeshAgent _agent;

    private Transform _playerTransform;

    [SerializeField] private float _detectionRange = 5;

    private float _searchTimer;
    [SerializeField] private float _searchWaitTime = 15f;
    [SerializeField] private float _searchRadius = 5f;
    private Vector3 _playerLastPositionKnown;

    [SerializeField] private Transform[] _patrolProints;
    [SerializeField] private int _patrolIndex;

    [SerializeField] private Transform _patrolAreaCenter;
    [SerializeField] private Vector2 _patrolAreaSize;
    
    void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();

        _playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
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
            case States.Sarching:
                Sarch();
                break;
            case States.Attacking:
                Attacking();
                break;        
        }
    }

    void Patrol()
    {
        if(PlayerRange())
        {
            currentState = States.Chasing;
        }
        if(_agent.remainingDistance < 0.5f)
        {
            SetRandomAreaPoint();
        }
    }

    void Chasing()
    {
        _agent.SetDestination(_playerTransform.position);

        if(!PlayerRange())
        {
            currentState = States.Sarching;
            _playerLastPositionKnown = _playerTransform.position;
        }
    }

    void Sarch()
    {
        if(PlayerRange())
        {
            currentState = States.Chasing;
            _searchTimer = 0;
        }
        _searchTimer += Time.deltaTime;

        if(_searchTimer < _searchWaitTime)
        {
            if(_agent.remainingDistance < 0.5f)
            {
                Vector3 randomPosition;
                if(SetRandomSearchPoint(_playerLastPositionKnown, _searchRadius, out randomPosition))
                {
                    _agent.SetDestination(randomPosition);
                }
            }
        }
        else
        {
            currentState = States.Patrolling;
            _searchTimer = 0;
        }
    }

    void Attacking()
    {

    }

    void SetRandomPatrolPoint()
    {
        _patrolIndex = Random.Range(0, _patrolProints.Length);
        _agent.SetDestination(_patrolProints[_patrolIndex].position);

    }

    void SetRandomAreaPoint()
    {
        float RandomX = Random.Range(-_patrolAreaSize.x/2, _patrolAreaSize.x/2);
        float RandomY = Random.Range(-_patrolAreaSize.y/2, _patrolAreaSize.y/2);

        Vector3 RandomPoint = new Vector3(_patrolAreaCenter.position.x + RandomX, _patrolAreaCenter.position.y, _patrolAreaCenter.position.z + RandomY);

        _agent.SetDestination(RandomPoint);

    }

    bool SetRandomSearchPoint(Vector3 center, float radius, out Vector3 point)
    {
        Vector3 random = center + Random.insideUnitSphere * radius;

        NavMeshHit hit;
        if(NavMesh.SamplePosition(random, out hit, 4, NavMesh.AllAreas))
        {
            point = hit.position;
            return true;
        }
        
        point = Vector3.zero;
        return false;
    }

    bool PlayerRange()
    {
        return Vector3.Distance(transform.position, _playerTransform.position) < _detectionRange;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(_patrolAreaCenter.position, new Vector3(_patrolAreaSize.x, 2, _patrolAreaSize.y));

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, _detectionRange);
    }


}