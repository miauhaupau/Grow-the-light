using UnityEngine;
using UnityEngine.SceneManagement;

public class StartGame : MonoBehaviour
{
    void Update()
    {
        // Check if any key is pressed
        if (Input.anyKeyDown)
        {
            // Load the next scene (replace "GameScene" with your actual scene name)
            SceneManager.LoadScene("SampleScene");
        }
    }
}