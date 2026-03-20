using UnityEngine;

public class Ball : MonoBehaviour
{
    public float speed = 10f;

    private Rigidbody2D rb;

    void Start()
    {
        // rb = GetComponent<Rigidbody2D>();
        // rb.isKinematic = true; // Start as kinematic to show trajectory

        
    }

    

    // public void Launch()
    // {
    //     rb.isKinematic = false;
    //     lineRenderer.enabled = false;
    //     if (!isLaunched)
    //     {
    //         rb.linearVelocity = Vector2.right * speed;
    //         isLaunched = true;
    //     }
    // }
}