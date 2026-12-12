using System;
using UnityEngine;

/// <summary>
/// Data-only description of one explosion. Lighter, bomb and barrel
/// callers can share the same system with different profiles.
/// </summary>
[Serializable]
public class ExplosionProfile
{
    [Header("Radius Damage")]
    public float radius = 4f;
    public int damage = 2;
    public bool damagePlayers = true;
    public bool damageEnemies = true;
    public bool damageCrates = true;
    public bool damageExplosives = true;
    public bool useDistanceFalloff = false;

    [Header("Physics")]
    public float impulse = 8f;
    public float upwardBias = 0f;

    [Header("Noise")]
    public float noiseRadius = 18f;
    public float noiseStrength = 2.5f;

    [Header("Visual")]
    public GameObject effectPrefab;
    public float effectLifetime = 0.25f;

    public ExplosionProfile()
    {
    }

    public ExplosionProfile(
        float radius,
        int damage,
        float impulse,
        float noiseRadius,
        float noiseStrength)
    {
        this.radius = radius;
        this.damage = damage;
        this.impulse = impulse;
        this.noiseRadius = noiseRadius;
        this.noiseStrength = noiseStrength;
    }

    public ExplosionProfile Clone()
    {
        return (ExplosionProfile)MemberwiseClone();
    }
}
