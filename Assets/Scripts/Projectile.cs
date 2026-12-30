using UnityEngine;

public class Projectile : MonoBehaviour
{
    public Rigidbody rb;

    public float baseSpeed;

    public float timeForMaxSpeed;
    public AnimationCurve speedMult;

    float startTime;
    float timeElapsed;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // Sets the start time so timeElapsed can be calculated later.
        startTime = Time.time;
    }

    void Update()
    {
        timeElapsed = Time.time - startTime;
        // So this should set the linearvelocity to the speed depending on the animation curve, and also go forward.
        rb.linearVelocity = baseSpeed * (1f + speedMult.Evaluate(Mathf.Clamp01(timeElapsed / timeForMaxSpeed))) * transform.forward;
    }
}
