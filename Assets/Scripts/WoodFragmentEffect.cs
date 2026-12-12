using UnityEngine;

public class WoodFragmentEffect : MonoBehaviour
{
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Launch(Vector2 force)
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (rb == null)
            return;

        rb.AddForce(force, ForceMode2D.Impulse);

        rb.AddTorque(
            Random.Range(-5f, 5f),
            ForceMode2D.Impulse
        );
    }
}