using UnityEngine;

public class ConveyorFix : MonoBehaviour
{
    public float speed = 5.0f;
    public Vector3 direction = Vector3.right; // Mặc định đẩy sang phải (Trục X đỏ)

    void OnTriggerStay(Collider other)
    {
        // Debug để xem có nhận diện được Player không
        // Nếu Console không hiện dòng này -> Bạn chưa bật "Is Trigger" hoặc Collider quá bé
        // Debug.Log("Có vật đang đứng trên băng chuyền: " + other.name);

        CharacterController player = other.GetComponent<CharacterController>();

        if (player != null)
        {
            // SimpleMove tự lo trọng lực, ta chỉ cần đẩy theo hướng
            player.SimpleMove(direction * speed);
        }
    }
}