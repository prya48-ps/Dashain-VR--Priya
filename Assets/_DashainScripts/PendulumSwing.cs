using UnityEngine;

public class PendulumSwing : MonoBehaviour
{
    [Header("Pendulum Settings")]
    public float swingAngle = 30f;      // Max angle from the center
    public float swingSpeed = 2f;       // Speed of the swing

    private Quaternion initialRotation;

    void Start()
    {
        initialRotation = transform.localRotation;
    }

    void Update()
    {
        float angle = swingAngle * Mathf.Sin(Time.time * swingSpeed);
        Quaternion swingRotation = Quaternion.Euler(angle, 0f, 0f); // Swing on X-axis
        transform.localRotation = initialRotation * swingRotation;
    }
}
