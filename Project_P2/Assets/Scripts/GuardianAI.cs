using UnityEngine;

public class GuardianAI : MonoBehaviour
{
    private enum GuardianState
    {
        Patrol,
        Alert,
        Intercept,
        Return
    }

    [SerializeField] private Transform _player;
    [SerializeField] private Transform[] _patrolPoints;
    [SerializeField] private AgentPathController _pathController;
    [SerializeField] private AgentMovement _movement;

    [SerializeField] private float _detectionRange = 7f;
    [SerializeField] private float _defendRadius = 4f;
    [SerializeField] private float _arrivalDistance = 0.3f;

    [SerializeField] private float _patrolSpeed = 2f;
    [SerializeField] private float _alertSpeed = 2.5f;
    [SerializeField] private float _interceptSpeed = 3.5f;

    private GuardianState _currentState;
    private Vector3 _homePosition;
    private Vector3 _lastKnownPosition;

    private int _patrolIndex;

    public string CurrentState
    {
        get { return _currentState.ToString(); }
    }

    private void Start()
    {
        _homePosition = transform.position;
        _currentState = GuardianState.Patrol;
    }

    private void Update()
    {
        switch (_currentState)
        {
            case GuardianState.Patrol:
                UpdatePatrol();
                break;

            case GuardianState.Alert:
                UpdateAlert();
                break;

            case GuardianState.Intercept:
                UpdateIntercept();
                break;

            case GuardianState.Return:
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

    private bool PlayerInsideDefendRadius()
    {
        if (_player == null)
        {
            return false;
        }

        return Vector2.Distance(
            _homePosition,
            _player.position
        ) <= _defendRadius;
    }

    private void UpdatePatrol()
    {
        _movement.MoveSpeed = _patrolSpeed;

        if (CanDetectPlayer())
        {
            _lastKnownPosition = _player.position;
            _currentState = GuardianState.Alert;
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

    private void UpdateAlert()
    {
        _movement.MoveSpeed = _alertSpeed;

        if (!CanDetectPlayer())
        {
            _currentState = GuardianState.Return;
            return;
        }

        _lastKnownPosition = _player.position;

        _pathController.SetDestination(_lastKnownPosition);

        if (PlayerInsideDefendRadius())
        {
            _currentState = GuardianState.Intercept;
        }
    }

    private void UpdateIntercept()
    {
        _movement.MoveSpeed = _interceptSpeed;

        if (_player == null)
        {
            _currentState = GuardianState.Return;
            return;
        }

        float distanceFromHome = Vector2.Distance(
            _homePosition,
            _player.position
        );

        if (distanceFromHome > _defendRadius)
        {
            _currentState = GuardianState.Return;
            return;
        }

        _pathController.SetDestination(_player.position);
    }

    private void UpdateReturn()
    {
        if (CanDetectPlayer())
        {
            _lastKnownPosition = _player.position;
            _currentState = GuardianState.Alert;
            return;
        }

        _movement.MoveSpeed = _patrolSpeed;
        _pathController.SetDestination(_homePosition);

        if (Vector2.Distance(transform.position, _homePosition)
            <= _arrivalDistance)
        {
            _pathController.Stop();
            _currentState = GuardianState.Patrol;
        }
    }
}
