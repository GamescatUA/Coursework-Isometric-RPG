using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class Item
{
    //base
    public string id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    //stats
    public DiceType DiceType { get; set; }
    public int DiceAmount { get; set; }
    public int BonusModifier { get; set; }
    public ItemType Type { get; set; }

    //Trade
    public static int ArmorClass { get; set; }
    public int BuyPrice { get; set; }
    public int SellPrice { get; set; }

    public Item(){} //yaml

    public int UseRollEffect()
    {
        int RollResult = 0;
        if (DiceAmount <= 0)
        {
            return RollResult + BonusModifier;
        }
        else
        {
            int roll = DiceRollingsystem.RollDice(DiceType, DiceAmount);
            return RollResult + roll + BonusModifier;
        }

    }

    public int RollResult
    {
        get
        {
            int rollResult = UseRollEffect();
            return rollResult;
        }
    }
}