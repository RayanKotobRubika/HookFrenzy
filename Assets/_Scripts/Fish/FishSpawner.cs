using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;

public class FishSpawner : MonoBehaviour
{
    public GameObject FishPrefab; 
    public float SpawnRadius = 10f; 
    public int NumberOfFish = 10; 

    void Start()
    {
        SpawnFish();
    }

    void SpawnFish()
    {
        for (int i = 0; i < NumberOfFish; i++)
        {
            Vector3 randomPosition = GetRandomPointOnNavMesh();
            if (randomPosition != Vector3.zero)
            {
                Instantiate(FishPrefab, randomPosition, Quaternion.identity);
            }
        }
    }

    Vector3 GetRandomPointOnNavMesh()
    {
        Vector3 randomDirection = Random.insideUnitSphere * SpawnRadius;
        randomDirection += transform.position;

        if (NavMesh.SamplePosition(randomDirection, out NavMeshHit hit, SpawnRadius, NavMesh.AllAreas))
        {
            return hit.position;
        }

        return Vector3.zero; 
    }
}