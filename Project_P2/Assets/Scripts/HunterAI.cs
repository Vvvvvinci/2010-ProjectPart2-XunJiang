using UnityEngine;

public class HunterAI : MonoBehaviour
{
    private enum HunterState
    {
        Patrol,
        Chase,
        Search,
        Return
    }

    [SerializeField] private Transform _player;
    [SerializeField] private Transform[] _patrolPoints;
    [SerializeField] private AgentPathController _pathController;
    [SerializeField] private AgentMovement _movement;

    [SerializeField] private float _detectionRange = 6f;
    [SerializeField] private float _loseRange = 8f;
    [SerializeField] private float _arrivalDistance = 0.3f;
    [SerializeField] private float _searchDuration = 4f;

    [SerializeField] private float _patrolSpeed = 2f;
    [SerializeField] private float _chaseSpeed = 4f;

    private HunterState _currentState;
    private Vector3 _homePosition;
    private Vector3 _lastKnownPosition;

    private int _patrolIndex;
    private float _searchTimer;

    public string CurrentState
    {
        get { return _currentState.ToString(); }
    }

    private void Start()
    {
        _homePosition = transform.position;
        _currentState = HunterState.Patrol;
    }

    private void Update()
    {
        switch (_currentState)
        {
            case HunterState.Patrol:
                UpdatePatrol();
                break;

            case HunterState.Chase:
                UpdateChase();
                break;

            case HunterState.Search:
                UpdateSearch();
                break;

            case HunterState.Return:
                UpdateReturn();
                break;
        }
    }

    private bool CanDetectPlayer()
    {
        if (_player == null)
        {
            return false;
        }

        return Vector2.Distance(
            transform.position,
            _player.position
        ) <= _detectionRange;
    }

    private void UpdatePatrol()
    {
        _movement.MoveSpeed = _patrolSpeed;

        if (CanDetectPlayer())
        {
            _lastKnownPosition = _player.position;
            _currentState = HunterState.Chase;
            return;
        }

        if (_patrolPoints == null || _patrolPoints.Length == 0)
        {
            return;
        }

        Transform target = _patrolPoints[_patrolIndex];

        if (target == null)
        {
            return;
        }

        _pathController.SetDestination(target.position);

        if (Vector2.Distance(transform.position, target.position)
            <= _arrivalDistance)
        {
            _patrolIndex++;

            if (_patrolIndex >= _patrolPoints.Length)
            {
                _patrolIndex = 0;
            }
        }
    }

    private void UpdateChase()
    {
        _movement.MoveSpeed = _chaseSpeed;

        if (_player == null)
        {
            _currentState = HunterState.Search;
            _searchTimer = 0f;
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            _player.position
        );

        if (distance > _loseRange)
        {
            _currentState = HunterState.Search;
            _searchTimer = 0f;
            return;
        }

        _lastKnownPosition = _player.position;
        _pathController.SetDestination(_player.position);
    }

    private void UpdateSearch()
    {
        if (CanDetectPlayer())
        {
            _currentState = HunterState.Chase;
            return;
        }

        _movement.MoveSpeed = _patrolSpeed;

        float distance = Vector2.Distance(
            transform.position,
            _lastKnownPosition
        );

        if (distance > _arrivalDistance)
        {
            _pathController.SetDestination(_lastKnownPosition);
        }
        else
        {
            _pathController.Stop();
        }

        _searchTimer += Time.deltaTime;

        if (_searchTimer >= _searchDuration)
        {
            _currentState = HunterState.Return;
        }
    }

    private void UpdateReturn()
    {
        if (CanDetectPlayer())
        {
            _currentState = HunterState.Chase;
            return;
        }

        _movement.MoveSpeed = _patrolSpeed;
        _pathController.SetDestination(_homePosition);

        if (Vector2.Distance(transform.position, _homePosition)
            <= _arrivalDistance)
        {
            _pathController.Stop();
            _currentState = HunterState.Patrol;
        }
    }
}
