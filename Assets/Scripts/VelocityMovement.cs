using UnityEngine;
using UnityEngine.InputSystem;

public class VelocityMovement : MonoBehaviour
{
    public InputActionReference moveAction;

    public float moveSpeed;

    public Rigidbody rb;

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
        moveDir = moveAction.action.ReadValue<Vector2>();
    }

    void FixedUpdate()
    {
        Vector3 dir = new(moveDir.x, 0, moveDir.y);

        //normalizes it
        dir = dir.normalized;

        Vector3 targetVel = dir * moveSpeed;
        targetVel.y = rb.linearVelocity.y;

        rb.linearVelocity = targetVel;
    }
}
