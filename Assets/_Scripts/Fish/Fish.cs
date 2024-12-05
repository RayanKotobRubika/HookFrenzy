using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class Fish : MonoBehaviour
{
    public int ComboTime;
    public int ComboLength;
    public int SuccessScore;
    
    private NavMeshAgent _navMeshAgent;
    private List<Transform> _positions;
    [SerializeField] private float _sphereRadius = 5f;

    private void Start()
    {
        if (_navMeshAgent == null)
        {
            _navMeshAgent = GetComponent<NavMeshAgent>();
        }

        _positions = FishManager.Instance.MovePoints;

        MoveToRandomPoint();
    }

    private void Update()
    {
        if (_navMeshAgent.velocity.magnitude <= 0.05f)
        {
            MoveToRandomPoint();
        }
    }

    private void MoveToRandomPoint()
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

    public void Destroy()
    {
        Destroy(gameObject);
        FishManager.Instance.Spawner.RemoveFish();
    }
}