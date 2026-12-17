using UnityEngine;

public class CollectorAI : MonoBehaviour
{
    [SerializeField] private Transform _player;
    [SerializeField] private Transform[] _resources;

    [SerializeField] private AgentPathController _pathController;
    [SerializeField] private AgentMovement _movement;
    [SerializeField] private GridManager _gridManager;

    [SerializeField] private float _threatRange = 4f;
    [SerializeField] private float _safeRange = 6f;
    [SerializeField] private float _collectDistance = 0.3f;
    [SerializeField] private float _fleeDistance = 5f;
    [SerializeField] private float _fleeUpdateInterval = 1f;

    [SerializeField] private float _collectSpeed = 2f;
    [SerializeField] private float _fleeSpeed = 4f;

    private Transform _currentResource;
    private bool _isFleeing;
    private float _fleeTimer;

    public string CurrentBehavior
    {
        get
        {
            if (_isFleeing)
            {
                return "Flee";
            }

            return "Collect";
        }
    }

    private void Update()
    {
        UpdateThreatDetection();

        if (_isFleeing)
        {
            UpdateFlee();
        }
        else
        {
            UpdateCollect();
        }
    }

    private void UpdateThreatDetection()
    {
        if (_player == null)
        {
            _isFleeing = false;
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            _player.position
        );

        if (!_isFleeing && distance <= _threatRange)
        {
            _isFleeing = true;
            _currentResource = null;
            _fleeTimer = _fleeUpdateInterval;
        }

        if (_isFleeing && distance >= _safeRange)
        {
            _isFleeing = false;
            _currentResource = null;
            _pathController.Stop();
        }
    }

    private void UpdateCollect()
    {
        _movement.MoveSpeed = _collectSpeed;

        if (_currentResource == null
            || !_currentResource.gameObject.activeInHierarchy)
        {
            _currentResource = FindNearestResource();

            if (_currentResource == null)
            {
                _pathController.Stop();
                return;
            }

            _pathController.SetDestination(_currentResource.position);
        }

        float distance = Vector2.Distance(
            transform.position,
            _currentResource.position
        );

        if (distance <= _collectDistance)
        {
            _currentResource.gameObject.SetActive(false);
            _currentResource = null;
            _pathController.Stop();
        }
    }

    private Transform FindNearestResource()
    {
        Transform nearestResource = null;
        float shortestDistance = float.MaxValue;

        if (_resources == null)
        {
            return null;
        }

        foreach (Transform resource in _resources)
        {
            if (resource == null || !resource.gameObject.activeInHierarchy)
            {
                continue;
            }

            float distance = Vector2.Distance(
                transform.position,
                resource.position
            );

            if (distance < shortestDistance)
            {
                shortestDistance = distance;
                nearestResource = resource;
            }
        }

        return nearestResource;
    }

    private void UpdateFlee()
    {
        _movement.MoveSpeed = _fleeSpeed;

        _fleeTimer += Time.deltaTime;

        if (_fleeTimer >= _fleeUpdateInterval)
        {
            _fleeTimer = 0f;

            Vector3 destination = FindFleeDestination();

            _pathController.SetDestination(destination);
        }
    }

    private Vector3 FindFleeDestination()
    {
        if (_player == null)
        {
            return transform.position;
        }

        Vector2 awayDirection =
            (Vector2)(transform.position - _player.position);

        if (awayDirection.sqrMagnitude < 0.001f)
        {
            awayDirection = Vector2.up;
        }

        awayDirection.Normalize();

        Vector2[] directions =
        {
            Vector2.up,
            Vector2.down,
            Vector2.left,
            Vector2.right,
            new Vector2(1f, 1f).normalized,
            new Vector2(-1f, 1f).normalized,
            new Vector2(1f, -1f).normalized,
            new Vector2(-1f, -1f).normalized
        };

        Vector3 bestPosition = transform.position;
        float bestDistance = Vector2.Distance(
            transform.position,
            _player.position
        );

        foreach (Vector2 direction in directions)
        {
            Vector3 candidate = transform.position
                + (Vector3)(direction * _fleeDistance);

            PathNode node = _gridManager.GetNodeFromWorldPosition(candidate);

            if (node == null || !node.IsWalkable)
            {
                continue;
            }

            float distanceFromPlayer = Vector2.Distance(
                candidate,
                _player.position
            );

            if (distanceFromPlayer > bestDistance)
            {
                bestDistance = distanceFromPlayer;
                bestPosition = node.WorldPosition;
            }
        }

        return bestPosition;
    }
}
