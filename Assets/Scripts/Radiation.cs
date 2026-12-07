using UnityEngine;

public class Radiation : MonoBehaviour
{
    private Rigidbody2D rb;
    public Vector2 moveDirection = new Vector2(1, 0);
    public float speed = 5f;
    public CamController camController;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb.linearVelocity = moveDirection * speed;
        rb.gravityScale = 0f;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Collision");
            LevelManager.instance.RadiationRespawn();
            camController.CameraReset();
        }
    }
}
