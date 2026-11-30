using UnityEngine;

public class CamController : MonoBehaviour
{
    public float moveSpeed = 30f; // Horizontal camera movement speed on the X and Z axes.
    public float verticalSpeed = 10f; // Vertical camera movement speed on the Y axis.
    public float rotationSpeed = 150f; // Rotation speed around the camera's vertical axis.

    void Update()
    {
        Vector3 pos = transform.position;

        // Move the camera along the X axis.
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            pos = pos + Vector3.left * moveSpeed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            pos = pos + Vector3.right * moveSpeed * Time.deltaTime;
        }

        // Move the camera along the Z axis.
        if (Input.GetKey(KeyCode.UpArrow))
        {
            pos = pos + Vector3.forward * moveSpeed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            pos = pos + Vector3.back * moveSpeed * Time.deltaTime;
        }

        // Adjust camera height along the Y axis.
        if (Input.GetKey(KeyCode.KeypadPlus))
        {
            pos = pos + Vector3.up * verticalSpeed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.KeypadMinus))
        {
            pos = pos + Vector3.down * verticalSpeed * Time.deltaTime;
        }

        transform.position = pos;

        // Rotate the camera around its own position.
        if (Input.GetKey(KeyCode.R))
        {
            transform.RotateAround(transform.position, Vector3.up, rotationSpeed * Time.deltaTime);
        }
    }
}
