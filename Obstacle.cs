using UnityEngine;

public class ObstacleDrift : MonoBehaviour
{
    [SerializeField] private bool useRandomDirection = true;
    [SerializeField] private bool useDrift = false;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float driftSpeedMin = 1f;
    [SerializeField] private float driftSpeedMax = 3f;
    [SerializeField] private float rotationSpeed = 50f;
    [SerializeField] private float destroyDistance = 10f;
    [SerializeField] private float driftDestroyX = -10f;

    private Vector2 direction;
    private float driftSpeed;

    private void Start()
    {
        if (useRandomDirection)
            direction = Random.insideUnitCircle.normalized;

        if (useDrift)
            driftSpeed = Random.Range(driftSpeedMin, driftSpeedMax);
    }

    private void Update()
    {
        if (useRandomDirection)
        {
            transform.Translate(direction * moveSpeed * Time.deltaTime, Space.World);
            transform.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);

            if (transform.position.magnitude > destroyDistance)
                Destroy(gameObject);
        }

        if (useDrift)
        {
            transform.Translate(Vector3.left * driftSpeed * Time.deltaTime);

            if (transform.position.x < driftDestroyX)
                Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            GameManager.instance.GameOver();
            Destroy(col.gameObject); 
        }
    }
}
