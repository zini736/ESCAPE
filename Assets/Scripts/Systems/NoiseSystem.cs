using System;
using UnityEngine;

public enum NoiseKind
{
    Custom,
    Footstep,
    Landing,
    Interaction,
    CrateBreak,
    Explosion
}

public struct NoiseEvent
{
    public readonly Vector2 position;
    public readonly float radius;
    public readonly float strength;
    public readonly NoiseKind kind;
    public readonly GameObject source;
    public readonly float time;

    public Vector2 Position { get { return position; } }
    public float Radius { get { return radius; } }
    public float Strength { get { return strength; } }
    public NoiseKind Kind { get { return kind; } }
    public GameObject Source { get { return source; } }
    public float Time { get { return time; } }

    public NoiseEvent(
        Vector2 position,
        float radius,
        float strength,
        NoiseKind kind,
        GameObject source,
        float time)
    {
        this.position = position;
        this.radius = Mathf.Max(0f, radius);
        this.strength = Mathf.Max(0f, strength);
        this.kind = kind;
        this.source = source;
        this.time = time;
    }
}

/// <summary>
/// Independent noise bus. Emitters publish a position snapshot plus a
/// radius and strength; listeners decide whether they can hear it.
/// </summary>
[DefaultExecutionOrder(-1000)]
public class NoiseSystem : MonoBehaviour
{
    private static NoiseSystem instance;

    public static event Action<NoiseEvent> NoiseEmitted;

    public event Action<NoiseEvent> OnNoise;

    public static NoiseEvent LastNoise { get; private set; }

    [Header("Footsteps")]
    public bool enableFootstepNoise = true;
    public float footstepRadius = 5f;
    public float footstepStrength = 0.6f;
    public float footstepInterval = 0.3f;
    public float footstepSpeedThreshold = 3f;

    [Header("Jump Landing")]
    public float landingRadius = 8f;
    public float landingStrength = 1.2f;

    [Header("Interactions")]
    public float interactionRadius = 4f;
    public float interactionStrength = 0.8f;

    [Header("Crate Break")]
    public float crateBreakRadius = 10f;
    public float crateBreakStrength = 1.5f;

    [Header("Explosions")]
    public float explosionRadius = 18f;
    public float explosionStrength = 2.5f;

    public static NoiseSystem Instance
    {
        get
        {
            if (instance != null)
                return instance;

            instance = UnityEngine.Object.FindObjectOfType<NoiseSystem>();

            if (instance == null && Application.isPlaying)
            {
                GameObject host = new GameObject("NoiseSystem");
                instance = host.AddComponent<NoiseSystem>();
            }

            return instance;
        }
    }

    public static float FootstepSpeedThreshold
    {
        get
        {
            NoiseSystem system = Instance;
            return system != null ? system.footstepSpeedThreshold : 3f;
        }
    }

    public static float FootstepInterval
    {
        get
        {
            NoiseSystem system = Instance;
            return system != null ? system.footstepInterval : 0.3f;
        }
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this);
            return;
        }

        instance = this;

        if (Application.isPlaying)
            DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    private void OnValidate()
    {
        footstepRadius = Mathf.Max(0f, footstepRadius);
        footstepStrength = Mathf.Max(0f, footstepStrength);
        footstepInterval = Mathf.Max(0.01f, footstepInterval);
        footstepSpeedThreshold = Mathf.Max(0f, footstepSpeedThreshold);
        landingRadius = Mathf.Max(0f, landingRadius);
        landingStrength = Mathf.Max(0f, landingStrength);
        interactionRadius = Mathf.Max(0f, interactionRadius);
        interactionStrength = Mathf.Max(0f, interactionStrength);
        crateBreakRadius = Mathf.Max(0f, crateBreakRadius);
        crateBreakStrength = Mathf.Max(0f, crateBreakStrength);
        explosionRadius = Mathf.Max(0f, explosionRadius);
        explosionStrength = Mathf.Max(0f, explosionStrength);
    }

    public static NoiseEvent Emit(
        Vector2 position,
        float radius,
        float strength,
        GameObject source = null)
    {
        return Emit(position, radius, strength, NoiseKind.Custom, source);
    }

    public static NoiseEvent Emit(
        Vector3 position,
        float radius,
        float strength,
        GameObject source = null)
    {
        return Emit(
            new Vector2(position.x, position.y),
            radius,
            strength,
            NoiseKind.Custom,
            source
        );
    }

    public static NoiseEvent Emit(
        Vector2 position,
        float radius,
        float strength,
        NoiseKind kind,
        GameObject source = null)
    {
        NoiseEvent noise = new NoiseEvent(
            position,
            radius,
            strength,
            kind,
            source,
            Time.time
        );

        if (noise.radius <= 0f)
            return noise;

        LastNoise = noise;

        Action<NoiseEvent> handlers = NoiseEmitted;

        if (handlers != null)
            handlers(noise);

        NoiseSystem system = instance;

        if (system != null && system.OnNoise != null)
            system.OnNoise(noise);

        return noise;
    }

    public static NoiseEvent Emit(NoiseSource source)
    {
        if (source == null)
            return default(NoiseEvent);

        return Emit(
            source.transform.position,
            source.Radius,
            source.Strength,
            source.gameObject
        );
    }

    public static void EmitFootstep(Vector2 position, GameObject source = null)
    {
        NoiseSystem system = Instance;

        if (system != null && !system.enableFootstepNoise)
            return;

        float radius = system != null ? system.footstepRadius : 5f;
        float strength = system != null ? system.footstepStrength : 0.6f;

        Emit(position, radius, strength, NoiseKind.Footstep, source);
    }

    public static void EmitLanding(Vector2 position, GameObject source = null)
    {
        NoiseSystem system = Instance;

        float radius = system != null ? system.landingRadius : 8f;
        float strength = system != null ? system.landingStrength : 1.2f;

        Emit(position, radius, strength, NoiseKind.Landing, source);
    }

    public static void EmitInteraction(Vector2 position, GameObject source = null)
    {
        NoiseSystem system = Instance;

        float radius = system != null ? system.interactionRadius : 4f;
        float strength = system != null ? system.interactionStrength : 0.8f;

        Emit(position, radius, strength, NoiseKind.Interaction, source);
    }

    public static void EmitCrateBreak(Vector2 position, GameObject source = null)
    {
        NoiseSystem system = Instance;

        float radius = system != null ? system.crateBreakRadius : 10f;
        float strength = system != null ? system.crateBreakStrength : 1.5f;

        Emit(position, radius, strength, NoiseKind.CrateBreak, source);
    }

    public static void EmitExplosion(Vector2 position, GameObject source = null)
    {
        NoiseSystem system = Instance;

        float radius = system != null ? system.explosionRadius : 18f;
        float strength = system != null ? system.explosionStrength : 2.5f;

        Emit(position, radius, strength, NoiseKind.Explosion, source);
    }

    public void EmitNoise(Vector2 position, float radius, float strength)
    {
        Emit(position, radius, strength, NoiseKind.Custom, gameObject);
    }

    public void EmitNoise(Vector3 position, float radius, float strength)
    {
        Emit(position, radius, strength, NoiseKind.Custom, gameObject);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        instance = null;
        NoiseEmitted = null;
        LastNoise = default(NoiseEvent);
    }
}
