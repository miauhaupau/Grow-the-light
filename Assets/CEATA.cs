using UnityEngine;
using UnityEngine.UI;

public class FogOfWar : MonoBehaviour
{
    public Transform player;
    public int textureSize = 512;
    public float worldSize = 100f; // size of your terrain
    public float revealRadius = 5f;

    private Texture2D fogTexture;
    private Color[] pixels;

    void Start()
    {
        // Make the texture gray (instead of black)
        fogTexture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false);
        pixels = new Color[textureSize * textureSize];
        for (int i = 0; i < pixels.Length; i++) 
            pixels[i] = Color.gray;  // unexplored = gray
        fogTexture.SetPixels(pixels);
        fogTexture.Apply();

        // Put this texture on the RawImage
        GetComponent<RawImage>().texture = fogTexture;
    }

    void Update()
    {
        // Convert player world position into texture coordinates
        float px = (player.position.x / worldSize + 0.5f) * textureSize;
        float py = (player.position.z / worldSize + 0.5f) * textureSize;

        int r = Mathf.RoundToInt(revealRadius / worldSize * textureSize);

        for (int y = -r; y <= r; y++)
        {
            for (int x = -r; x <= r; x++)
            {
                int tx = Mathf.RoundToInt(px + x);
                int ty = Mathf.RoundToInt(py + y);
                if (tx >= 0 && tx < textureSize && ty >= 0 && ty < textureSize)
                {
                    float dist = Mathf.Sqrt(x * x + y * y);
                    if (dist < r)
                    {
                        pixels[ty * textureSize + tx] = Color.clear; // reveal (transparent)
                    }
                }
            }
        }
        fogTexture.SetPixels(pixels);
        fogTexture.Apply();
    }
}