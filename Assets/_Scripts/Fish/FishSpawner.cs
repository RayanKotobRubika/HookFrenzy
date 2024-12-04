using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

[Serializable]
public class FishOdds
{
    public FishMovement Fish;
    public int Odds;
}

public class FishSpawner : MonoBehaviour
{ 
    public float SpawnRadius = 1f; 
    public int NumberOfFish = 10; 
    
    public List<FishOdds> FishesPrefabsOdds;
    
    private List<Transform> _spawnPoints;

    private void Start()
    {
        _spawnPoints = FishManager.Instance.MovePoints;
        
        SpawnFish();
    }

    private void SpawnFish()
    {
        for (int i = 0; i < NumberOfFish; i++)
        {
            int totalOdds = FishesPrefabsOdds.Sum(fish => fish.Odds);

            int randomValue = Random.Range(0, totalOdds);

            foreach (FishOdds fish in FishesPrefabsOdds)
            {
                randomValue -= fish.Odds;

                if (randomValue >= 0) continue;
                
                Vector3 randomPosition = _spawnPoints[Random.Range(0, _spawnPoints.Count)].position;
            
                Vector3 randomOffset = Random.insideUnitSphere * SpawnRadius;
                Vector3 randomDestination = randomPosition + randomOffset;
                    
                if (randomDestination != Vector3.zero)
                {
                    Instantiate(fish.Fish, randomDestination, Quaternion.identity, transform);
                }

                break;
            }
        }
    }
}