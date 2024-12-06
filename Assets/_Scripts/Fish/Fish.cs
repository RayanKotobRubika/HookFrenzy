using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class Fish : MonoBehaviour
{
    [HideInInspector] public int ComboTime;
    [HideInInspector] public int ComboLength;
    [HideInInspector] public int SuccessScore;
    
    [field:SerializeField] public GameObject CatchVFX { get; private set; }
    [field:SerializeField] public Vector3 Offset { get; private set; }
    public Transform VFXParent;
    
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
        Vector3 randomBasePosition = _positions[Random.Range(0, _positions.Count)].position;

        Vector3 randomOffset = Random.insideUnitSphere * _sphereRadius;
        Vector3 randomDestination = randomBasePosition + randomOffset;

        if (!NavMesh.SamplePosition(randomDestination, out NavMeshHit hit, _sphereRadius, NavMesh.AllAreas)) return;
        
        _navMeshAgent.SetDestination(hit.position);
    }

    public void Destroy()
    {
        Destroy(gameObject);
        FishManager.Instance.Spawner.RemoveFish();
    }
}