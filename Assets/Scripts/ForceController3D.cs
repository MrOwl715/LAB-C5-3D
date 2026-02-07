using UnityEngine;

public class ForceController3D : MonoBehaviour
{
    private Rigidbody rb;
    public float jumpForce = 5f;
    public float dashForce = 10f;

    void Start()
    {
        // Lấy component Rigidbody gắn trên vật thể này
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // 1. Nhảy lên (Dùng ForceMode.Impulse để tạo lực giật tức thì)
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }

        // 2. Phóng tới phía trước (Húc vào vật cản)
        if (Input.GetKeyDown(KeyCode.F))
        {
            // Vector3.forward là hướng trục Z xanh dương (0, 0, 1)
            // Muốn phóng theo hướng camera nhìn thì dùng transform.forward
            rb.AddForce(Vector3.forward * dashForce, ForceMode.Impulse);
        }
    }

    // Debug va chạm để biết đã đụng trúng Cube chưa
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Đã húc vào: " + collision.gameObject.name);
        // Đổi màu vật bị húc cho ngầu
        collision.gameObject.GetComponent<Renderer>().material.color = Color.red;
    }
}