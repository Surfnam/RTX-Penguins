using UnityEngine;

public class Snowball : MonoBehaviour
{
    public float lifetime = 3f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void OnCollisionEnter(Collision collision)
    {
        // Don't immediately pop on the player who threw it
        if (collision.gameObject.CompareTag("Player")) return;
        Destroy(gameObject);
    }
}