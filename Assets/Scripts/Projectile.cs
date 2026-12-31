using UnityEngine;

public class Projectile : MonoBehaviour
{
    public Rigidbody rb;

    public float baseSpeed;

    public float timeForMaxSpeed;
    public float speedMultMax = 1;
    public float impactForce = 1;
    public AnimationCurve speedMult;

    public LayerMask layersToExclude;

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
        rb.linearVelocity = baseSpeed * (1f + speedMult.Evaluate(Mathf.Clamp01(timeElapsed / timeForMaxSpeed)) * speedMultMax) * transform.forward;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.attachedRigidbody != null && !other.attachedRigidbody.isKinematic && !other.gameObject.IsInLayerMask(layersToExclude))
        {
            // Finds the closest point at time of impact
            Vector3 hitpoint = other.ClosestPoint(transform.position);

            // The direction the projectile is flying is the direction the object should be pushed
            Vector3 forceDir = rb.linearVelocity.normalized;

            other.attachedRigidbody.AddForceAtPosition(forceDir * impactForce, hitpoint, ForceMode.Impulse);
        }

        if (!other.isTrigger && !other.gameObject.IsInLayerMask(layersToExclude))
        {
            Destroy(gameObject);
        }
    }
}
