using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class LevelManager : MonoBehaviour
{

    public int currentLevel = 1;

    public bool isLevelCompleted = false;

    public GameObject nextLevelButton;
    public GameObject restartLevelButton; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nextLevelButton.SetActive(false);
        restartLevelButton.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CompleteLevel()
    {
        isLevelCompleted = true;
        nextLevelButton.SetActive(true);
        // Logic to handle level completion, e.g., showing a success message or transitioning to the next level
    }

    public void FailLevel()
    {
        isLevelCompleted = false;
        restartLevelButton.SetActive(true);
        // Logic to handle level failure, e.g., showing a failure message or allowing the player to retry
    }
    public void LoadNextLevel()
    {   
        if(!isLevelCompleted)
            return;
        currentLevel++;
        isLevelCompleted = false;
        // Logic to load the next level, e.g., using SceneManager to load a new scene
        UnityEngine.SceneManagement.SceneManager.LoadScene("Level" + currentLevel);
    }

    public void RestartLevel()
    {
        // Logic to restart the current level, e.g., reloading the current scene
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }
}
