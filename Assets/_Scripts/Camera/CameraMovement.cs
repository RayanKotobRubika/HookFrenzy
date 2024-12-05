using System;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public float moveSpeed = 250f;

    private bool isRightMousePressed;
    private Vector3 originalMousePosition;

    void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            StartDragging();
        }
        else if (Input.GetMouseButtonUp(1))
        {
            StopDragging();
        }

        if (isRightMousePressed)
        {
            MoveCameraWithMouse();
        }
    }

    private void StartDragging()
    {
        isRightMousePressed = true;

        // Save the original mouse position
        originalMousePosition = Input.mousePosition;

        // Make the cursor invisible and lock it
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void StopDragging()
    {
        isRightMousePressed = false;

        // Restore the mouse position
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Cursor.SetCursor(null, originalMousePosition, CursorMode.Auto);
    }

    private void MoveCameraWithMouse()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        // Movement in world space
        Vector3 movement = moveSpeed * Time.deltaTime * new Vector3(-mouseX, 0, -mouseY);
        transform.Translate(movement, Space.World);
    }
}