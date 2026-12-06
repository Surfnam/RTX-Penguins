using UnityEngine;
using System.Collections.Generic;

public static class GameProgression {
    // story stage identifier 0 - tutorial, 12 - victory
    public static int storyStage = 0;

    // persist unlocks across scenes
    public static bool hasUnlockedDash = false;
    public static bool hasUnlockedDoubleJump = false;
    public static bool hasUnlockedGlide = false;

    // persist inventory across scenes
    public static int savedCoins = 0;
    public static InventorySlot[] savedSlots = new InventorySlot[5];
    public static bool hasSavedInventory = false;
    public static bool hasShownStartMenu = false;
    public static int playerMaxHearts = 3;

    public static void Reset()
    {
        storyStage = 0;
        hasUnlockedDash = false;
        hasUnlockedDoubleJump = false;
        hasUnlockedGlide = false;
        savedCoins = 0;
        savedSlots = new InventorySlot[Inventory.SlotCount];
        hasSavedInventory = false;
        hasShownStartMenu = false;
    }

    public static void SaveInventory(Inventory inv)
    {
        if (inv == null) return;

        savedCoins = inv.coins;
        for (int i = 0; i < Inventory.SlotCount; i++)
        {
            InventorySlot slot = inv.GetSlot(i);
            if (slot == null)
            {
                savedSlots[i] = null;
            }
            else
            {
                savedSlots[i] = new InventorySlot
                {
                    itemName = slot.itemName,
                    icon = slot.icon,
                    isConsumable = slot.isConsumable,
                    consumable = slot.consumable,
                    count = slot.count,
                    durability = slot.durability,
                    maxDurability = slot.maxDurability
                };
            }
        }
        hasSavedInventory = true;
    }

    public static void LoadInventory(Inventory inv)
    {
        if (inv == null || !hasSavedInventory) return;

        inv.coins = savedCoins;
        for (int i = 0; i < Inventory.SlotCount; i++)
        {
            InventorySlot slot = savedSlots[i];
            if (slot == null)
            {
                inv.SetSlot(i, null);
            }
            else
            {
                inv.SetSlot(i, new InventorySlot
                {
                    itemName = slot.itemName,
                    icon = slot.icon,
                    isConsumable = slot.isConsumable,
                    consumable = slot.consumable,
                    count = slot.count,
                    durability = slot.durability,
                    maxDurability = slot.maxDurability
                });
            }
        }
        inv.RefreshUI();
    }
}
