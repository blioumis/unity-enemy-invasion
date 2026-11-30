using UnityEngine;

public class ShooterBulletBeh : MonoBehaviour
{
    public float speed = 25f; // Upward movement speed of the shooter's projectile.
    public float maxY = 60f; // Maximum projectile height before it is removed.
    public float hitRadius = 3f; // Maximum distance for a projectile to hit an enemy.

    void Update()
    {
        transform.position = transform.position + new Vector3(0f, 1f, 0f) * speed * Time.deltaTime;

        // Remove projectiles that reach the height limit.
        if (transform.position.y >= maxY)
        {
            Destroy(gameObject);
            return;
        }

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        // Check the projectile against each active enemy.
        for (int i = 0; i < enemies.Length; i++)
        {
            GameObject enemy = enemies[i];
            if (enemy == null)
            {
                continue;
            }

            float dist = Vector3.Distance(transform.position, enemy.transform.position);

            // A hit destroys both the enemy and the projectile.
            if (dist < hitRadius)
            {
                GameObject[] remaining = GameObject.FindGameObjectsWithTag("Enemy");
                
                // Declare victory when the last remaining enemy is hit.
                if (remaining.Length == 1)
                {
                    Debug.Log("You Won");
                    Time.timeScale = 0; // Pause gameplay when all enemies have been defeated.
                }

                Destroy(enemy); 
                Destroy(gameObject); 

                break;
            }
        }
    }
}
