using UnityEngine;

public class DiceRollingTest : MonoBehaviour
{
    [SerializeField] private DiceType diceType = DiceType.D20;
    [SerializeField] private int diceAmount = 1;

    private void Start()
    {
        int result = DiceRollingsystem.RollDice(diceType, diceAmount);
        Debug.Log($"{diceAmount}d{(int)diceType} rolled: {result}");
    }
}