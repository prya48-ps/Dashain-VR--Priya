using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class KiteController : MonoBehaviour
{
    [Header("Wind Settings")]
    public Vector3 windDirection = new Vector3(1, 0.2f, 0.5f);
    public float windStrength = 5f;
    public float windVariation = 0.3f;

    [Header("Kite Behavior")]
    public float turnSpeed = 1f;
    public float liftForce = 2f;

    [Header("Tether Settings (Optional)")]
    public bool useTether = false;
    public Vector3 anchorPoint = new Vector3(0, 5, 0);
    public float tetherSpring = 10f;
    public float tetherDamper = 2f;
    public float tetherMaxDistance = 8f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        windDirection.Normalize();

        // Set physics behavior for kite
        rb.useGravity = false;
        rb.linearDamping = 2f;           // Replaces linearDamping
        rb.angularDamping = 4f;    // Replaces angularDamping
        rb.maxAngularVelocity = 2f;

        // Create tether if enabled
        if (useTether)
        {
            SpringJoint joint = gameObject.AddComponent<SpringJoint>();
            joint.autoConfigureConnectedAnchor = false;
            joint.connectedAnchor = anchorPoint;
            joint.spring = tetherSpring;
            joint.damper = tetherDamper;
            joint.maxDistance = tetherMaxDistance;
        }
    }

    void FixedUpdate()
    {
        // Simulate slight wind fluctuation
        Vector3 windNoise = new Vector3(
            Random.Range(-windVariation, windVariation),
            Random.Range(-windVariation * 0.5f, windVariation * 0.5f),
            Random.Range(-windVariation, windVariation)
        );

        Vector3 finalWind = (windDirection + windNoise).normalized * windStrength;

        // Apply wind force and upward lift
        rb.AddForce(finalWind);
        rb.AddForce(transform.up * liftForce);

        // Rotate kite toward wind direction smoothly
        Quaternion targetRotation = Quaternion.LookRotation(finalWind, Vector3.up);
        Quaternion smoothedRotation = Quaternion.Slerp(rb.rotation, targetRotation, turnSpeed * Time.fixedDeltaTime);
        rb.MoveRotation(smoothedRotation);
    }

    void OnDrawGizmosSelected()
    {
        if (useTether)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(anchorPoint, 0.2f);
            Gizmos.DrawLine(transform.position, anchorPoint);
        }
    }
}
