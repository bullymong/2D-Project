using UnityEngine;

public class HazardDestruction : MonoBehaviour
{
    public bool isDeadly;
    public Color originalColor = Color.red;
    public Color collisionColor = Color.green;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Object"))
        {
            Destroy(gameObject);
        }
        if (spriteRenderer != null && collision.gameObject.CompareTag("Object2"))
        {
            isDeadly = false;
            spriteRenderer.color = collisionColor;
        }
        if (collision.gameObject.CompareTag("Player") && isDeadly == true)
        {
            LevelManager.instance.Respawn6();
        }
    }
}
