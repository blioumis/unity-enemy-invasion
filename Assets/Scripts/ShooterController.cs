using UnityEngine;

public class ShooterController : MonoBehaviour
{
    public float moveSpeed = 12f; // Horizontal movement speed of the shooter.
    public float minX = -26f; // Minimum allowed X position.
    public float maxX = 26f; // Maximum allowed X position.
    public GameObject bulletPrefab; // Prefab used for player projectiles.
    public float bulletOffsetY = 1.5f; // Vertical spawn offset above the shooter.
    
    void Update()
    {
        float direction = 0f;

        if (Input.GetKey(KeyCode.J))
        {
            direction = -1f;
        }
        else if (Input.GetKey(KeyCode.L))
        {
            direction = 1f;
        }

        if (direction != 0f)
        {
            Vector3 pos = transform.position;
            pos.x = pos.x + direction * moveSpeed * Time.deltaTime;
            
            // Clamp the shooter to the horizontal movement limits.
            if (pos.x < minX)
            {
                pos.x = minX;
            }

            if (pos.x > maxX)
            {
                pos.x = maxX;
            }

            transform.position = pos;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Fire();
        }
    }

    void Fire()
    {
        if (bulletPrefab == null)
        {
            return;
        }

        Vector3 spawnPos = transform.position + new Vector3(0f, 1f, 0f) * bulletOffsetY; // Spawn the projectile above the shooter's current position.
        Instantiate(bulletPrefab, spawnPos, Quaternion.identity);
    }
}
