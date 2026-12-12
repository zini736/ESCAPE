using UnityEngine;
using System.Collections;

public class WoodCrate : MonoBehaviour
{
    [Header("木箱属性")]
    public int maxHealth = 3;

    [Header("木箱外观")]
    public Sprite intactSprite;
    public Sprite damagedSprite;
    public Sprite brokenSprite;

    [Header("碎片设置")]
    public GameObject fragmentPrefab;
    public int fragmentCount = 5;
    public float explosionForce = 3f;

    [Header("受击效果")]
    public float flashDuration = 0.1f;
    public float shakeDuration = 0.12f;
    public float shakeStrength = 0.06f;

    private int currentHealth;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Vector3 originalPosition;

    private Coroutine flashCoroutine;
    private Coroutine shakeCoroutine;

    private void Start()
    {
        currentHealth = maxHealth;

        originalPosition = transform.position;

        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
            spriteRenderer.sprite = intactSprite;
        }
    }

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0)
            return;

        currentHealth -= damage;

        Debug.Log("木箱受到攻击！剩余耐久：" + currentHealth);

        UpdateCrateAppearance();

        if (spriteRenderer != null)
        {
            if (flashCoroutine != null)
                StopCoroutine(flashCoroutine);

            flashCoroutine = StartCoroutine(FlashRed());
        }

        if (shakeCoroutine != null)
            StopCoroutine(shakeCoroutine);

        shakeCoroutine = StartCoroutine(Shake());

        if (currentHealth <= 0)
        {
            BreakCrate();
        }
    }

    private void UpdateCrateAppearance()
    {
        if (spriteRenderer == null)
            return;

        if (currentHealth == 2)
            spriteRenderer.sprite = damagedSprite;

        else if (currentHealth == 1)
            spriteRenderer.sprite = brokenSprite;
    }

    private IEnumerator FlashRed()
    {
        spriteRenderer.color = Color.red;

        yield return new WaitForSeconds(flashDuration);

        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;

        flashCoroutine = null;
    }

    private IEnumerator Shake()
    {
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            Vector2 offset =
                Random.insideUnitCircle * shakeStrength;

            transform.position =
                originalPosition + (Vector3)offset;

            elapsed += Time.deltaTime;

            yield return null;
        }

        transform.position = originalPosition;

        shakeCoroutine = null;
    }

    private void BreakCrate()
    {
        Debug.Log("木箱被破坏！");

        SpawnFragments();

        Destroy(gameObject);
    }

    private void SpawnFragments()
    {
        if (fragmentPrefab == null)
        {
            Debug.LogWarning("没有设置木箱碎片预制体！");
            return;
        }

        for (int i = 0; i < fragmentCount; i++)
        {
            Vector2 spawnOffset = Random.insideUnitCircle * 0.2f;

            GameObject fragment = Instantiate(
                fragmentPrefab,
                transform.position + (Vector3)spawnOffset,
                Quaternion.identity
            );

            WoodFragmentEffect effect =
                fragment.GetComponent<WoodFragmentEffect>();

            if (effect != null)
            {
                Vector2 force = new Vector2(
                   Random.Range(-0.35f, 0.35f),
                   Random.Range(0.5f, 1.0f)
               ) * explosionForce;

                effect.Launch(force);
            }
        }
    }
}