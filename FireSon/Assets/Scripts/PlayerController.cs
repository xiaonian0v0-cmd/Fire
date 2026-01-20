using System;
using UnityEngine;
using UnityEngine.Events;

public class PlayerController : MonoBehaviour
{
    [Header("移动属性")]
    public float moveSpeed = 8f;
    public float jumpForce = 12f;
    public GameObject fireballPrefab; // 火球预制体
    public Transform firePoint;       //拖入刚才创建的FirePoint 子物体
    public int Hp = 3;
    public UnityEvent E_WuDi;



    private Rigidbody2D rb;
    private float moveInput;

    [Header("状态监控")]
    [SerializeField] private bool isGrounded;  // 观察是否在地面
    [SerializeField] private bool CanHurt;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // 1. 左右移动输入
        moveInput = Input.GetAxisRaw("Horizontal");

        // 2. 跳跃输入 (按下W且在地面)
        if (Input.GetKeyDown(KeyCode.W) && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }

        // 3. 翻转角色朝向
        if (moveInput > 0)
        {
            // 旋转 0 度，面向右
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        else if (moveInput < 0)
        {
            // 旋转 180 度，面向左
            transform.rotation = Quaternion.Euler(0, 180, 0);
        }
        if (Input.GetKeyDown(KeyCode.J))
        {
            Shoot();
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            E_WuDi?.Invoke();
        }
    }

    void FixedUpdate()
    {
        // 应用物理位移
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);
    }

    // --- 地面检测逻辑：由子物体触发 ---
    // 注意：这些方法需要放在挂载了对应 Collider 的脚本里。
    // 为了方便，你可以直接把下面这两个方法写在一个新脚本 "GroundDetector" 挂在子物体上，
    // 或者在父物体脚本里写，但需要子物体通过引用调用父物体。

    // 这里推荐一个更解耦的做法：
    // 如果此脚本挂在父物体，我们需要子物体碰撞时通知父物体。
    public void SetGrounded(bool grounded)
    {
        isGrounded = grounded;
    }
    void Shoot()
    {
        Instantiate(fireballPrefab, firePoint.position, firePoint.rotation);
    }
    public void Hurt(int value)
    {
        Hp -= value;
        if (Hp < 0) Hp = 0;
    }
    public void AddHp(int value)
    {
        Hp += value;
    }
}