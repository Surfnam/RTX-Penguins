using UnityEngine;

public class LevelSpawnPoint : MonoBehaviour
{
    private void Start()
    {
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player == null) return;

        CharacterController controller = player.GetComponent<CharacterController>();

        // Disable CharacterController before teleporting so Unity doesn't block the move
        if (controller != null) controller.enabled = false;

        player.transform.position = transform.position;
        player.transform.rotation = transform.rotation;

        if (controller != null) controller.enabled = true;

        // Update both startPoint and currentCheckpoint so respawning after death uses this spot too
        player.startPoint = transform.position;
        player.SetCheckpoint(transform.position);
    }

    // Draws a visible marker in the Scene view so you can easily drag the spawn point around
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
        Gizmos.DrawRay(transform.position, transform.forward * 1.5f);
    }
}