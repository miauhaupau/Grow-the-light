using UnityEngine;
using UnityEngine.SceneManagement;

public class VisibilityController : MonoBehaviour
{
    public Material visibilityMaterial;
    public Transform player;
    public Camera cam;

    [Range(0f, 1f)]
    public float radius = 0.5f;
    public float shrinkSpeed = 0.05f; // Units per second

    void Update()
    {
        // Shrink over time
        radius -= shrinkSpeed * Time.deltaTime;
        radius = Mathf.Max(0f, radius); // Clamp to 0

        // Update shader
        visibilityMaterial.SetFloat("_CircleRadius", radius);

        // Convert player world position to screen UV (0–1)
        Vector3 screenPos = cam.WorldToViewportPoint(player.position);
        visibilityMaterial.SetVector("_ScreenCenter", new Vector2(screenPos.x, screenPos.y));

        // 🔹 Check if radius has hit zero
        if (radius <= 0f)
        {
            SceneManager.LoadScene("You Died");
        }
    }
}
