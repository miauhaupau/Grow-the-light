using UnityEngine;

public class CubeMovementAmongUs : MonoBehaviour
{
    public float speed = 5f;   // movement speed

    void Update()
    {
        // Get input (WASD / Arrow Keys)
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        // Combine + normalize so diagonals aren't faster
        Vector3 move = new Vector3(moveX, 0, moveZ).normalized;

        // Move in world space (XZ plane)
        transform.Translate(move * speed * Time.deltaTime, Space.World);

        // Face the direction of movement
        if (move != Vector3.zero)
        {
            Quaternion toRotation = Quaternion.LookRotation(move, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotation, 720 * Time.deltaTime);
        }
    }
}
