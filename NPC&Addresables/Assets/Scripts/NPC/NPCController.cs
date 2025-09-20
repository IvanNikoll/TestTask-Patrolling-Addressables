using System;
using UnityEngine;

public class NPCController : MonoBehaviour
{
    [SerializeField] private Transform[] _waypoints;
    private Animator _animator;
    private float _moveSpeed = 3f;
    private float _rotationSpeed = 5f;
    private float _waitTime = 4f;

    private int _currentWaypointIndex = 0;
    private float _waitTimer = 0f;

    private void Start()
    {
        _animator = GetComponent<Animator>();
        if (_waypoints.Length == 0)
            throw new ArgumentNullException(_waypoints.ToString()); 

    }

    private void Update()
    {
        Transform target = Move();
        CheckWaypointDistance(target);
    }

    private void CheckWaypointDistance(Transform target)
    {
        float distance = Vector3.Distance(transform.position, target.position);
        if (distance < 0.2f)
        {
            _animator.SetBool("IsRunning", false);
            if (_waitTimer <= 0f)
            {
                if (_currentWaypointIndex < _waypoints.Length - 1)
                {
                    _currentWaypointIndex++;
                }
                else _currentWaypointIndex = 0;

                _waitTimer = _waitTime;
            }
            else
            {
                _waitTimer -= Time.deltaTime;
            }
        }
        else _animator.SetBool("IsRunning", true);

    }

    private Transform Move()
    {
        Transform target = _waypoints[_currentWaypointIndex];

        Vector3 direction = (target.position - transform.position).normalized;
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
        transform.position = Vector3.MoveTowards(transform.position, target.position, _moveSpeed * Time.deltaTime);
        return target;
    }
}
