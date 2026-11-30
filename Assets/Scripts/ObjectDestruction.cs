using UnityEngine;

public class ObjectDestruction : MonoBehaviour
{
   private void OnCollisionEnter2D(Collision2D collision)
   {
        if (collision.gameObject.CompareTag("HazardWall1"))
        {
            Destroy(gameObject);
        }
        if (collision.gameObject.CompareTag("HazardWall2"))
        {
            Destroy(gameObject);
        }
        if (collision.gameObject.CompareTag("Hazard4"))
        {
            LevelManager.instance.ObjectRespawn1();
        }
         if (collision.gameObject.CompareTag("HazardFloor"))
        {
            Destroy(gameObject);
        }
   }
}
