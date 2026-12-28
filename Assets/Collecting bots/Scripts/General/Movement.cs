using System;
using UnityEngine;

public class Movement : MonoBehaviour
{
    [SerializeField] private float _stopDistance = 1.5f;
    [SerializeField] private float _lookAhead = 2f;
    [SerializeField] private float _speed;
    [Space]
    [SerializeField] private LayerMask _resourceLayer;
    [SerializeField] private LayerMask _buildingLayer;

    private Vector3 _target;
    private bool _hasTarget;

    public event Action<Movement> Arrived;
    private LayerMask Obstacles => _resourceLayer | _buildingLayer;

    public void SetTarget(Vector3 target)
    {
        _target = target;
        _hasTarget = true;
    }

    private void Update()
    {
        MoveToTarget();
    }

    private void MoveToTarget()
    {
        if (_hasTarget == false)
            return;

        Vector3 toTarget = _target - transform.position;

        if (toTarget.magnitude <= _stopDistance)
        {
            _hasTarget = false;
            Arrived?.Invoke(this);
            return;
        }

        Vector3 direction = AvoidObstacles(toTarget.normalized);

        transform.position += direction * (_speed * Time.deltaTime);
    }

    private Vector3 AvoidObstacles(Vector3 direction)
    {
        if (Physics.Raycast(transform.position, direction, out RaycastHit hit, _lookAhead, Obstacles) == false)
            return direction;

        float bestDistance = hit.distance;
        Vector3 bestDirection = direction;

        for (int i = 1; i <= 2; i++)
        {
            float angle = 60f * i;

            foreach (float sign in new[] { 1f, -1f })
            {
                Vector3 candidate = Quaternion.Euler(0, angle * sign, 0) * direction;

                if (Physics.Raycast(transform.position, candidate, out RaycastHit candidateHit, _lookAhead, Obstacles))
                {
                    if (candidateHit.distance > bestDistance)
                    {
                        bestDistance = candidateHit.distance;
                        bestDirection = candidate;
                    }
                }
                else
                {
                    return candidate;
                }
            }
        }

        return bestDirection;
    }
}
