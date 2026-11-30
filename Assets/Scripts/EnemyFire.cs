using UnityEngine;

public class EnemyFire : MonoBehaviour
{
    public GameObject bulletPrefab; // Prefab instantiated when the enemy fires.
    public float minDelay = 2.5f; // Minimum delay between shots.
    public float maxDelay = 5f; // Maximum delay between shots.
    public float bulletOffsetY = 3f; // Vertical offset below the enemy for bullet spawning.
    private float nextShotTime; // Time of the next scheduled shot.

    void Start()
    {
        ScheduleNextShot();
    }

    void ScheduleNextShot() // Schedule the next shot after a random delay.
    {
        nextShotTime = Time.time + Random.Range(minDelay, maxDelay);
    }

    void Update()
    {
        if(Time.time >= nextShotTime)
        {
            Fire();
            ScheduleNextShot();
        }
    }

    void Fire() // Spawn a projectile below the enemy.
    {
        if(bulletPrefab == null)
        {
            return;
        }

        Vector3 spawnPos = transform.position + new Vector3(0f, -1f, 0f) * bulletOffsetY; // Place the projectile below the enemy's current position.
        Instantiate(bulletPrefab, spawnPos, Quaternion.identity);
    }
}
