using System.Collections.Generic;

[System.Serializable]
public class CharacterTemplate
{
    public string Name { get; set; }
    public int MaxHealth { get; set; }
    public int ArmorClass { get; set; }
    public int Strength { get; set; }
    public int Dexterity { get; set; }
    public int Constitution { get; set; }
    public int Intelligence { get; set; }
    public int Wisdom { get; set; }
    public int Charisma { get; set; }
    public int StartingGold { get; set; }
    public int Experience { get; set; }
    public string StartingWeaponId { get; set; }
    public bool Mellee { get; set; }
    public string EquippedArmor { get; set; }
    public List<string> StartingItems { get; set; } = new List<string>();
}
