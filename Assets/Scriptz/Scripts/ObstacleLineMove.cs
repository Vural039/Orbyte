using UnityEngine;
using System.Collections;

public class ObstacleLineMove : MonoBehaviour
{ 

    public float speed = 5f; // Speed of the obstacle line movement
    public Transform transform;
    public float waitTime = 2f; // Time to wait before moving again
    private bool isMoving = false; // Flag to check if the obstacle line is currently moving    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // public void MoveObstacleLine()
    // {
    //     if (!isMoving)
    //     {
    //         StartCoroutine(MoveLine());
    //     }
    // }
}
