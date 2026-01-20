using UnityEngine;

public class GroundSensor : MonoBehaviour
{
    private PlayerController player;

    void Start()
    {
        // 获取父节点的脚本引用
        player = GetComponentInParent<PlayerController>();
    }

    // 当有物体进入脚下的 BoxCollider2D 时
    private void OnTriggerStay2D(Collider2D collision)
    {
        // 建议给地板设置 Tag 为 "Ground" 或检测 Layer
        if (collision.CompareTag("Ground"))
        {
            player.SetGrounded(true);
            Debug.Log("在地面");
        }
    }

    // 当离开物体时
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Ground"))
        {
            player.SetGrounded(false);
            Debug.Log("离开地面");
        }
    }
}