using UnityEngine;

public class ControlTrampolin : MonoBehaviour
{
    [SerializeField] private float fuerzaSalto = 12f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        if (collision.GetContact(0).normal.y > -0.5f) return;

        Rigidbody2D fisica = collision.gameObject.GetComponent<Rigidbody2D>();

        if (fisica != null)
        {
            fisica.linearVelocity = new Vector2(fisica.linearVelocity.x, 0f);

            fisica.AddForce(Vector2.up * fuerzaSalto, ForceMode2D.Impulse);
        }
    }
}