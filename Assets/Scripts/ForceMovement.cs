using UnityEngine;
using UnityEngine.InputSystem;

public class ForceMovement : MonoBehaviour
{
    public InputActionReference moveAction;
    public Rigidbody rb;

    public float moveSpeed;
    public float maxSpeed;

    public float ballRadius;

    public GameObject visualChild;

    Vector3 moveDir = Vector3.zero;

    Camera mainCam;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        visualChild = transform.GetChild(0).gameObject;

        mainCam = Camera.main;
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

        // Makes the visual update
        UpdateBallModelRotation();
    }

    void FixedUpdate()
    {
        Vector3 cameraForward = mainCam.transform.forward;
        cameraForward.y = 0;

        Vector3 cameraRight = mainCam.transform.right;
        cameraRight.y = 0;

        cameraForward.Normalize();
        cameraRight.Normalize();

        // Getting the direction of input
        Vector3 dir = (moveDir.y * cameraForward + cameraRight * moveDir.x).normalized;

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

    public void UpdateBallModelRotation()
    {
        // Gets distance ball has moved in the last frame
        Vector3 movement = rb.linearVelocity * Time.deltaTime;

        // Gives total distance traveled, not caring about direction
        float distance = movement.magnitude;

        // Doesn't do any calculations if ball is barely moving
        if (distance < 0.001f)
        {
            return;
        }

        // Makes a line go down from the ball
        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, ballRadius + 0.2f))
        {
            // Finds the axis it has to rotate around using the normal of the object the raycast hits, and the movement var
            Vector3 rotationAxis = Vector3.Cross(hit.normal, movement).normalized;

            // How much the ball should rotate
            float angle = distance * Mathf.Rad2Deg / ballRadius;

            // Applies the rotation
            visualChild.transform.localRotation = Quaternion.Euler(rotationAxis * angle) * visualChild.transform.localRotation;
        }
    }
}
