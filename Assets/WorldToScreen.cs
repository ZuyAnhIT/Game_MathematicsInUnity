using UnityEngine;

public class WorldToScreen : MonoBehaviour
{
    void Update()
    {
        // Lệnh này hỏi Camera: "Vị trí 3D của tôi đổi sang Pixel màn hình là bao nhiêu?"
        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position);

        // In kết quả ra bảng Console
        Debug.Log("Location in Screen: " + screenPos);
    }
}