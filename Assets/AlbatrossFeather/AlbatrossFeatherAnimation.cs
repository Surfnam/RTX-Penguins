using UnityEngine;

public class AlbatrossFeatherAnimation : MonoBehaviour
{
    [Header("Albatross Feather Motion")]
    public float featherRotationSpeed = 60f;
    public float featherHoverSpeed = 2.0f;
    public float featherHoverHeight = 0.2f;
    public float featherTiltAngle = 15f;

    private Vector3 featherStartLocalPos;

    private void Start()
    {
        featherStartLocalPos = transform.localPosition;
        // Give the feather a natural diagonal tilt
        transform.localRotation = Quaternion.Euler(0f, 0f, -featherTiltAngle);
    }

    private void Update()
    {
        // Spin smoothly around world Y axis
        transform.Rotate(Vector3.up, featherRotationSpeed * Time.deltaTime, Space.World);

        // Bob up and down smoothly
        float newY = featherStartLocalPos.y + Mathf.Sin(Time.time * featherHoverSpeed) * featherHoverHeight;
        transform.localPosition = new Vector3(featherStartLocalPos.x, newY, featherStartLocalPos.z);
    }
}
