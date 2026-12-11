
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    // 最大生命值
    public int maxHealth = 1;

    // 当前生命值
    private int currentHealth;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    // 受到伤害
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        Debug.Log("敌人受到伤害，剩余生命值：" + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // 敌人死亡
    void Die()
    {
        Debug.Log("敌人已死亡！");
        Destroy(gameObject);
    }
}
