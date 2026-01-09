using UnityEngine;

public class ProximityWatering : MonoBehaviour
{
    [Header("Detection Settings")]
    [Tooltip("The distance in meters at which the gun activates.")]
    public float activationRange = 5.0f; // 5 Meters

    [Header("Movement Settings")]
    [Tooltip("How fast the turret sweeps back and forth.")]
    public float sweepSpeed = 1.0f;
    [Tooltip("The angle in degrees the turret rotates.")]
    public float sweepAngle = 30.0f;

    [Header("References")]
    [Tooltip("Drag your XR Origin or Main Camera here.")]
    public Transform playerTarget;
    [Tooltip("The Particle System simulating water.")]
    public ParticleSystem waterStream;
    [Tooltip("The part of the mesh that should rotate (Optional).")]
    public Transform turretHead;

    private Quaternion initialRotation;

    void Start()
    {
        // Disable water on start
        if (waterStream != null)
        {
            waterStream.Stop();
        }

        // Remember where the gun was facing initially
        if (turretHead != null)
        {
            initialRotation = turretHead.localRotation;
        }

        // Auto-attempt to find the XR Origin if not assigned
        if (playerTarget == null)
        {
            // Checks for standard Unity 6 / XR Interaction Toolkit naming
            GameObject xrRig = GameObject.Find("XR Origin");
            if (xrRig == null) xrRig = GameObject.Find("XR Origin (XR Rig)");

            // Fallback to Main Camera if Rig isn't found
            if (xrRig != null)
                playerTarget = xrRig.transform;
            else
                playerTarget = Camera.main.transform;
        }
    }

    void Update()
    {
        if (playerTarget == null) return;

        // Check distance in meters
        float distance = Vector3.Distance(transform.position, playerTarget.position);

        if (distance <= activationRange)
        {
            EngageWatering();
        }
        else
        {
            DisengageWatering();
        }
    }

    void EngageWatering()
    {
        // 1. Turn on particles if they aren't already playing
        if (waterStream != null && !waterStream.isPlaying)
        {
            waterStream.Play();
        }

        // 2. Rotate the head to simulate scanning the field
        if (turretHead != null)
        {
            // Uses a Sine wave to oscillate back and forth
            float rotationY = Mathf.Sin(Time.time * sweepSpeed) * sweepAngle;
            turretHead.localRotation = initialRotation * Quaternion.Euler(0, rotationY, 0);
        }
    }

    void DisengageWatering()
    {
        // Turn off particles
        if (waterStream != null && waterStream.isPlaying)
        {
            waterStream.Stop();
        }

        // Optional: Return to initial rotation gradually (omitted for simplicity)
    }

    // Visualization for the Editor to see the range
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, activationRange);
    }
}