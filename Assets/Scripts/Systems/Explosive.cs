using UnityEngine;

/// <summary>
/// Common explosive prop. A bomb uses a fuse; a barrel can be destroyed
/// by damage. Both share ExplosionProfile and the ExplosionSystem.
/// </summary>
[DisallowMultipleComponent]
public class Explosive : MonoBehaviour
{
    [Header("Explosion")]
    public ExplosionProfile profile = new ExplosionProfile();
    public bool detonateOnStart = false;
    public float fuseTime = 0f;
    public bool detonateWhenDamaged = true;
    public bool destroyAfterExplosion = true;

    [Header("Health")]
    public int health = 1;

    private bool exploded;

    public bool HasExploded { get { return exploded; } }

    private void Start()
    {
        if (!detonateOnStart)
            return;

        if (fuseTime > 0f)
            Invoke(nameof(Detonate), fuseTime);
        else
            Detonate();
    }

    public void TakeDamage(int damage)
    {
        if (exploded || damage <= 0)
            return;

        if (DamageRules.IsIndestructible(gameObject))
            return;

        health -= damage;

        if (detonateWhenDamaged && health <= 0)
            Detonate();
    }

    public void Detonate()
    {
        if (exploded)
            return;

        exploded = true;

        ExplosionSystem.Explode(transform.position, profile, gameObject);

        if (destroyAfterExplosion)
            Destroy(gameObject);
    }
}
