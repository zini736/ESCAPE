using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    // 攻击判定点
    public Transform attackPoint;

    // 攻击范围
    public float attackRange = 0.7f;

    // 攻击伤害
    public int attackDamage = 1;

    // 攻击冷却时间
    public float attackCooldown = 0.4f;

    // 敌人所在图层
    public LayerMask enemyLayers;

    // 新增：可破坏物体所在图层
    public LayerMask destructibleLayers;

    private float nextAttackTime;
    private float facingDirection = 1f;

    void Update()
    {
        float move = Input.GetAxisRaw("Horizontal");

        if (move != 0)
        {
            facingDirection = Mathf.Sign(move);

            attackPoint.localPosition =
                new Vector3(facingDirection, 0, 0);
        }

        if (Input.GetMouseButtonDown(0)
            && Time.time >= nextAttackTime)
        {
            Attack();
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    void Attack()
    {
        // 检测敌人
        Collider2D[] hitEnemies =
            Physics2D.OverlapCircleAll(
                attackPoint.position,
                attackRange,
                enemyLayers
            );

        foreach (Collider2D enemy in hitEnemies)
        {
            enemy.SendMessage(
                "TakeDamage",
                attackDamage,
                SendMessageOptions.DontRequireReceiver
            );
        }

        // 新增：检测可破坏物体
        Collider2D[] hitObjects =
            Physics2D.OverlapCircleAll(
                attackPoint.position,
                attackRange,
                destructibleLayers
            );

        foreach (Collider2D obj in hitObjects)
        {
            obj.SendMessage(
                "TakeDamage",
                attackDamage,
                SendMessageOptions.DontRequireReceiver
            );
        }

        Debug.Log("小刀攻击！");
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            attackPoint.position,
            attackRange
        );
    }
}