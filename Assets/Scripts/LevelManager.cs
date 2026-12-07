using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;

    public Transform respawnPoint;
    public Transform respawnPoint2;
    public Transform respawnPoint3;
    public Transform respawnPoint4;
    public Transform respawnPoint5;
    public Transform respawnPoint6;
    public Transform player;
    public Transform grabbable1;
    public Transform radSpawnPoint;
    public Transform radiation;

    private void Awake()
    {
        instance = this;
    }

    public void Respawn()
    {
       player.position = respawnPoint.position;
    }
     public void Respawn2()
    {
       player.position = respawnPoint2.position;
    }
    public void Respawn3()
    {
       player.position = respawnPoint3.position;
    }
    public void Respawn4()
    {
        player.position = respawnPoint4.position;
    }
    public void Respawn5()
    {
        player.position = respawnPoint5.position;
    }
    public void Respawn6()
    {
        player.position = respawnPoint6.position;
    }
    public void ObjectRespawn1()
    {
        grabbable1.position = respawnPoint5.position;
    }
    public void RadiationRespawn()
    {
        radiation.position = radSpawnPoint.position;
    }
}
