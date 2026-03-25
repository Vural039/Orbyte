using UnityEngine;

public class PortalEnter : MonoBehaviour
{

    public GameObject portalOut;
    public GameObject ball;
    public Vector2 ballSpeedBeforeTeleport;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       portalOut = GameObject.FindWithTag("PortalOut");
         ball = GameObject.FindWithTag("ball");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate() {
        ball = GameObject.FindWithTag("ball");
        if (ball != null)
        {
            Rigidbody2D ballRb = ball.GetComponent<Rigidbody2D>();
            ballSpeedBeforeTeleport = ballRb.linearVelocity; // Teleport öncesi hızı kaydet
        }
    }

    private void OnCollisionEnter2D(Collision2D other) 
    {
        if (other.gameObject.CompareTag("ball"))
        {
            Rigidbody2D ballRb = other.gameObject.GetComponent<Rigidbody2D>();
            other.transform.position = portalOut.transform.position;
            ballRb.linearVelocity = ballSpeedBeforeTeleport; // Teleport sonrası hızı koru

        }
    }
}
