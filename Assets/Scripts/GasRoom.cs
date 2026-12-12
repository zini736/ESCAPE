using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class GasRoom : MonoBehaviour
{
    [Header("煤气浓度设置")]
    public float gasLevel = 0f;

    public float gasIncreaseRate = 10f;

    public float dangerThreshold = 60f;

    public float ignitionThreshold = 80f;

    private HashSet<GameObject> leakSources =
        new HashSet<GameObject>();

    private bool dangerReported = false;

    [Header("Room Area")]
    public Collider2D roomArea;
    public Vector2 roomSize = new Vector2(8f, 3f);
    public Vector2 roomCenterOffset = Vector2.zero;

    [Header("Danger Damage")]
    public float dangerDamageInterval = 1f;
    public int dangerDamage = 1;

    [Header("Ignition Explosion")]
    public float ignitionExplosionRadius = 4f;
    public int ignitionExplosionDamage = 3;
    public float ignitionExplosionImpulse = 8f;
    public float ignitionNoiseRadius = 18f;
    public float ignitionNoiseStrength = 2.5f;

    private float dangerDamageTimer;

    public Bounds RoomBounds
    {
        get
        {
            if (roomArea != null)
                return roomArea.bounds;

            Collider2D[] colliders = GetComponents<Collider2D>();

            if (colliders != null && colliders.Length > 0)
            {
                Bounds bounds = colliders[0].bounds;

                for (int i = 1; i < colliders.Length; i++)
                {
                    if (colliders[i] != null)
                        bounds.Encapsulate(colliders[i].bounds);
                }

                return bounds;
            }

            Vector3 center = transform.position +
                (Vector3)roomCenterOffset;
            Vector3 size = new Vector3(
                Mathf.Max(0.01f, roomSize.x),
                Mathf.Max(0.01f, roomSize.y),
                0f
            );

            return new Bounds(center, size);
        }
    }

    public int LeakSourceCount { get { return leakSources.Count; } }

    private void Update()
    {
        // 清理已经销毁的煤气罐
        leakSources.RemoveWhere(source => source == null);

        // 有煤气罐正在泄漏
        if (leakSources.Count > 0)
        {
            gasLevel += gasIncreaseRate *
                        leakSources.Count *
                        Time.deltaTime;

            gasLevel = Mathf.Clamp(gasLevel, 0f, 100f);
        }

        // 进入危险状态
        if (gasLevel >= dangerThreshold)
        {
            if (!dangerReported)
            {
                dangerReported = true;
                Debug.Log("警告！房间煤气浓度过高！");
            }

            dangerDamageTimer += Time.deltaTime;

            float interval =
                Mathf.Max(0.05f, dangerDamageInterval);

            while (dangerDamageTimer >= interval)
            {
                dangerDamageTimer -= interval;
                DamageTargetsInsideRoom();
            }
        }
        else
        {
            dangerDamageTimer = 0f;
            dangerReported = false;
        }
        UpdateGasLevelText();
    }

    private void UpdateGasLevelText()
    {
        if (gasLevelText != null)
        {
            gasLevelText.text = "煤气浓度：" + Mathf.RoundToInt(gasLevel) + "%";
        }
    }
    // UI显示
    [Header("UI显示")]
    public TMP_Text gasLevelText;

    // 开始泄漏
    public void StartLeak(GameObject source)
    {
        if (source != null)
        {
            leakSources.Add(source);

            Debug.Log("煤气开始泄漏！");
        }
    }

    // 停止泄漏
    public void StopLeak(GameObject source)
    {
        if (source != null)
        {
            leakSources.Remove(source);

            Debug.Log("煤气泄漏停止！");
        }
    }

    // 判断能否引爆
    public bool CanIgnite()
    {
        return gasLevel >= ignitionThreshold;
    }

    public bool Ignite()
    {
        if (!CanIgnite())
            return false;

        StopAllLeaks();

        gasLevel = 0f;
        dangerReported = false;
        dangerDamageTimer = 0f;

        UpdateGasLevelText();

        if (ignitionExplosionRadius > 0f)
        {
            ExplosionProfile profile = new ExplosionProfile();
            profile.radius = ignitionExplosionRadius;
            profile.damage = ignitionExplosionDamage;
            profile.impulse = ignitionExplosionImpulse;
            profile.noiseRadius = ignitionNoiseRadius;
            profile.noiseStrength = ignitionNoiseStrength;

            ExplosionSystem.Explode(
                RoomBounds.center,
                profile,
                gameObject
            );
        }

        Debug.Log("Gas room ignited.");
        return true;
    }

    [ContextMenu("Test ignition (Play Mode)")]
    private void TestIgnition()
    {
        if (Application.isPlaying) TryIgnite();
    }

    public bool TryIgnite()
    {
        return Ignite();
    }

    private void StopAllLeaks()
    {
        if (leakSources.Count == 0)
            return;

        List<GameObject> sources =
            new List<GameObject>(leakSources);

        leakSources.Clear();

        for (int i = 0; i < sources.Count; i++)
        {
            GameObject source = sources[i];

            if (source == null)
                continue;

            GasCanister canister =
                source.GetComponent<GasCanister>();

            if (canister != null)
                canister.ForceClose(false);
        }
    }

    public bool ContainsPoint(Vector2 point)
    {
        if (roomArea != null) return roomArea.OverlapPoint(point);
        Bounds bounds = RoomBounds;
        return bounds.Contains(new Vector3(point.x, point.y, bounds.center.z));
    }

    private void DamageTargetsInsideRoom()
    {
        if (dangerDamage <= 0) return;
        Bounds bounds = RoomBounds;
        var hits = Physics2D.OverlapBoxAll(bounds.center, bounds.size, 0f);
        var players = new HashSet<PlayerHealth>();
        var enemies = new HashSet<EnemyHealth>();
        foreach (var hit in hits)
        {
            if (hit == roomArea || hit.isTrigger) continue;
            if (roomArea != null && !roomArea.Distance(hit).isOverlapped) continue;
            var player = hit.GetComponentInParent<PlayerHealth>();
            if (player != null && !player.IsDead && players.Add(player) &&
                !DamageRules.IsIndestructible(player)) player.TakeDamage(dangerDamage);
            var enemy = hit.GetComponentInParent<EnemyHealth>();
            if (enemy != null && !enemy.IsDead && enemies.Add(enemy) &&
                !DamageRules.IsIndestructible(enemy)) enemy.TakeDamage(dangerDamage);
        }
    }
}
