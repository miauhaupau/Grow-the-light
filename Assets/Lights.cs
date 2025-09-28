using UnityEngine;

[RequireComponent(typeof(UnityEngine.Light))]
public class PlayerLight : MonoBehaviour
{
    public VisibilityController visibilityController;
    public float maxIntensity = 2f;
    public float minIntensity = 0f;
    public float maxRange = 10f;
    public float minRange = 0f;

    private UnityEngine.Light playerLight;

    void Awake()
    {
        playerLight = GetComponent<UnityEngine.Light>();
    }

    void Update()
    {
        if (visibilityController == null) return;

        float t = Mathf.Clamp01(visibilityController.radius);

        playerLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, t);
        playerLight.range = Mathf.Lerp(minRange, maxRange, t);
    }
}
