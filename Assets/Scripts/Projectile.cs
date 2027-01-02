
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public Rigidbody rb;

    public float baseSpeed;
    public float timeForMaxSpeed;
    public float speedMultMax = 1;
    public AnimationCurve speedMult;

    public float baseImpactForce = 1;
    public float timeForMaxForce;
    public float forceMultMax = 1;
    public AnimationCurve forceMult;

    public float baseDmg = 1;
    public float timeForMaxDmg;
    public float dmgMultMax = 1;
    public AnimationCurve dmgMult;

    public float baseSize = 1;
    public float timeForMaxSize;
    public float sizeMultMax = 1;
    public AnimationCurve sizeMult;

    public LayerMask layersToExclude;

    float startTime;
    float timeElapsed;
    float impactForce;
    float damage;

    float chargeDmgMult;
    float chargeSpeedMult;
    float chargeImpactMult;
    float chargeSizeMult;

    bool shot;

    Transform chargePoint;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        impactForce = baseImpactForce;
        damage = baseDmg;
    }

    void Update()
    {
        if (shot)
        {
            timeElapsed = Time.time - startTime;

            rb.linearVelocity = baseSpeed * (1f + speedMult.Evaluate(Mathf.Clamp01(timeElapsed / timeForMaxSpeed)) * speedMultMax) * chargeSpeedMult * transform.forward;

            impactForce = baseImpactForce * (1f + forceMult.Evaluate(Mathf.Clamp01(timeElapsed / timeForMaxForce)) * forceMultMax) * chargeImpactMult;

            damage = baseDmg * (1f + dmgMult.Evaluate(Mathf.Clamp01(timeElapsed / timeForMaxDmg)) * dmgMultMax) * chargeDmgMult;

            float currentSize = baseSize * (1f + sizeMult.Evaluate(Mathf.Clamp01(timeElapsed / timeForMaxSize)) * sizeMultMax) * chargeSizeMult;

            transform.localScale = new Vector3(currentSize, currentSize, currentSize);
        }
        else
        {
            if (chargePoint != null)
            {
                transform.position = chargePoint.position;
            }
        }
    }

    public void Hold(Transform holdPoint)
    {
        chargePoint = holdPoint;
    }

    public void UpdateHold(float sizeMult)
    {
        transform.localScale = new Vector3(baseSize * sizeMult, baseSize * sizeMult, baseSize * sizeMult);
    }

    public void Shoot(float dmgMult, float speedMultiplier, float impactMult, float sizeMult)
    {
        startTime = Time.time;
        timeElapsed = 0;

        chargeDmgMult = dmgMult;
        chargeSpeedMult = speedMultiplier;
        chargeImpactMult = impactMult;
        chargeSizeMult = sizeMult;

        transform.localScale = new Vector3(baseSize * sizeMult, baseSize * sizeMult, baseSize * sizeMult);

        chargePoint = null;
        shot = true;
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

            // Apply projectile damage here using the calculated damage value.
            // Pass damage to your health/damage system as needed.
        }

        if (!other.isTrigger && !other.gameObject.IsInLayerMask(layersToExclude))
        {
            Destroy(gameObject);
        }
    }
}
