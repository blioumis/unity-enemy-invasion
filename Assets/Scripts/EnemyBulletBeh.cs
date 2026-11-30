using UnityEngine;

public class EnemyBulletBeh : MonoBehaviour
{
    public float fallSpeed = 10f; // Downward movement speed of enemy projectiles.
    public GameObject shooter;
    public float hitRadius = 1.5f; // Maximum distance for a projectile to hit the shooter.

    void Start()
    {
        shooter = GameObject.FindWithTag("Player"); // Locate the shooter using the Player tag.
    }

    void Update()
    {
        transform.position = transform.position + new Vector3(0f, -1f, 0f) * fallSpeed * Time.deltaTime;

        // Remove the projectile when it reaches the ground.
        if (transform.position.y <= 0f) 
        {
            Destroy(gameObject);
            return;
        }

        // Detect a hit using the distance to the shooter.
        if(shooter != null)
        {
            float distanceToShooter = Vector3.Distance(transform.position, shooter.transform.position);

            if (distanceToShooter <= hitRadius)
            {
                Debug.Log("Game Over");
                Destroy(shooter);
                Destroy(gameObject);
                Time.timeScale = 0; // Pause gameplay after the shooter is hit.
            }
        }
    }
}
