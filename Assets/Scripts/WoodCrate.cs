using UnityEngine;

public class WoodCrate : MonoBehaviour
{
    [Header("Ä¾ÏäÊôĞÔ")]
    public int maxHealth = 3;

    private int currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        Debug.Log("Ä¾ÏäÊÜµ½¹¥»÷£¡Ê£ÓàÄÍ¾Ã£º" + currentHealth);

        if (currentHealth <= 0)
        {
            BreakCrate();
        }
    }

    private void BreakCrate()
    {
        Debug.Log("Ä¾Ïä±»ÆÆ»µ£¡");
        Destroy(gameObject);
    }
}