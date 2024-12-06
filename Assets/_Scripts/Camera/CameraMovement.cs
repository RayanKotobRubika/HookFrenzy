using System;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 150f;

    [SerializeField] private float _minX = 8.5f;
    [SerializeField] private float _maxX = 41.5f;
    [SerializeField] private float _minZ = 4.8f;
    [SerializeField] private float _maxZ = 45f;

    [SerializeField] private Transform _menuTransform;
    [SerializeField] private Transform _gameTransform;
    [SerializeField] private float _transitionSpeed = 5f;
    private Transform _targetPosition;
    private bool _isTransitioning;

    private bool _isRightMousePressed;

    private void Awake()
    {
        _targetPosition = null;
        _isTransitioning = false;
    }

    private void Start()
    {
        transform.position = _menuTransform.position;
        transform.rotation = _menuTransform.rotation;
    }

    private void Update()
    {
        if (_isTransitioning)
        {
            transform.position = Vector3.Lerp(transform.position, _targetPosition.position, _transitionSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, _targetPosition.rotation, _transitionSpeed * Time.deltaTime);

            if (!(Vector3.Distance(transform.position, _targetPosition.position) < 0.05f)) return;
            
            _isTransitioning = false;
            transform.position = _targetPosition.position;
            transform.rotation = _targetPosition.rotation;
            if (_targetPosition == _gameTransform)
                GameManager.Instance.StartPlaying();
            else
                GameManager.Instance.DisplayScore();
        }
        else
        {
            if (Input.GetMouseButtonDown(1))
            {
                StartDragging();
            }
            else if (Input.GetMouseButtonUp(1))
            {
                StopDragging();
            }

            if (_isRightMousePressed)
            {
                MoveCameraWithMouse();
            }
        }
        
    }

    private void StartDragging()
    {
        _isRightMousePressed = true;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void StopDragging()
    {
        _isRightMousePressed = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void MoveCameraWithMouse()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        Vector3 movement = _moveSpeed * Time.deltaTime * new Vector3(-mouseX, 0, -mouseY);

        Vector3 newPosition = transform.position + movement;

        newPosition.x = Mathf.Clamp(newPosition.x, _minX, _maxX);
        newPosition.z = Mathf.Clamp(newPosition.z, _minZ, _maxZ);

        transform.position = newPosition;
    }
    
    public void StartTransition(bool startGame)
    {
        _isTransitioning = true;
        _targetPosition = startGame ? _gameTransform : _menuTransform;
    }
}