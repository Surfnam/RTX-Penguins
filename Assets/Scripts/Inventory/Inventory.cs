using System;
using System.Collections;
using UnityEngine;

public enum ConsumableType { JumpBoost, HealthPotion, Invisibility, Snowball }
public class InventorySlot
{
    public string itemName;
    public Sprite icon;
    public bool isConsumable;
    public ConsumableType consumable;
    public int count = 1;
    public int durability;
    public int maxDurability;
}

// Lives on the player, so everything here is kept through death and respawn.
[RequireComponent(typeof(JumpBoost))]
[RequireComponent(typeof(Invisibility))]
public class Inventory : MonoBehaviour
{
    public const int SlotCount = 5;

    public int coins;
    public float coinLossOnDeath = 0.25f;
    public KeyCode useKey = KeyCode.Q;
    public KeyCode pickupKey = KeyCode.E;
    public float pickupRange = 1.5f;
    public GameObject snowballPrefab;
    public event Action OnChanged;

    public int SelectedSlot { get; private set; }

    private readonly InventorySlot[] slots = new InventorySlot[SlotCount];
    private PenguinMenuController menu;

    private void Start()
    {
        menu = FindFirstObjectByType<PenguinMenuController>();
        GameProgression.LoadInventory(this);
    }

    private void OnEnable()
    {
        GetComponent<PlayerController>().OnPlayerDeath += LoseCoins;
    }

    private void OnDisable()
    {
        GetComponent<PlayerController>().OnPlayerDeath -= LoseCoins;
    }

    private void Update()
    {
        if (menu != null && !menu.IsGameplayActive)
        {
            return;
        }

        for (int i = 0; i < SlotCount; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                SelectSlot(i);
            }
        }

        if (Input.GetKeyDown(useKey))
        {
            UseSelectedSlot();
        }

