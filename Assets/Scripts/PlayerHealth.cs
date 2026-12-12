
using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    private int hitCount = 0;
    private bool isDown = false;
    private bool isDead = false;
    // 对外提供主角状态
    public bool IsDown => isDown;
    public bool IsDead => isDead;

    private Rigidbody2D rb;
    private Transform visual;
    private PlayerController controller;
    private PlayerAttack attack;

    void Awake()
    {
        visual = transform.Find("Visual");
        rb = GetComponent<Rigidbody2D>();
        controller = GetComponent<PlayerController>();
        attack = GetComponent<PlayerAttack>();
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        hitCount++;

        if (hitCount == 1)
        {
            FallDown();
        }
        else
        {
            Die();
        }
    }

    // 第一次中枪：倒地
    void FallDown()
    {
        isDown = true;

        if (controller != null)
            controller.enabled = false;

        if (attack != null)
            attack.enabled = false;

        if (rb != null)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            rb.angularVelocity = 0f;
        }

        StartCoroutine(FallAnimation());

        Debug.Log("主角中枪倒地！");
    }

    // 简单倒地动画
    IEnumerator FallAnimation()
    {
        if (visual == null)
            yield break;

        Quaternion startRotation = visual.localRotation;

        Quaternion endRotation =
            Quaternion.Euler(0, 0, -90);

        float duration = 0.35f;
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            visual.localRotation = Quaternion.Lerp(
                startRotation,
                endRotation,
                timer / duration
            );

            yield return null;
        }

        visual.localRotation = endRotation;
    }


    // 第二次中枪：死亡
    void Die()
    {
        isDead = true;
        isDown = true;

        if (controller != null)
            controller.enabled = false;

        if (attack != null)
            attack.enabled = false;

        if (rb != null)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            rb.angularVelocity = 0f;
        }

        Debug.Log("主角死亡！游戏结束！");
    }
#if UNITY_EDITOR
    // Debug display only. Gameplay uses hitCount directly.
    internal const int DebugMaxHealth = 2;
    internal int DebugCurrentHealth => Mathf.Max(0, DebugMaxHealth - hitCount);
#endif
}

#if UNITY_EDITOR
[UnityEditor.CustomEditor(typeof(PlayerHealth))]
internal sealed class PlayerHealthInspector : UnityEditor.Editor
{
    public override bool RequiresConstantRepaint() => Application.isPlaying;

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        var health = (PlayerHealth)target;
        UnityEditor.EditorGUILayout.LabelField("Health (Debug)", UnityEditor.EditorStyles.boldLabel);
        using (new UnityEditor.EditorGUI.DisabledScope(true))
        {
            UnityEditor.EditorGUILayout.IntField("Current Health", health.DebugCurrentHealth);
            UnityEditor.EditorGUILayout.IntField("Max Health", PlayerHealth.DebugMaxHealth);
        }
    }
}
#endif
