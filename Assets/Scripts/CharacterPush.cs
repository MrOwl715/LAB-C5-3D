using UnityEngine;

public class CharacterPush : MonoBehaviour
{
    // Lực đẩy
    public float pushPower = 2.0f;

    // Hàm này tự động chạy khi CharacterController va chạm với Collider khác
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // 1. Lấy Rigidbody của vật bị va chạm
        Rigidbody body = hit.collider.attachedRigidbody;
        // 2. Kiểm tra điều kiện:
        // - Vật đó phải có Rigidbody
        // - Vật đó không được tích Kinematic (để còn di chuyển được)
        if (body == null || body.isKinematic)
        {
            return;
        }

        // 3. Không đẩy vật nếu đang đứng lên nó (đẩy xuống dưới)
        if (hit.moveDirection.y < -0.3)
        {
            return;
        }

        // 4. Tính toán hướng đẩy (chỉ đẩy ngang, không đẩy lên/xuống)
        Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);

        // 5. Tác động lực
        body.linearVelocity = pushDir * pushPower;
    }
}