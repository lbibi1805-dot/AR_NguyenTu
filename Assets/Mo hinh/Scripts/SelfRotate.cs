using UnityEngine;

public class SelfRotate : MonoBehaviour
{
    public float speed = 100f;          // tốc độ quay (độ/giây)
    public Vector3 axis = Vector3.up;   // trục quay (mặc định Y)

    void Update()
    {
        // Quay tại chỗ
        transform.Rotate(axis, speed * Time.deltaTime, Space.Self);
    }
}
