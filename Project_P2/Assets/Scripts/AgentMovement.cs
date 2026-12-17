using System.Collections.Generic;
using UnityEngine;

public class AgentMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private float _moveSpeed = 3f;
    [SerializeField] private float _arrivalDistance = 0.08f;

    private List<Vector3> _path;
    private int _currentWaypoint;

    public bool HasPath
    {
        get { return _path != null && _currentWaypoint < _path.Count; }
    }

    public float MoveSpeed
    {
        get { return _moveSpeed; }
        set { _moveSpeed = value; }
    }

    private void Awake()
    {
        if (_rigidbody == null)
        {
            _rigidbody = GetComponent<Rigidbody2D>();
        }
    }

    public void SetPath(List<Vector3> path)
    {
        if (path == null || path.Count == 0)
        {
            Stop();
            return;
        }

        _path = new List<Vector3>(path);
        _currentWaypoint = 0;
    }

    public void Stop()
    {
        _path = null;
        _currentWaypoint = 0;
    }

    private void FixedUpdate()
    {
        if (!HasPath)
        {
            return;
        }

        Vector2 currentPosition = _rigidbody.position;
        Vector2 targetPosition = _path[_currentWaypoint];

        Vector2 direction = targetPosition - currentPosition;

        if (direction.magnitude <= _arrivalDistance)
        {
            _currentWaypoint++;

            if (!HasPath)
            {
                Stop();
            }

            return;
        }

        direction.Normalize();

        Vector2 movement = direction * _moveSpeed * Time.fixedDeltaTime;

        _rigidbody.MovePosition(currentPosition + movement);
    }
}
