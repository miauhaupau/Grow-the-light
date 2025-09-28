using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToMenu : MonoBehaviour
{
    public string menuSceneName = "PressAnyKey"; // change this to match your menu scene's name

    void Update()
    {
        // If any key is pressed, go back to menu
        if (Input.anyKeyDown)
        {
            SceneManager.LoadScene(menuSceneName);
        }
    }
}
