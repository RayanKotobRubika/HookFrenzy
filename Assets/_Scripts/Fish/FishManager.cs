using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class FishManager : MonoBehaviour
{
    public static FishManager Instance { get; private set; }

    public List<Transform> MovePoints;
    public Camera MainCamera;

    private FishMovement _selectedFish;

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
        
        if (_selectedFish != null)
        {
        }
    }

    private void TrySelectFish()
    {
        if (!Input.GetMouseButtonDown(0)) return;
        
        Ray ray = MainCamera.ScreenPointToRay(Input.mousePosition);

        if (!Physics.Raycast(ray, out RaycastHit hit)) return;
        
        FishMovement fish = hit.collider.GetComponent<FishMovement>();

        if (fish != null)
        {
            _selectedFish = fish;
            ComboManager.Instance.StartCombo(5, _selectedFish);
        }
    }
}
