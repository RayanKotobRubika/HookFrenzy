using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class FishManager : MonoBehaviour
{
    public static FishManager Instance { get; private set; }
    [SerializeField] private GameObject _waterVFX;
    [SerializeField] private Transform _VFXParent;

    public FishSpawner Spawner;
    public List<Transform> MovePoints;
    public Camera RenderTextureCamera;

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
        TrySelectTrigger();
    }
    
    private void TrySelectTrigger()
    {
        if (!Input.GetMouseButtonDown(0)) return;
        
        if (GameManager.Instance.InputLocked) return;

        Vector3 mousePosition = Input.mousePosition;

        Rect renderTextureViewport = RenderTextureCamera.rect;
        Vector2 renderTextureSize = new Vector2(renderTextureViewport.width * Screen.width, renderTextureViewport.height * Screen.height);

        Vector2 renderTexturePosition = new Vector2(
            mousePosition.x - renderTextureViewport.x * Screen.width,
            mousePosition.y - renderTextureViewport.y * Screen.height
        );

        if (renderTexturePosition.x < 0 || renderTexturePosition.y < 0 || 
            renderTexturePosition.x > renderTextureSize.x || renderTexturePosition.y > renderTextureSize.y)
        {
            return; 
        }

        Vector3 viewportPoint = new Vector3(
            renderTexturePosition.x / renderTextureSize.x,
            renderTexturePosition.y / renderTextureSize.y,
            0
        );

        Ray ray = RenderTextureCamera.ViewportPointToRay(viewportPoint);

        Debug.DrawRay(ray.origin, ray.direction * 100, Color.red, 2f);

        RaycastHit[] hits = Physics.RaycastAll(ray);

        foreach (RaycastHit hit in hits)
        {
            if (!hit.collider.isTrigger) continue;
            
            Vector3 hitLocation = hit.point;
            Instantiate(_waterVFX, hitLocation, Quaternion.identity, _VFXParent);
            return;
        }
    }


    private void TrySelectFish()
    {
        if (!Input.GetMouseButtonDown(0)) return;
        
        if (GameManager.Instance.InputLocked) return;

        AudioManager.Instance.PlaySFX("Click");

        Vector3 mousePosition = Input.mousePosition;

        Rect renderTextureViewport = RenderTextureCamera.rect;
        Vector2 renderTextureSize = new Vector2(renderTextureViewport.width * Screen.width, renderTextureViewport.height * Screen.height);

        Vector2 renderTexturePosition = new Vector2(
            mousePosition.x - renderTextureViewport.x * Screen.width,
            mousePosition.y - renderTextureViewport.y * Screen.height
        );

        if (renderTexturePosition.x < 0 || renderTexturePosition.y < 0 || 
            renderTexturePosition.x > renderTextureSize.x || renderTexturePosition.y > renderTextureSize.y)
        {
            return; 
        }

        Vector3 viewportPoint = new Vector3(
            renderTexturePosition.x / renderTextureSize.x,
            renderTexturePosition.y / renderTextureSize.y,
            0
        );

        Ray ray = RenderTextureCamera.ViewportPointToRay(viewportPoint);

        Debug.DrawRay(ray.origin, ray.direction * 100, Color.red, 2f);

        if (!Physics.Raycast(ray, out RaycastHit hit)) return;

        if (!hit.collider.TryGetComponent(out Fish fish)) return;

        if (fish == _selectedFish) return;

        if (_selectedFish != null)
        {
            Destroy(_selectedFish.gameObject);    
        }
        
        _selectedFish = fish;
        ComboManager.Instance.StartCombo(_selectedFish);
    }
}
