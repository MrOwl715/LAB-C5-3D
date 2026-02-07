using UnityEngine;

public class Lab7_Movement : MonoBehaviour
{
    // Tham chiếu đến CharacterController
    private CharacterController characterController;

    [Header("Settings")]
    public float speed = 5.0f;
    public float rotationSpeed = 200.0f;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    void Update()
    {
        // 1. Xoay nhân vật (A/D hoặc Trái/Phải)
        float horizontal = Input.GetAxis("Horizontal");
        transform.Rotate(0, horizontal * rotationSpeed * Time.deltaTime, 0);

        // 2. Di chuyển tới/lui (W/S hoặc Lên/Xuống)
        float vertical = Input.GetAxis("Vertical");

        // Hướng di chuyển = Hướng trước mặt nhân vật * Input
        Vector3 forward = transform.TransformDirection(Vector3.forward);

        // 3. Sử dụng SimpleMove()
        // Hàm này nhận vào Vận tốc (Velocity) chứ không phải vị trí
        // Nó tự động áp dụng trọng lực (Gravity) giúp bám dốc/cầu thang
        characterController.SimpleMove(forward * vertical * speed);
    }
}