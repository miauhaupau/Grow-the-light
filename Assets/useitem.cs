using UnityEngine;

public class ItemUseManager : MonoBehaviour
{
    public InventoryUI inventory;
    public VisibilityController visibility;

    [Header("Usable Items")]
    public Sprite waxSprite;     // drag your WAX sprite
    public Sprite bombSprite;    // drag your Bomb sprite

    public float resetRadius = 0.5f;
    public float bombRange = 20f; // max range to search for enemies

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) TryUseItem(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) TryUseItem(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) TryUseItem(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) TryUseItem(3);
    }

    void TryUseItem(int slot)
    {
        Sprite used = inventory.UseItem(slot);
        if (used == null) return;

        if (used == waxSprite)
        {
            visibility.radius = resetRadius;
            Debug.Log("WAX used! Radius restored.");
        }
        else if (used == bombSprite)
        {
            ExplodeNearestEnemy();
        }
    }

    void ExplodeNearestEnemy()
    {
        // Find all enemies in scene (tag them as "Enemy")
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        if (enemies.Length == 0) return;

        GameObject nearest = null;
        float minDist = Mathf.Infinity;

        foreach (GameObject enemy in enemies)
        {
            float dist = Vector3.Distance(transform.position, enemy.transform.position);
            if (dist < minDist && dist <= bombRange)
            {
                minDist = dist;
                nearest = enemy;
            }
        }

        if (nearest != null)
        {
            // Blow up enemy (destroy or apply damage)
            Destroy(nearest);
            Debug.Log("💣 Bomb exploded! Destroyed " + nearest.name);
        }
        else
        {
            Debug.Log("No enemies in range!");
        }
    }
}