        if (Input.GetKeyDown(pickupKey))
        {
            CollectNearbyPickup();
        }
    }

    public InventorySlot GetSlot(int index)
    {
        return slots[index];
    }

    public void SelectSlot(int index)
    {
        SelectedSlot = index;
        OnChanged?.Invoke();
    }

    // Checked live because respawn teleports skip OnTriggerExit, tracked lists go stale.
    public Pickup FindNearbyPickup()
    {
        foreach (Collider hit in Physics.OverlapSphere(transform.position, pickupRange, ~0, QueryTriggerInteraction.Collide))
        {
            Pickup pickup = hit.GetComponent<Pickup>();
            if (pickup != null && pickup.kind != PickupKind.Coin)
            {
                return pickup;
            }
        }
        return null;
    }

    public void CollectNearbyPickup()
    {
        Pickup pickup = FindNearbyPickup();
        if (pickup != null)
        {
            pickup.Collect(this);
        }
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        OnChanged?.Invoke();
    }

    public void LoseCoins()
    {
        int loss = Mathf.FloorToInt(coins * coinLossOnDeath);
        
        // force at least 1 coin lost if they have coins but calculation was 0
        if (loss == 0 && coins > 0)
        {
            loss = 1;
        }
        
        coins -= loss;
        
        // prevent negatives
        if (coins < 0)
        {
            coins = 0;
        }
        
        OnChanged?.Invoke();
    }

    public bool HasRoomFor(InventorySlot incoming)
    {
        return FindSlotFor(incoming) >= 0;
    }

    // Returns false when the slots are full, so the pickup stays in the world.
    public bool TryAdd(InventorySlot incoming)
    {
        int index = FindSlotFor(incoming);
        if (index < 0)
        {
            return false;
        }

        AddToSlot(index, incoming);
        OnChanged?.Invoke();
        return true;
    }

    public bool TryPurchase(InventorySlot incoming, int price)
    {
        if (incoming == null || !incoming.isConsumable || incoming.count <= 0 || price < 0 || coins < price)
        {
            return false;
        }

        int index = FindSlotFor(incoming);
        if (index < 0)
        {
            return false;
        }

        coins -= price;
        AddToSlot(index, incoming);
        OnChanged?.Invoke();
        return true;
    }

    private void AddToSlot(int index, InventorySlot incoming)
    {
        if (slots[index] == null)
        {
            slots[index] = incoming;
        }
        else
        {
            slots[index].count += incoming.count;
        }

        if (menu != null && incoming.isConsumable)
        {
            switch(incoming.consumable)
            {
                case ConsumableType.JumpBoost:
                    menu.NotifyJumpPotionPickup();
                    break;
                case ConsumableType.HealthPotion:
                    menu.NotifyHealthPotionPickup();
                    break;
                case ConsumableType.Invisibility:
                    menu.NotifyInvisPotionPickup();
                    break;
            }
        }
    }

    // Consumables of the same type stack, items always take their own slot.
    private int FindSlotFor(InventorySlot incoming)
    {
        int firstEmpty = -1;
        for (int i = 0; i < SlotCount; i++)
        {
            InventorySlot slot = slots[i];
            if (slot == null)
            {
                if (firstEmpty < 0) firstEmpty = i;
            }
            else if (incoming.isConsumable && slot.isConsumable && slot.consumable == incoming.consumable)
            {
                return i;
            }
        }
        return firstEmpty;
    }

    public bool UseSelectedSlot()
    {
        InventorySlot slot = slots[SelectedSlot];
        if (slot == null)
        {
            return false;
        }

        if (slot.isConsumable)
        {
            if (!ApplyConsumable(slot.consumable))
            {
                return false;
            }
            AudioManager.PlaySfx("potion");
            slot.count--;
        }
        else
        {
            // shortcut: items only lose durability for now, add effects here once items are designed
            slot.durability--;
        }

        if (slot.count <= 0 || (!slot.isConsumable && slot.durability <= 0))
        {
            slots[SelectedSlot] = null;
        }
        OnChanged?.Invoke();
        return true;
    }

    public void SetSlot(int index, InventorySlot slot)
    {
        if (index < 0 || index >= SlotCount) return;
        slots[index] = slot;
    }

    public void RefreshUI()
    {
        OnChanged?.Invoke();
    }

    private bool ApplyConsumable(ConsumableType type)
    {
        switch (type)
        {
            case ConsumableType.JumpBoost:
                GetComponent<JumpBoost>().Activate();
                return true;
            case ConsumableType.HealthPotion:
                PlayerController player = GetComponent<PlayerController>();
                if (player?.Heal(1) == true)
                {
                    menu?.ShowPickupMessage("RESTORED 1 HEART!");
                    return true;
                } else
                {
                    menu?.ShowPickupMessage("ALREADY AT FULL HEALTH!");
                    return false;
                }
            case ConsumableType.Invisibility:
                GetComponent<Invisibility>().Activate();
                return true;
            case ConsumableType.Snowball:
                if (snowballPrefab == null) return false;

                Vector3 spawnPos = transform.position + transform.forward * 1.0f + Vector3.up * 0.8f;
                Vector3 throwDir = transform.forward;

                float bestScore = 0.5f;
                Transform bestTarget = null;
                foreach (Collider hit in Physics.OverlapSphere(transform.position, 15f))
                {
                    if (hit.GetComponent<EnemyNPC>() != null || hit.GetComponent<Turret>() != null)
                    {
                        Vector3 toTarget = (hit.bounds.center - spawnPos).normalized;
                        float alignment = Vector3.Dot(transform.forward, toTarget);
                        if (alignment > bestScore)
                        {
                            bestScore = alignment;
                            bestTarget = hit.transform;
                            throwDir = toTarget;
                        }
                    }
                }

                GameObject proj = Instantiate(snowballPrefab, spawnPos, Quaternion.LookRotation(throwDir));
                proj.GetComponent<Rigidbody>().linearVelocity = throwDir * 20f + Vector3.up * 2.5f;
                return true;
        }
        return false;
    }
}