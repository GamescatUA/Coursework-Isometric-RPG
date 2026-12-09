using System;
using System.Collections;
using System.Xml.Linq;
using Unity.VisualScripting;
using UnityEngine;
[System.Serializable]
public class Character
{
    public string Name { get; private set; }
    public int MaxHealth { get; private set; }
    public int CurrentHealth { get; private set; }
    public Item EquippedArmor { get; set; }
    public int ArmorClass
    {
        get
        {
            int ArmorClass = Item.ArmorClass;
            return 10 + ArmorClass + CombatMathSystem.GetModifier(Dexterity) + (IsDefending ? 2 : 0);
        }
    }
    public int Strength { get; private set; }
    public int Dexterity { get; private set; }
    public int Constitution { get; private set; }
    public int Intelligence { get; private set; }
    public int Wisdom { get; private set; }
    public int Charisma { get; private set; }
    public int Gold { get; private set; }
    public int Experience { get; private set; }
    public weapon EquippedWeapon { get; private set; }
    public weapon MainHandWeapon { get; private set; }
    public weapon OffHandWeapon { get; private set; }
    public bool IsPlayerControlled { get; set; }
    public bool AttackTarget { get; set; }
    public int Initiative { get; set; }
    public int MaxMovement { get; set; } = 6;
    public int CurrentMovement { get; set; }
    public bool HasAction { get; set; }
    public bool HasBonusAction { get; set; }
    public bool IsDefending { get; set; }
    public InventorySystem Inventory { get; private set; } = new InventorySystem();


    public Character() { }

    public Character(CharacterTemplate template)
    {
        Name = template.Name;
        MaxHealth = template.MaxHealth;
        CurrentHealth = template.MaxHealth;
        Strength = template.Strength;
        Dexterity = template.Dexterity;
        Constitution = template.Constitution;
        Intelligence = template.Intelligence;
        Wisdom = template.Wisdom;
        Charisma = template.Charisma;
        Gold = template.StartingGold;
        Experience = 0;

        //mellee weapon check
        if (!string.IsNullOrEmpty(template.StartingWeaponId))
        {
            EquipWeapon(ItemDatabase.GetWeapon(template.StartingWeaponId));
        }
    }
    public bool IsDead => CurrentHealth <= 0;

    

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || IsDead) return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || IsDead) return;

        CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + amount);
    }

    public void EquipWeapon(weapon weapon)
    {
        EquippedWeapon = weapon;
    }
    public void EquipMainHand(weapon newWeapon)
    {
        MainHandWeapon = newWeapon;
    }

    public void EquipOffHand(weapon newWeapon)
    {
        OffHandWeapon = newWeapon;
    }

    public void UnequipAllWeapons()
    {
        MainHandWeapon = null;
        OffHandWeapon = null;
    }
    public void ResetTurnResources()
    {
        CurrentMovement = MaxMovement;
        HasAction = true;
        HasBonusAction = true;
        IsDefending = false;
    }
    public bool HasAnyResourcesLeft()
    {
        return HasAction || HasBonusAction || CurrentMovement > 0;
    }
};