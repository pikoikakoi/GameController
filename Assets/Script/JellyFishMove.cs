using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class JellyfishMove : MonoBehaviour
{
    [SerializeField] float speedX = 2f;       // kecepatan ke kiri
    [SerializeField] float amplitude = 1f;    // jarak naik-turun
    [SerializeField] float frequency = 1.5f;  // kecepatan naik-turun

    Rigidbody2D rb;
    float startY;
    float phase;
    float x;
    float elapsed;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnEnable()
    {
        // OnEnable, bukan Start, supaya tetap benar jika memakai object pooling
        startY = rb.position.y;
        x = transform.position.x;
        phase = Random.value * Mathf.PI * 2f;
        elapsed = 0f;
    }

    void FixedUpdate()
    {
        elapsed += Time.fixedDeltaTime;
        x -= speedX * Time.fixedDeltaTime;
        float y = startY + Mathf.Sin(elapsed * frequency + phase) * amplitude;

        rb.MovePosition(new Vector2(x, y));
    }
}