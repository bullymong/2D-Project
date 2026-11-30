using UnityEngine;

public class HazardDestruction : MonoBehaviour
{
    public bool isDeadly;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Object"))
        {
            Destroy(gameObject);
        }
        if (collision.gameObject.CompareTag("Object2"))
        {
            isDeadly = false;
        }
        if (collision.gameObject.CompareTag("Player") && isDeadly == true)
        {
            LevelManager.instance.Respawn6();
        }
    }
}
