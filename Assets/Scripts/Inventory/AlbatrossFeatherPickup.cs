using System.Collections;
using TMPro;
using UnityEngine;

public class AlbatrossFeatherPickup : MonoBehaviour
{
    [Header("Settings")]
    public float interactDistance = 3.5f;
    public KeyCode buyKey = KeyCode.E;

    [Header("Messages")]
    [TextArea]
    public string promptMessage = "Albatross Feather (10 Coins)\nLets you glide by holding [Space] in mid-air\nPress [E] to Buy";
    public string unlockedMessage = "Glide Unlocked! Hold [Space] in mid-air to glide.";

    [Header("UI Reference")]
    public TMP_Text promptText;

    private PlayerController player;
    private bool isPurchased = false;

    private void Start()
    {
        player = FindFirstObjectByType<PlayerController>();

        if (promptText != null)
        {
            promptText.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (isPurchased || player == null) return;

        float dist = Vector3.Distance(transform.position, player.transform.position);

        if (dist <= interactDistance)
        {
            if (promptText != null)
            {
                if (!promptText.gameObject.activeSelf) promptText.gameObject.SetActive(true);
                promptText.text = promptMessage;
            }

            if (Input.GetKeyDown(buyKey))
            {
                BuyFeather();
            }
        }
        else
        {
            if (promptText != null && promptText.gameObject.activeSelf)
            {
                promptText.gameObject.SetActive(false);
            }
        }
    }

    private void BuyFeather()
    {
        isPurchased = true;
        player.canGlide = true;
        AudioManager.PlaySfx("jump");
        StartCoroutine(FinishPickupRoutine());
    }

    private IEnumerator FinishPickupRoutine()
    {
        foreach (Renderer r in GetComponentsInChildren<Renderer>()) r.enabled = false;
        foreach (Collider c in GetComponentsInChildren<Collider>()) c.enabled = false;

        if (promptText != null)
        {
            promptText.gameObject.SetActive(true);
            promptText.text = unlockedMessage;
            yield return new WaitForSeconds(3f);
            promptText.gameObject.SetActive(false);
        }

        Destroy(gameObject);
    }
}