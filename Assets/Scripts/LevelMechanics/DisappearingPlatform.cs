using System.Collections;
using UnityEngine;

public class DisappearingPlatform : MonoBehaviour
{
    [Header("Timing")]
    [SerializeField] private float disappearDelay = 1.5f; // Lower = harder
    [SerializeField] private float respawnDelay = 3.0f;

    [Header("Shake Warning")]
    [SerializeField] private bool shakeBeforeDisappear = true;
    [SerializeField] private float shakeIntensity = 0.05f;

    private Renderer[] renderers;
    private Collider[] colliders;
    private Vector3 originalPosition;
    private bool isTriggered = false;

    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();
        colliders = GetComponentsInChildren<Collider>();
        originalPosition = transform.localPosition;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!isTriggered && collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(DisappearRoutine());
        }
    }

    // Fallback if you use a thin Trigger collider on top (e.g., for CharacterController)
    private void OnTriggerEnter(Collider other)
    {
        if (!isTriggered && other.CompareTag("Player"))
        {
            StartCoroutine(DisappearRoutine());
        }
    }

    private IEnumerator DisappearRoutine()
    {
        isTriggered = true;
        float elapsed = 0f;

        // Countdown with optional shake
        while (elapsed < disappearDelay)
        {
            if (shakeBeforeDisappear)
            {
                Vector3 offset = Random.insideUnitSphere * shakeIntensity;
                offset.y = 0f; // Keep vertical height steady so the penguin doesn't jitter off
                transform.localPosition = originalPosition + offset;
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        // Reset position and hide platform
        transform.localPosition = originalPosition;
        SetPlatformActive(false);

        // Wait before respawning
        yield return new WaitForSeconds(respawnDelay);

        SetPlatformActive(true);
        isTriggered = false;
    }

    private void SetPlatformActive(bool state)
    {
        foreach (Renderer r in renderers) r.enabled = state;
        foreach (Collider c in colliders) c.enabled = state;
    }
}