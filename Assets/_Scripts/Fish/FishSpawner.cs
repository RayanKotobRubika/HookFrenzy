using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using Random = UnityEngine.Random;

public class FishSpawner : MonoBehaviour
{ 
    [Header("General")]
    public float SpawnRadius = 1f;
    public int InitialFishNumber = 10;
    public Transform VFXParent;
    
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
    }

    private void Update()
    {
        if (!GameManager.Instance.InGame) return;
        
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

    public void InitialFishSpawn()
    {
        for (int i = 0; i < InitialFishNumber; i++)
        {
            SpawnFish();
        }
    }

    public void DespawnAllFish()
    {
        Fish[] fishes = GetComponentsInChildren<Fish>();
        foreach (Fish fish in fishes)
        {
            fish.Destroy();
        }
    }

    private void TrySpawnFish()
    {
        float randomFloat = Random.Range(0f, 1f);

        if (_currentFishNumber <= LowFishThreshold)
        {
            if (randomFloat <= _lowSpawnProbabilityPerSecond)
                SpawnFish();
        }
        else if (_currentFishNumber <= HighFishThreshold)
        {
            if (randomFloat <= _spawnProbabilityPerSecond)
                SpawnFish();
        }
        else if (_currentFishNumber < MaxFishNumber)
        {
            if (randomFloat <= _highSpawnProbabilityPerSecond)
                SpawnFish();
        }
    }
    
    private void TryDespawnFish()
    {
        float randomFloat = Random.Range(0f, 1f);

        if (_currentFishNumber <= LowFishThreshold)
        {
            if (randomFloat <= _lowSpawnProbabilityPerSecond)
                SpawnFish();
        }
        else if (_currentFishNumber <= HighFishThreshold)
        {
            if (randomFloat <= _spawnProbabilityPerSecond)
                SpawnFish();
        }
        else if (_currentFishNumber < MaxFishNumber)
        {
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
                instantiatedFish.VFXParent = VFXParent;

                _currentFishNumber++;
            }

            break;
        }
    }

    private void DespawnFish()
    {
        
    }

    public void RemoveFish()
    {
        _currentFishNumber--;
    }
}