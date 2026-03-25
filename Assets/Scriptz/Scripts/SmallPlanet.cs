using UnityEngine;

public class SmallPlanet : Planet
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.gravityStrength = 10f; 
        this.pullRadius = 5f;
    }
    
   void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, pullRadius);
    }
}
