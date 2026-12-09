using System.Collections.Generic;
using UnityEngine;
public class InventorySystem
{
    private List<Item> items = new List<Item>();
    public IReadOnlyList<Item> Items => items; // Знадобиться для відображення в UI

    public void AddItem(string itemID)
    {
        var item = ItemDatabase.GetItem(itemID);
        if (item != null) items.Add(item);
    }

    public int UseItem(Item item, Character owner)
    {
        if (item == null || owner == null || !items.Contains(item)) return 0;

        if (item.Type == ItemType.Consumable)
        {
            int effectValue = item.UseRollEffect();
            owner.Heal(effectValue);
            items.Remove(item);
            return effectValue;
        }

        return 0;
    }
    public void EquipItem(Item item, Character owner)
    {
        if (item == null || owner == null) return;

        if (item is weapon selectedWeapon)
        {
            if (selectedWeapon.TwoHanded)
            {
                owner.UnequipAllWeapons();
                owner.EquipMainHand(selectedWeapon);
                return;
            }
            if (owner.MainHandWeapon == null || owner.MainHandWeapon.TwoHanded)
            {
                owner.UnequipAllWeapons();
                owner.EquipMainHand(selectedWeapon);
            }
            else if (owner.OffHandWeapon == null)
            {
                owner.EquipOffHand(selectedWeapon);
            }
            else
            {
                owner.EquipMainHand(selectedWeapon);
            }
        }
    }
};

