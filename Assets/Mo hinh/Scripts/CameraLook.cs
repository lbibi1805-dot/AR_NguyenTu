using UnityEngine;

public class CameraLook : MonoBehaviour
{
    public float sensitivity = 200f;

    private float xRotation = 0f;
    private float yRotation = 0f;
    private bool isDragging = false;

    void Start()
    {
        Vector3 angles = transform.eulerAngles;
        xRotation = angles.x;
        yRotation = angles.y;
    }

    void Update()
    {
        
    }

    public bool isClickAndDrag;

    public void OnClickAndDrag()
    {
        Vector3 angles = transform.eulerAngles;
        xRotation = angles.x;
        yRotation = angles.y;
        isClickAndDrag = true;
    }

    private void HandleClickAndDrag()
    {
        if(!isClickAndDrag) return;
        // Nhấn giữ chuột phải để xoay
        if (Input.GetMouseButtonDown(1))
        {
            isDragging = true;
            Cursor.lockState = CursorLockMode.Locked;
        }
        if (Input.GetMouseButtonUp(1))
        {
            isDragging = false;
            Cursor.lockState = CursorLockMode.None;
        }

        if (isDragging)
        {
            float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;

            yRotation += mouseX;
            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, -90f, 90f); // giới hạn nhìn lên/xuống

            transform.rotation = Quaternion.Euler(xRotation, yRotation, 0f);
        }
    }
}
