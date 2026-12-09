using UnityEngine;
using System.Collections.Generic;

public class weapon : Item
{
    public DiceType DiceType { get; set; }
    public int DiceAmount { get; set; }
    public int BonusModifier { get; set; }
    public bool IsMelee { get; set; }
    public bool TwoHanded { get; set; }
    public weapon() { } //yaml

    public int RollDamage()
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
};