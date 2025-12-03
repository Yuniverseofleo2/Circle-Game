using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float rotationSpeed = 150f;
    [SerializeField] private Transform rotateAround;   

    [Header("Tags")]
    [SerializeField] private string collectibleTag = "Collectibles";
    [SerializeField] private string obstacleTag = "Obstacle";

    private void Update()
    {
        
        // Rotate self clockwise (R key)
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            transform.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);
        }

        // Rotate self counterclockwise (Q key)
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            transform.Rotate(Vector3.forward, -rotationSpeed * Time.deltaTime);
        }

        // Orbit clockwise (A key)
        if (Keyboard.current.aKey.isPressed)
        {
            transform.RotateAround(rotateAround.position, Vector3.forward, rotationSpeed * Time.deltaTime);
        }

        // Orbit counterclockwise (D key)
        if (Keyboard.current.dKey.isPressed)
        {
            transform.RotateAround(rotateAround.position, Vector3.forward, -rotationSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        // Collectible hit
        if (col.CompareTag(collectibleTag))
        {
            GameManager.instance.AddScore(1);
            Destroy(col.gameObject);
        }

        // Obstacle hit
        if (col.CompareTag(obstacleTag))
        {
            GameManager.instance.GameOver();
            Destroy(gameObject);
        }
    }
}
