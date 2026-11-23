using UnityEngine;

public class ObjectDestruction : MonoBehaviour
{
   private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("HazardWall1"))
        {
            Destroy(gameObject);
        }
    }
}
