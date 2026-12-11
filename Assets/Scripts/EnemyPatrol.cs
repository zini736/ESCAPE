
using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    // 移动速度
    public float moveSpeed = 2f;

    // 单侧巡逻距离
    public float patrolDistance = 3f;

    // 转身等待时间
    public float waitTime = 0.5f;

    private Rigidbody2D rb;
    private float startX;
    private int direction = 1;
    private float waitTimer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startX = transform.position.x;
    }

    void FixedUpdate()
    {
        // 到达边界后的等待
        if (waitTimer > 0)
        {
            waitTimer -= Time.fixedDeltaTime;
            rb.velocity = new Vector2(0, rb.velocity.y);
            return;
        }

        // 检查巡逻边界
        if (direction == 1 &&
            transform.position.x >= startX + patrolDistance)
        {
            TurnAround();
            return;
        }

        if (direction == -1 &&
            transform.position.x <= startX - patrolDistance)
        {
            TurnAround();
            return;
        }

        // 敌人移动
        rb.velocity = new Vector2(
            direction * moveSpeed,
            rb.velocity.y
        );
    }

    void TurnAround()
    {
        direction *= -1;
        waitTimer = waitTime;
        rb.velocity = new Vector2(0, rb.velocity.y);
    }
}
