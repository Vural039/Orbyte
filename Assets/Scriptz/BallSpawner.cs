using UnityEngine;

public class BallSpawner : MonoBehaviour
{

    public GameObject ballPrefab;
    public bool haveBall = false;
    private GameObject currentBall;
    public Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instantiate(ballPrefab, transform.position, Quaternion.identity);
        currentBall = GameObject.FindWithTag("ball");
        rb = currentBall.GetComponent<Rigidbody2D>();
        rb.isKinematic = true;

        haveBall = true;
    }

    // Update is called once per frame
    void Update()
    {
       
    }

    public void SpawnBall()
{
    if (!haveBall)
    {
        if (currentBall != null)
            Destroy(currentBall);

        // Destroy gecikmeli çalışır, FindWithTag'e güvenme!
        GameObject newBall = Instantiate(ballPrefab, transform.position, Quaternion.identity);
        currentBall = newBall; // direkt referans al
        rb = currentBall.GetComponent<Rigidbody2D>();
        rb.isKinematic = true;
        haveBall = true;
    }
}

    public void LaunchBall()
    {
        if (haveBall)
        {
            rb.isKinematic = false;
            rb.linearVelocity = Vector2.right * 10f; // Adjust speed as needed
            haveBall = false;
        }
    }
}
