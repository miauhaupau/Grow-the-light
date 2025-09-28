using UnityEngine;

public class BombExplosion : MonoBehaviour
{
    [Header("Bomb Settings")]
    public float bombRange = 20f;                 // max distance to search for enemies

    [Header("Effects")]
    public GameObject explosionPrefab;            // particle prefab to spawn at enemy
    public AudioClip explosionSound;              // optional sound
    [Range(0f, 1f)] public float explosionVolume = 1f;

    // Call this method to trigger the bomb effect (e.g. from ItemUseManager)
    public void ExplodeNearestEnemy()
    {
        // Find all enemies by tag
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        if (enemies == null || enemies.Length == 0)
        {
            Debug.Log("💣 Bomb: no enemies in scene.");
            return;
        }

        GameObject nearest = null;
        float minDist = Mathf.Infinity;

        foreach (GameObject enemy in enemies)
        {
            if (enemy == null) continue;

            float dist = Vector3.Distance(transform.position, enemy.transform.position);
            if (dist < minDist && dist <= bombRange)
            {
                minDist = dist;
                nearest = enemy;
            }
        }

        if (nearest == null)
        {
            Debug.Log("💣 Bomb: no enemies in range.");
            return;
        }

        // 🔹 Spawn explosion effect
        if (explosionPrefab != null)
        {
            Instantiate(explosionPrefab, nearest.transform.position, Quaternion.identity);
        }

        // 🔹 Play explosion sound
        if (explosionSound != null)
        {
            AudioSource.PlayClipAtPoint(explosionSound, nearest.transform.position, explosionVolume);
        }

        // 🔹 Destroy the enemy
        Destroy(nearest);
        Debug.Log("💣 Bomb exploded! Destroyed " + nearest.name);
    }
}
