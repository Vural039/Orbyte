using UnityEngine;

public class GameManager : MonoBehaviour
{

    public GameObject ball;
    public GameObject lastBall;
    public Vector3 ballSpawnPoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ballSpawnPoint = ball.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void RestartGame()
    {
            Time.timeScale = 1f; // Oyun durmaz
        // Logic to restart the game, e.g., reloading the current scene
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }

    public void ResetBall()
    {
        lastBall = GameObject.FindWithTag("ball");
        if (lastBall != null)
        {
            Destroy(lastBall);
        }
        Instantiate(ball, ballSpawnPoint, Quaternion.identity);
    }
}
