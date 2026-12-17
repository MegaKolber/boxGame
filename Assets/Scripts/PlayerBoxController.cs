using UnityEngine;

public class PlayerBoxController : MonoBehaviour
{
    public float moveTorque = 20f;
    public float maxSpeed = 8f;
    public float maxAngularSpeed = 8f;

    public Transform cameraTransform;
    public Rigidbody rb;

    void Start()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        //Cursor.lockState = CursorLockMode.Locked;
    }

    void FixedUpdate()
    {
        if (!GameManager.Instance.GameStarted)
            return;

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // Get camera directions
        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;

        // Keep movement flat on ground
        camForward.y = 0;
        camRight.y = 0;

        camForward.Normalize();
        camRight.Normalize();

        // Movement direction based on camera
        Vector3 moveDirection = (camForward * vertical + camRight * horizontal).normalized;

        if (moveDirection.magnitude > 0.1f)
        {
            // Convert movement direction into rolling torque
            Vector3 torqueDirection = new Vector3(
                moveDirection.z,
                0,
                -moveDirection.x
            );

            rb.AddTorque(torqueDirection * moveTorque, ForceMode.Force);
        }

        // Limit normal movement speed
        if (rb.velocity.magnitude > maxSpeed)
        {
            rb.velocity = rb.velocity.normalized * maxSpeed;
        }

        // Limit spinning speed
        if (rb.angularVelocity.magnitude > maxAngularSpeed)
        {
            rb.angularVelocity = rb.angularVelocity.normalized * maxAngularSpeed;
        }
    }
}