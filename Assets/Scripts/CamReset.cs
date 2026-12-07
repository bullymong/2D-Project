using UnityEngine;

public class CamReset : MonoBehaviour
{
    private Camera mainCamera;
    private Vector3 originalCameraPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCamera = Camera.main;
        originalCameraPos = mainCamera.transform.position;
    }

    // Update is called once per frame
    void OnCollisionEnter2D(Collision2D collision)
    {
        mainCamera.transform.position = originalCameraPos;
    }
}
