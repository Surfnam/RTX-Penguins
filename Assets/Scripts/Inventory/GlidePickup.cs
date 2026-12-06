using UnityEngine;

public class GlidePickup : MonoBehaviour
{
    [Header("Purchase Settings")]
    public int coinCost = 10;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null || player.canGlide) return;

        // Replace this check with your team's Coin/Inventory script
        if (TrySpendCoins(other.gameObject, coinCost))
        {
            player.canGlide = true;
            AudioManager.PlaySfx("jump"); // Swap for a pickup/purchase SFX if you have one
            Debug.Log("Glide unlocked! Hold Jump in mid-air to glide.");
            Destroy(gameObject);
        }
        else
        {
            Debug.Log($"Not enough coins! Need {coinCost} coins to unlock Glide.");
        }
    }

    private bool TrySpendCoins(GameObject playerObj, int cost)
    {
        // TODO: Hook into your Inventory/CoinManager script here.
        // Example:
        // Inventory inv = playerObj.GetComponent<Inventory>();
        // if (inv != null && inv.coins >= cost) { inv.SpendCoins(cost); return true; }
        return false;
    }
}