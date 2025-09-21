using System;
using UnityEngine;
using UnityEngine.AI;

public class NPCController : MonoBehaviour
{
    private Animator _animator;
    private NavMeshAgent _agent;
    private Vector3[] _waypoints;

    private float _waitTime = 4f;
    private int _currentWaypointIndex = 0;
    private float _waitTimer = 0f;

    private void Start()
    {
        _animator = GetComponent<Animator>();
        _agent = GetComponent<NavMeshAgent>();
        if (_waypoints.Length == 0)
            throw new ArgumentNullException(_waypoints.ToString()); 

    }

    public void InitializeNPC(Vector3[] waypoints)
    {
        _waypoints = new Vector3[waypoints.Length];
        for (int i = 0; i < waypoints.Length; i++)
        {
            _waypoints[i] = waypoints[i];
        }

    }

    private void Update()
    {
        if (_waypoints.Length > 0)
        {
            CheckWaypointDistance();
        }
    }

    private void CheckWaypointDistance()
    {
        if (!_agent.pathPending && _agent.remainingDistance < 0.2f)
        {
            _animator.SetBool("IsRunning", false);

            if (_waitTimer <= 0f)
            {
                _currentWaypointIndex = (_currentWaypointIndex + 1) % _waypoints.Length;
                _agent.SetDestination(_waypoints[_currentWaypointIndex]);

                _waitTimer = _waitTime;
            }
            else
            {
                _waitTimer -= Time.deltaTime;
            }
        }
        else
        {
            _animator.SetBool("IsRunning", true);
        }

    }
}
