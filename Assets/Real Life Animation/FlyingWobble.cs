using UnityEngine;

public class FlyingWobble : MonoBehaviour
{
    [Header("Vertical Wobble")]
    [SerializeField] private float minAmplitude = 0.2f;
    [SerializeField] private float maxAmplitude = 0.5f;
    [SerializeField] private float minSpeed = 1.5f;
    [SerializeField] private float maxSpeed = 3.0f;

    [Header("Subtle Tilt (Optional)")]
    [SerializeField] private bool enableTilt = true;
    [SerializeField] private float tiltAngle = 5f;

    private Vector3 startLocalPos;
    private Quaternion startLocalRot;
    private float amplitude;
    private float speed;
    private float timeOffset;

    private void Start()
    {
        startLocalPos = transform.localPosition;
        startLocalRot = transform.localRotation;

        // Randomize values so multiple flying objects don't wobble in sync
        amplitude = Random.Range(minAmplitude, maxAmplitude);
        speed = Random.Range(minSpeed, maxSpeed);
        timeOffset = Random.Range(0f, Mathf.PI * 2f);
    }

    private void Update()
    {
        float wave = Mathf.Sin((Time.time * speed) + timeOffset);

        // Apply vertical wobble using localPosition
        Vector3 newPos = startLocalPos;
        newPos.y += wave * amplitude;
        transform.localPosition = newPos;

        // Slightly pitch/roll with the wobble
        if (enableTilt)
        {
            float tilt = Mathf.Cos((Time.time * speed) + timeOffset) * tiltAngle;
            transform.localRotation = startLocalRot * Quaternion.Euler(tilt, 0f, tilt * 0.5f);
        }
    }
}