
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    // ¹¥»÷ÅÐ¶¨µã
    public Transform attackPoint;

    // ¹¥»÷·¶Î§
    public float attackRange = 0.7f;

    // ¹¥»÷ÉËº¦
    public int attackDamage = 1;

    // ¹¥»÷ÀäÈ´Ê±¼ä
    public float attackCooldown = 0.4f;

    // µÐÈËËùÔÚÍ¼²ã
    public LayerMask enemyLayers;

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

        Debug.Log("Ð¡µ¶¹¥»÷£¡");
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
