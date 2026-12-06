using UnityEngine;

public class QuestMarker : MonoBehaviour
{
    [Header("Bobbing Animation")]
    public float bobSpeed = 3f;
    public float bobHeight = 0.15f;
    public float rotateSpeed = 90f;

    [Header("Target Visual")]
    public GameObject markerVisual;

    private Vector3 startLocalPos;

    private void Start()
    {
        if (markerVisual == null)
        {
            markerVisual = gameObject;
        }
        startLocalPos = markerVisual.transform.localPosition;
    }

    private void Update()
    {
        int stage = GameProgression.storyStage;
        bool shouldShow = (stage == 0 || stage == 2 || stage == 4 || stage == 6);

        if (markerVisual.activeSelf != shouldShow)
        {
            markerVisual.SetActive(shouldShow);
        }

        if (shouldShow)
        {
            float newY = startLocalPos.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
            markerVisual.transform.localPosition = new Vector3(startLocalPos.x, newY, startLocalPos.z);
            markerVisual.transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
        }
    }
}