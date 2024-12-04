using System;
using System.Collections.Generic;
using UnityEngine;

public class FishMovementManager : MonoBehaviour
{
    public static FishMovementManager Instance { get; private set; }

    public List<Transform> MovePoints;

    private void Awake()
    {
        if (Instance != null && Instance != this) 
        { 
            Destroy(this);
            return;
        } 
        Instance = this;

        PreInitialize();
    }

    private void PreInitialize()
    {
    }
    
}
