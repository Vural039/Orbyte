using UnityEngine;

public class BigPlanet : Planet
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.gravityStrength = 20f; 
        this.pullRadius = 5f;
    }

   
}
