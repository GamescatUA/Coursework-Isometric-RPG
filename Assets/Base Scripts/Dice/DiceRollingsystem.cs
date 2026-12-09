using System;
using UnityEngine;

public class DiceRollingsystem
{ 
public static int RollDice(DiceType dicetype, int diceAmount)
    {
        int total = 0;
        int MaxDiceSides = (int)dicetype;
        for (int i = 0; i < diceAmount; i++)
        {
            total += UnityEngine.Random.Range(1, MaxDiceSides + 1);
        }
        return total;
    }
}



