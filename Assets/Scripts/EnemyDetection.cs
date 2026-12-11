
using UnityEngine;

public class EnemyDetection : MonoBehaviour
{
    // 主角
    public Transform player;

    // 子弹预制体
    public GameObject bulletPrefab;

    // 枪口发射点
    public Transform firePoint;

    // 侦测范围
    public float detectionRange = 5f;

    // 瞄准时间
    public float aimTime = 0.8f;

    // 射击间隔
    public float fireCooldown = 1.5f;

    private EnemyPatrol patrol;
    private Rigidbody2D rb;

    private bool isAlert;
    private float nextFireTime;

    void Start()
    {
        patrol = GetComponent<EnemyPatrol>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (player == null)
            return;

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance <= detectionRange)
        {
            if (!isAlert)
            {
                isAlert = true;

                if (patrol != null)
                    patrol.enabled = false;

                nextFireTime = Time.time + aimTime;

                Debug.Log("敌人发现主角！");
            }

            if (Time.time >= nextFireTime)
            {
                Shoot();
                nextFireTime = Time.time + fireCooldown;
            }
        }
        else if (isAlert)
        {
            isAlert = false;

            if (patrol != null)
                patrol.enabled = true;

            Debug.Log("敌人丢失目标，恢复巡逻！");
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null)
        {
            Debug.LogWarning("请绑定子弹预制体和枪口发射点！");
            return;
        }

        // 计算朝向主角的方向
        Vector2 direction =
            ((Vector2)player.position -
            (Vector2)firePoint.position).normalized;

        // 根据主角位置调整枪口左右方向
        float facing = player.position.x >= transform.position.x
            ? 1f : -1f;

        firePoint.localPosition = new Vector3(
            Mathf.Abs(firePoint.localPosition.x) * facing,
            firePoint.localPosition.y,
            firePoint.localPosition.z
        );

        // 创建子弹
        GameObject bullet = Instantiate(
            bulletPrefab,
            firePoint.position,
            Quaternion.identity
        );

        // 初始化子弹
        EnemyBullet bulletScript =
            bullet.GetComponent<EnemyBullet>();

        if (bulletScript != null)
        {
            bulletScript.Initialize(direction, transform);
        }

        Debug.Log("敌人射击！");
    }
}
