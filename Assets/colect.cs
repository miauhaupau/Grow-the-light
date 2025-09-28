using UnityEngine;

public class Coin : MonoBehaviour
{
    public int value = 1; // how much this coin gives

    void OnTriggerEnter(Collider other)
    {
        PlayerMoney player = other.GetComponent<PlayerMoney>();
        if (player != null)
        {
            player.AddMoney(value);  // add money to player
            Destroy(gameObject);     // remove coin after collecting
        }
    }
}
