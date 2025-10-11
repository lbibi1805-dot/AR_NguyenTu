using UnityEngine;

public class OrbitalCameraController : MonoBehaviour
{
    public Transform target;              // Object để quan sát
    public float distance;           // Khoảng cách ban đầu
    public float zoomSpeed = 1f;
    public float minDistance;
    public float maxDistance;

    public float rotationSpeed = 5f;
    public float panSpeed = 0.1f;

    private float currentX = 0f;
    private float currentY = 0f;

    private Vector3 lastMousePosition;
    public float sensitivity = 200f;
    private float xRotation = 0f;
    private float yRotation = 0f;
    private bool isDragging = false;
    public bool isModeAroundTarget;

    void Update()
    {
        if(isModeAroundTarget)
        {
            MouseInput();
            TouchInput();
        }
        else
        {
            HandleClickAndDrag();
        }
    }

    public void OnCameraAroundTarget(Transform target, float distance)
    {
        this.target = target;
        this.distance = distance;
        isModeAroundTarget = true;
    }

    public void OnClickAndDrag(Vector3 targetPosition, Vector3 angles)
    {
        transform.position = targetPosition;
        transform.localEulerAngles = angles;
        Vector3 a = transform.eulerAngles;
        xRotation = a.x;
        yRotation = a.y;
        isModeAroundTarget = false;
    }

    private void HandleClickAndDrag()
    {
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

    private void MouseInput()
    {
        // ===== Xử lý xoay bằng chuột (click chuột phải) =====
        if (Input.GetMouseButton(1)) // Chuột phải
        {
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");

            currentX += mouseX * rotationSpeed;
            currentY -= mouseY * rotationSpeed;
            currentY = Mathf.Clamp(currentY, -85, 85);
        }

        // ===== Xử lý zoom bằng scroll chuột =====
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        distance -= scroll * zoomSpeed;
        distance = Mathf.Clamp(distance, minDistance, maxDistance);

        // ===== Di chuyển (pan) bằng chuột giữa =====
        if (Input.GetMouseButton(2))
        {
            Vector3 delta = Input.mousePosition - lastMousePosition;
            Vector3 right = transform.right;
            Vector3 up = transform.up;

            Vector3 pan = (-right * delta.x + -up * delta.y) * panSpeed * Time.deltaTime * 100f;
            target.position += pan;
        }
        lastMousePosition = Input.mousePosition;
    }

    private void TouchInput()
    {
        // ===== Cảm ứng trên điện thoại =====
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Moved)
            {
                currentX += touch.deltaPosition.x * rotationSpeed * 0.1f;
                currentY -= touch.deltaPosition.y * rotationSpeed * 0.1f;
                currentY = Mathf.Clamp(currentY, -85, 85);
            }
        }
        else if (Input.touchCount == 2)
        {
            Touch t0 = Input.GetTouch(0);
            Touch t1 = Input.GetTouch(1);

            // Bỏ qua nếu một trong hai ngón mới chạm xuống
            if (t0.phase == TouchPhase.Began || t1.phase == TouchPhase.Began)
                return;

            if (t0.phase == TouchPhase.Moved || t1.phase == TouchPhase.Moved)
            {
                Vector2 prevT0 = t0.position - t0.deltaPosition;
                Vector2 prevT1 = t1.position - t1.deltaPosition;

                float prevDist = (prevT0 - prevT1).magnitude;
                float currDist = (t0.position - t1.position).magnitude;

                float deltaDist = prevDist - currDist;
                distance += deltaDist * zoomSpeed * 0.01f;
                distance = Mathf.Clamp(distance, minDistance, maxDistance);
            }
        }
    }

    void LateUpdate()
    {
        if (isModeAroundTarget)
        {
            Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);
            Vector3 dir = new Vector3(0, 0, -distance);
            transform.position = target.position + rotation * dir;
            transform.LookAt(target);
        }
    }
}
