using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class FishSpawner : MonoBehaviour
{ 
    [Header("General")]
    public float SpawnRadius = 1f;
    public int InitialFishNumber = 10;
    
    [Header("Thresholds")]
    public int MinFishNumber = 5;
    public int LowFishThreshold = 7;
    public int HighFishThreshold = 15;
    public int MaxFishNumber = 20;

    private int _currentFishNumber;

    [Header("Probabilities")]
    public int LowSpawnChancePercentagePerSecond = 40;
    public int SpawnChancePercentagePerSecond = 20;
    public int HighSpawnChancePercentagePerSecond = 10;
    private float _highSpawnProbabilityPerSecond;
    private float _lowSpawnProbabilityPerSecond;
    private float _spawnProbabilityPerSecond;

    private float _timer;
    
    [Header("Fish Data")]
    public List<FishOdds> FishesPrefabsOdds;
    
    private List<Transform> _spawnPoints;

    private void Start()
    {
        _spawnPoints = FishManager.Instance.MovePoints;
        _currentFishNumber = 0;
        _highSpawnProbabilityPerSecond = HighSpawnChancePercentagePerSecond * 0.01f;
        _lowSpawnProbabilityPerSecond = LowSpawnChancePercentagePerSecond * 0.01f;
        _spawnProbabilityPerSecond = SpawnChancePercentagePerSecond * 0.01f;
        _timer = 1f;
        
        InitialFishSpawn();
    }

    private void Update()
    {
        if (_currentFishNumber == MaxFishNumber)
        {
            return;
        }
        
        if (_currentFishNumber < MinFishNumber)
        {
            SpawnFish();
        }
        
        _timer -= Time.deltaTime;

        if (!(_timer <= 0)) return;
        
        TrySpawnFish();
        _timer = 1;
    }

    private void InitialFishSpawn()
    {
        for (int i = 0; i < InitialFishNumber; i++)
        {
            SpawnFish();
        }
    }

    private void TrySpawnFish()
    {
        float randomFloat = Random.Range(0f, 1f);
        Debug.Log("Random Float : "+randomFloat);

        if (_currentFishNumber <= LowFishThreshold)
        {
            Debug.Log(_currentFishNumber +" = Low");
            if (randomFloat <= _lowSpawnProbabilityPerSecond)
                SpawnFish();
        }
        else if (_currentFishNumber <= HighFishThreshold)
        {
            Debug.Log(_currentFishNumber +" = Mid");
            if (randomFloat <= _spawnProbabilityPerSecond)
                SpawnFish();
        }
        else if (_currentFishNumber < MaxFishNumber)
        {
            Debug.Log(_currentFishNumber +" = High");
            if (randomFloat <= _highSpawnProbabilityPerSecond)
                SpawnFish();
        }
    }

    private void SpawnFish()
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
                Fish instantiatedFish = Instantiate(fish.Fish, randomDestination, Quaternion.identity, transform);
                instantiatedFish.ComboLength = fish.ComboSize;
                instantiatedFish.ComboTime = fish.ComboTime;
                instantiatedFish.SuccessScore = fish.SuccessScore;

                _currentFishNumber++;
            }

            break;
        }
    }

    public void RemoveFish()
    {
        _currentFishNumber--;
    }
}