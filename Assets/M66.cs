using UnityEngine;

public class TitleBounce : MonoBehaviour
{
    public float moveDistance = 5f;   // cât de mult se mișcă (foarte puțin)
    public float moveSpeed = 0.8f;    // viteză lentă
    private Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        float newY = Mathf.Sin(Time.time * moveSpeed) * moveDistance;
        transform.localPosition = startPos + new Vector3(0, newY, 0);
    }
}
