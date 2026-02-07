using UnityEngine;

public class OneWayPlatform3D : MonoBehaviour
{
    private Collider platformCollider;
    private Transform player;

    void Start()
    {
        platformCollider = GetComponent<Collider>();
        // Tìm Player theo Tag (nhớ gán Tag "Player" cho nhân vật)
        // Hoặc kéo thả thủ công trong Inspector
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (player == null) return;

        // Logic đơn giản:
        // Nếu chân Player (vị trí Y) đang ở CAO HƠN sàn -> Bật va chạm (để đứng lên được)
        // Nếu chân Player ở THẤP HƠN sàn -> Tắt va chạm (để nhảy xuyên qua được)

        // Cộng thêm 0.5f để trừ hao độ dày của sàn
        if (player.position.y > transform.position.y + 0.5f)
        {
            Physics.IgnoreCollision(player.GetComponent<Collider>(), platformCollider, false);
        }
        else
        {
            Physics.IgnoreCollision(player.GetComponent<Collider>(), platformCollider, true);
        }
    }
}