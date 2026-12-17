using System.Collections.Generic;
using UnityEngine;

public class AgentPathController : MonoBehaviour
{
    [SerializeField] private AStarPathfinding _pathfinding;
    [SerializeField] private AgentMovement _movement;
    [SerializeField] private float _recalculateInterval = 0.5f;
    [SerializeField] private float _targetChangeThreshold = 0.5f;

    private Vector3 _targetPosition;
    private Vector3 _lastCalculatedTarget;

    private float _timer;
    private bool _hasTarget;
    private bool _hasCalculatedPath;

    public void SetDestination(Vector3 targetPosition)
    {
        if (!_hasTarget)
        {
            _hasTarget = true;
            _timer = _recalculateInterval;
        }

        _targetPosition = targetPosition;
    }

    public void Stop()
    {
        _hasTarget = false;
        _hasCalculatedPath = false;
        _timer = 0f;

        _movement.Stop();
    }

    private void Update()
    {
        if (!_hasTarget)
        {
            return;
        }

        _timer += Time.deltaTime;

        float targetMovement = Vector3.Distance(
            _targetPosition,
            _lastCalculatedTarget
        );

        bool targetChanged = !_hasCalculatedPath
            || targetMovement >= _targetChangeThreshold;

        if (targetChanged && _timer >= _recalculateInterval)
        {
            RecalculatePath();
        }
    }

    private void RecalculatePath()
    {
        List<Vector3> path = _pathfinding.FindPath(
            transform.position,
            _targetPosition
        );

        if (path == null)
        {
            Debug.LogWarning(
                name + " cannot find path to " + _targetPosition
            );

            _movement.Stop();
            _hasCalculatedPath = false;
            _timer = 0f;
            return;
        }

        if (path.Count == 0)
        {
            path.Add(_targetPosition);
        }
        else
        {
            Vector3 lastPoint = path[path.Count - 1];

            if (Vector3.Distance(lastPoint, _targetPosition) > 0.05f)
            {
                path.Add(_targetPosition);
            }
        }

        _movement.SetPath(path);

        _lastCalculatedTarget = _targetPosition;
        _hasCalculatedPath = true;
        _timer = 0f;
    }
}
