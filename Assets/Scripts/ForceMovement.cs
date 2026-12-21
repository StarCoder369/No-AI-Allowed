using UnityEngine;
using UnityEngine.InputSystem;

public class ForceMovement : MonoBehaviour
{
    public InputActionReference moveAction;
    public Rigidbody rb;

    public float moveSpeed;
    public float maxSpeed;

    Vector3 moveDir = Vector3.zero;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnEnable()
    {
        moveAction.action.Enable();
    }

    void OnDisable()
    {
        moveAction.action.Disable();
    }

    void Update()
    {
        // Reads the value of the input
        moveDir = moveAction.action.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {
        // Getting the direction of input
        Vector3 dir = new(moveDir.x, 0, moveDir.y);

        // Adds force using the move speed, multiplied by the dir
        rb.AddForce(moveSpeed * dir, ForceMode.Force);

        // This gets the linear velocity, but without the y, since we don't want to cap the falling speed yet
        Vector3 vel = new(rb.linearVelocity.x, 0, rb.linearVelocity.z);
        if (vel.magnitude > maxSpeed)
        {
            //normalized makes it so the length is 1, so multiplying it by max speed makes it what we want
            Vector3 limitedVel = vel.normalized * maxSpeed;

            // Then, make the linear velocity be set to the limited velocity, while keeping the y the same so falling is not affected, only horizontal movement
            rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
        }
    }
}
