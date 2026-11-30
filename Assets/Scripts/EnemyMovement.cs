using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float horizontalDistance = 6f; // Horizontal distance from the enemy's starting position.
    public float moveSpeed = 5f; // Horizontal movement speed.
    public float stepDown = 2f; // Downward step after each horizontal movement cycle.
    private Vector3 startPosition; // Reference position for the current movement cycle.
    private int state; // Movement phase: right, center, left, center.
    private Vector3 currentTarget; // Target position for the current movement phase.

    public GameObject shooter; 
    public float hitRadius = 1.5f; // Maximum distance for contact with the shooter.

    void Start()
    {
        startPosition = transform.position;
        SetState(0);
    }

    void SetState(int newState)
    {
        state = newState;

        switch (state)
        {
            // Move right from the starting position.
            case 0:
                currentTarget = startPosition + new Vector3(1f, 0f, 0f) * horizontalDistance;
                break;

            // Return to the starting position.
            case 1:
                currentTarget = startPosition;
                break;
            
            // Move left from the starting position.
            case 2:
                currentTarget = startPosition + new Vector3(-1f, 0f, 0f) * horizontalDistance;
                break;
            
            // Return to the starting position.
            case 3:
                currentTarget = startPosition;
                break;
        }
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, currentTarget, moveSpeed * Time.deltaTime);
        
        // Advance to the next phase after reaching the target.
        if (Vector3.Distance(transform.position, currentTarget) <= 0.01f)
        {
            // After the fourth phase, descend and restart the movement cycle.
            if (state == 3) 
            {   
                startPosition = startPosition + new Vector3(0f, -1f, 0f) * stepDown;
                transform.position = startPosition;

                SetState(0);
            }
            else
            {
                SetState(state + 1);
            }
        }

        // End the game if an enemy reaches the shooter.
        if (shooter != null) 
        {
            float distanceToShooter= Vector3.Distance(transform.position, shooter.transform.position);

            if(distanceToShooter <= hitRadius)
            {
                Debug.Log("Game Over"); 
                Destroy(shooter);
                Time.timeScale = 0; // Pause gameplay after the shooter is hit.
            }
        }
    }
}

