using UnityEngine;
using UnityEngine.SceneManagement;

public class LightRadiusDeath : MonoBehaviour
{
    public Light lightSource;   // Assign your light in Inspector
    public float radius = 5f;   // Starting radius

    void Update()
    {
        // Example: shrink the radius over time
        if (radius > 0)
        {
            radius -= Time.deltaTime; 
            lightSource.range = radius;
        }

        // If radius hits 0 or lower, load "You Died"
        if (radius <= 0)
        {
            SceneManager.LoadScene("You Died");
        }
    }
}
