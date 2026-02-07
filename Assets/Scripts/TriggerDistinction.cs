using UnityEngine;

public class TriggerDistinction : MonoBehaviour
{
    // 1. Xử lý va chạm CỨNG (Collision)
    // Dùng cho: Tường, đất, chướng ngại vật đẩy lùi người chơi
    private void OnCollisionEnter(Collision collision)
    {
        // Tham số là 'Collision' (chứa thông tin lực, điểm va chạm...)
        Debug.Log($"<color=red>Bốp! Đụng trúng tường cứng:</color> {collision.gameObject.name}");

        // Đổi màu Player thành đỏ khi đụng tường
        GetComponent<Renderer>().material.color = Color.red;
    }

    // 2. Xử lý đi XUYÊN QUA (Trigger)
    // Dùng cho: Ăn tiền (Coin), Checkpoint, Bẫy chông, Cửa tự động
    private void OnTriggerEnter(Collider other)
    {
        // Tham số là 'Collider' (chỉ là cái vỏ va chạm)
        Debug.Log($"<color=green>Ting ting! Đi qua vùng Trigger:</color> {other.gameObject.name}");

        // Đổi màu Player thành xanh khi đi qua vùng Trigger
        GetComponent<Renderer>().material.color = Color.green;

        // Ví dụ: Nếu đây là đồng tiền, ta sẽ ẩn nó đi
        // other.gameObject.SetActive(false); 
    }
}