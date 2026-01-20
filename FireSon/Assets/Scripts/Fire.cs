using UnityEngine;

public class Fire : MonoBehaviour
{
    [Header("移动设置")]
    public float speed = 12f;      // 飞行速度
    public float lifeTime = 3f;    // 存活时间（秒）

    [Header("攻击设置")]
    public int damage = 10;        // 预留伤害值

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // 核心逻辑：获取火球生成时的右方向 (transform.right)
        // 只要 Player 翻转了，FirePoint 的 transform.right 也会指向正确方向
        rb.velocity = transform.right * speed;

        // 软件工程好习惯：定时销毁，防止对象池溢出导致内存泄露
        Destroy(gameObject,lifeTime);
    }

    // 预留：当火球碰到敌人时的逻辑
    private void OnTriggerEnter2D(Collider2D other)
    {
        /*if (other.CompareTag("Enemy"))
        {
            // TODO: 调用敌人的受伤函数
            Debug.Log("击中了敌人！造成伤害：" + damage);

            // 击中后立刻销毁
            Destroy(gameObject);
        }*/
        if (other.CompareTag("Ground"))
        {
            // 碰到墙壁或地面也销毁
            Destroy(gameObject);
        }
    }
}