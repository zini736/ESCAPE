
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    // 子弹速度
    public float bulletSpeed = 12f;

    // 子弹伤害
    public int damage = 1;

    // 子弹存在时间
    public float lifeTime = 3f;

    private Rigidbody2D rb;
    private Transform owner;
    private bool hasHit;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    // 初始化子弹飞行方向
    public void Initialize(Vector2 direction, Transform shooter)
    {
        owner = shooter;

        direction = direction.normalized;

        rb.velocity = direction * bulletSpeed;

        float angle = Mathf.Atan2(
            direction.y, direction.x
        ) * Mathf.Rad2Deg;

        transform.rotation =
            Quaternion.Euler(0, 0, angle);
    }

    // 子弹命中检测
    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit)
            return;

        // 忽略发射者
        if (owner != null &&
            (other.transform == owner ||
            other.transform.IsChildOf(owner)))
            return;

        // 忽略其他敌人和触发器
        if (other.GetComponentInParent<EnemyHealth>() != null ||
            other.isTrigger)
            return;

        hasHit = true;

        WoodCrate crate = other.GetComponentInParent<WoodCrate>();
        if (crate != null)
            crate.TakeDamage(damage);

        // 命中主角
        PlayerHealth player =
           other.GetComponentInParent<PlayerHealth>();

        if (player != null)
        {
            player.TakeDamage(damage);

            Debug.Log("主角被子弹击中！");
        }

        // 命中后销毁子弹
        Destroy(gameObject);
    }
}
