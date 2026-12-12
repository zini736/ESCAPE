
using UnityEngine;

public class EnemyDetection : MonoBehaviour
{
    [Header("目标设置")]
    public Transform player;
    public GameObject bulletPrefab;
    public Transform firePoint;
    public GameObject capturedPanel;

    [Header("战斗设置")]
    public float detectionRange = 5f;
    public float aimTime = 0.8f;
    public float fireCooldown = 1.5f;

    [Header("抓捕设置")]
    public float captureSpeed = 2f;
    public float captureDistance = 1f;

    [Header("押送设置")]
    public float carrySpeed = 1.5f;
    public float carryDuration = 3f;

    private EnemyPatrol patrol;
    private Rigidbody2D rb;
    private PlayerHealth playerHealth;

    private bool isAlert;
    private bool captureStarted;
    private bool captureComplete;
    private bool isCarrying;

    private float nextFireTime;
    private float carryTimer;

    private Vector3 carryOffset;

    void Start()
    {
        if (capturedPanel != null)
        {
            capturedPanel.SetActive(false);
        }
        patrol = GetComponent<EnemyPatrol>();
        rb = GetComponent<Rigidbody2D>();

        if (player != null)
        {
            playerHealth =
                player.GetComponent<PlayerHealth>();
        }

        if (rb == null)
        {
            Debug.LogError("敌人缺少 Rigidbody2D！");
        }

        if (playerHealth == null)
        {
            Debug.LogError("没有找到主角的 PlayerHealth！");
        }
    }

    void Update()
    {
        if (player == null || playerHealth == null || rb == null)
            return;

        // 主角死亡
        if (playerHealth.IsDead)
        {
            StopEnemy();
            return;
        }

        // 主角倒地，开始抓捕
        if (playerHealth.IsDown)
        {
            HandleCapture();
            return;
        }

        // 主角正常时进行侦测
        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance <= detectionRange &&
            !Physics2D.Raycast(transform.position, player.position - transform.position,
                distance, LayerMask.GetMask("Destructible")))
        {
            if (!isAlert)
            {
                isAlert = true;

                if (patrol != null)
                    patrol.enabled = false;

                nextFireTime = Time.time + aimTime;

                Debug.Log("敌人发现主角！");
            }

            rb.velocity = new Vector2(
                0,
                rb.velocity.y
            );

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

    // 抓捕与押送
    void HandleCapture()
    {
        // 第一次进入抓捕状态
        if (!captureStarted)
        {
            captureStarted = true;
            isAlert = false;

            if (patrol != null)
                patrol.enabled = false;

            // 清除场景中的敌人子弹
            EnemyBullet[] bullets =
                FindObjectsOfType<EnemyBullet>();

            foreach (EnemyBullet bullet in bullets)
            {
                Destroy(bullet.gameObject);
            }

            Debug.Log("主角倒地，敌人开始抓捕！");
        }

        // 已经抓住主角，开始押送
        if (isCarrying)
        {
            rb.velocity = new Vector2(
                carrySpeed,
                rb.velocity.y
            );

            player.position =
                transform.position + carryOffset;

            carryTimer += Time.deltaTime;

            if (carryTimer >= carryDuration)
            {
                // 停止敌人移动
                StopEnemy();

                // 结束押送状态
                isCarrying = false;

                // 显示被捕结局面板
                if (capturedPanel != null)
                {
                    capturedPanel.SetActive(true);
                }

                Debug.Log("主角已被带走，被捕结局显示！");
            }

            return;
        }

        // 已经完成抓捕
        if (captureComplete)
            return;

        // 计算敌人与主角的距离
        float distanceX =
            player.position.x - transform.position.x;

        // 到达主角身边
        if (Mathf.Abs(distanceX) <= captureDistance)
        {
            rb.velocity = new Vector2(
                0,
                rb.velocity.y
            );

            captureComplete = true;

            // 保存主角相对敌人的位置
            carryOffset =
                player.position - transform.position;

            isCarrying = true;
            carryTimer = 0f;

            Debug.Log("敌人抓住主角，开始押送！");

            return;
        }

        // 向主角移动
        float direction = Mathf.Sign(distanceX);

        rb.velocity = new Vector2(
            direction * captureSpeed,
            rb.velocity.y
        );
    }

    // 停止敌人
    void StopEnemy()
    {
        if (patrol != null)
            patrol.enabled = false;

        rb.velocity = new Vector2(
            0,
            rb.velocity.y
        );
    }

    // 发射子弹
    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null)
            return;

        Vector2 direction =
            ((Vector2)player.position -
            (Vector2)firePoint.position).normalized;

        float facing =
            player.position.x >= transform.position.x
            ? 1f : -1f;

        firePoint.localPosition = new Vector3(
            Mathf.Abs(firePoint.localPosition.x) * facing,
            firePoint.localPosition.y,
            firePoint.localPosition.z
        );

        GameObject bullet = Instantiate(
            bulletPrefab,
            firePoint.position,
            Quaternion.identity
        );

        EnemyBullet bulletScript =
            bullet.GetComponent<EnemyBullet>();

        if (bulletScript != null)
        {
            bulletScript.Initialize(direction, transform);
        }

        Debug.Log("敌人射击！");
    }
}
