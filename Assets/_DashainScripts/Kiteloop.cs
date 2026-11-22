using UnityEngine;

public class SkyKite : MonoBehaviour
{
    public Transform centerPoint;   // Center of your scene
    public float radius = 8f;       // How wide the kite loops around
    public float height = 15f;      // Height in the sky
    public float speed = 0.5f;      // Looping speed
    public float wobbleAmount = 0.5f;   // For subtle flutter/wobble
    public float wobbleSpeed = 1f;      // Speed of fluttering

    private float angleOffset;

    void Start()
    {
        // Randomize the kiteÅfs initial offset so they donÅft all move the same
        angleOffset = Random.Range(0f, 360f);
    }

    void Update()
    {
        if (centerPoint == null) return;

        float angle = angleOffset + Time.time * speed * 360f;
        float radians = angle * Mathf.Deg2Rad;

        // Calculate loop position
        float x = Mathf.Cos(radians) * radius;
        float z = Mathf.Sin(radians) * radius;

        // Add small flutter/wobble to simulate wind
        float wobbleX = Mathf.Sin(Time.time * wobbleSpeed + angleOffset) * wobbleAmount;
        float wobbleZ = Mathf.Cos(Time.time * wobbleSpeed + angleOffset) * wobbleAmount;

        Vector3 newPosition = centerPoint.position + new Vector3(x + wobbleX, height, z + wobbleZ);
        transform.position = newPosition;

        // Look in direction of motion
        Vector3 nextPosition = centerPoint.position + new Vector3(
            Mathf.Cos(radians + 0.01f) * radius,
            height,
            Mathf.Sin(radians + 0.01f) * radius
        );
        Vector3 direction = (nextPosition - newPosition).normalized;
        transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
    }
}
