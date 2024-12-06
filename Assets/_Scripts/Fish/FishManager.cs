using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class FishManager : MonoBehaviour
{
    public static FishManager Instance { get; private set; }

    public FishSpawner Spawner;
    public List<Transform> MovePoints;
    public Camera MainCamera;

    private Fish _selectedFish;

    private void Awake()
    {
        if (Instance != null && Instance != this) 
        { 
            Destroy(this);
            return;
        } 
        Instance = this;

        _selectedFish = null;
    }

    private void Update()
    {
        TrySelectFish();
    }

    private void TrySelectFish()
    {
        if (!Input.GetMouseButtonDown(0)) return;
        
        AudioManager.Instance.PlaySFX("Click");
        
        Ray ray = MainCamera.ScreenPointToRay(Input.mousePosition);

        if (!Physics.Raycast(ray, out RaycastHit hit)) return;

        if (!hit.collider.TryGetComponent(out Fish fish)) return;
        
        _selectedFish = fish;
        ComboManager.Instance.StartCombo(_selectedFish);

    }
}
