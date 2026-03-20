using UnityEngine;

public class GravityBall : MonoBehaviour
{
    public float gravityStrength = 10f;
    public float mass=10f;
    public float pullRadius = 3f;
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
//     void FixedUpdate()
// {
//     if (targetRb == null) return;

//     float distance = Vector2.Distance(transform.position, targetRb.position);

//     if (distance < pullRadius)
//     {
//         Vector2 direction = (Vector2)transform.position - targetRb.position;
//         float force = gravityStrength / (distance * distance);
//         Vector2 finalForce = direction.normalized * force;
//         targetRb.AddForce(finalForce);
//         Debug.Log($"Force: {finalForce} | magnitude: {finalForce.magnitude} | distance: {distance}");
//     }
// }

    // Editörde yarıçapı göster
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, pullRadius);
    }
}