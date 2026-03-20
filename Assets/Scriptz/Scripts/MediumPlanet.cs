using UnityEngine;

public class MediumPlanet : Planet
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.gravityStrength = 15f; 
        this.pullRadius = 5f;
    }

   
}
