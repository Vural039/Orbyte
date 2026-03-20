using UnityEngine;

public class Planet : MonoBehaviour
{
    public float gravityStrength;
    public float pullRadius;
    private Rigidbody2D targetRb;


    void FixedUpdate()
    {
        // Sahnedeki Ball'u bul
        if (targetRb == null)
        {
            Ball ball = FindObjectOfType<Ball>();
            if (ball != null)
                targetRb = ball.GetComponent<Rigidbody2D>();
        }

        if (targetRb == null) return;

        float distance = Vector2.Distance(transform.position, targetRb.position);

        // Yarıçap içindeyse çek
        if (distance < pullRadius)
        {
            Vector2 direction = (Vector2)transform.position - targetRb.position;
            float force = gravityStrength / (distance * distance); // Mesafeye göre azalır
            targetRb.AddForce(direction.normalized * force);
        }
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ball"))
        {
            // Topu yok et
            Destroy(other.gameObject);
        }
    }
}
