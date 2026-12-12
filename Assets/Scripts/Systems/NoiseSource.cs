using UnityEngine;

/// <summary>
/// Optional inspector-driven noise source. Add it to a prop or character
/// to expose per-object radius and strength; gameplay code can also call
/// NoiseSystem directly.
/// </summary>
[DisallowMultipleComponent]
public class NoiseSource : MonoBehaviour
{
    [SerializeField] private float radius = 5f;
    [SerializeField] private float strength = 1f;
    [SerializeField] private bool emitOnEnable = false;

    public float Radius
    {
        get { return radius; }
        set { radius = Mathf.Max(0f, value); }
    }

    public float Strength
    {
        get { return strength; }
        set { strength = Mathf.Max(0f, value); }
    }

    public void Emit()
    {
        NoiseSystem.Emit(
            transform.position,
            radius,
            strength,
            gameObject
        );
    }

    public void EmitAt(Vector2 position)
    {
        NoiseSystem.Emit(
            position,
            radius,
            strength,
            gameObject
        );
    }

    private void OnEnable()
    {
        if (emitOnEnable)
            Emit();
    }

    private void OnValidate()
    {
        radius = Mathf.Max(0f, radius);
        strength = Mathf.Max(0f, strength);
    }
}
