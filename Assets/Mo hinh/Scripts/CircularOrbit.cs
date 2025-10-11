using UnityEngine;

public class CircularOrbit : MonoBehaviour
{
    public Transform target;       // GameObject B (tâm quay)
    public float radius = 5f;      // Bán kính
    public float speed = 1f;       // Tốc độ quay
    public float startAngle = 0f;  // Góc bắt đầu (độ)
    public Vector3 axis = Vector3.up; // Trục quay (mặc định quanh trục Y)

    private float angle; // Lưu góc hiện tại (radian)

    void Start()
    {
        // Chuyển góc độ sang radian
        angle = startAngle * Mathf.Deg2Rad;
    }

    void Update()
    {
        if (target == null) return;

        // Tăng góc theo thời gian
        angle += speed * Time.deltaTime;

        // Tính toạ độ trên mặt phẳng XZ
        float x = Mathf.Cos(angle) * radius;
        float z = Mathf.Sin(angle) * radius;

        // Xoay vector theo trục bất kỳ
        Vector3 offset = new Vector3(x, 0, z);
        offset = Quaternion.AngleAxis(startAngle, axis) * offset;

        transform.position = target.position + offset;

        // Nếu muốn A luôn nhìn về B
        // transform.LookAt(target);
    }
}
