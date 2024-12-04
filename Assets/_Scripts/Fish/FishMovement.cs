using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class FishMovement : MonoBehaviour
{
    private NavMeshAgent _navMeshAgent;
    private List<Transform> _positions;
    [SerializeField] private float _sphereRadius = 5f;

    private void Start()
    {
        if (_navMeshAgent == null)
        {
            _navMeshAgent = GetComponent<NavMeshAgent>();
        }

        _positions = FishMovementManager.Instance.MovePoints;

        MoveToRandomPoint();
    }

    private void Update()
    {
        if (_navMeshAgent.velocity.magnitude <= 0.05f)
        {
            MoveToRandomPoint();
        }
    }

    public void MoveToRandomPoint()
    {
        if (_positions.Count == 0)
        {
            Debug.LogWarning("No positions assigned for fish movement.");
            return;
        }

        Vector3 randomBasePosition = _positions[Random.Range(0, _positions.Count)].position;

        Vector3 randomOffset = Random.insideUnitSphere * _sphereRadius;
        Vector3 randomDestination = randomBasePosition + randomOffset;

        if (NavMesh.SamplePosition(randomDestination, out NavMeshHit hit, _sphereRadius, NavMesh.AllAreas))
        {
            _navMeshAgent.SetDestination(hit.position);
        }
        else
        {
            Debug.LogWarning("Failed to find a valid point on the NavMesh.");
        }
    }
}