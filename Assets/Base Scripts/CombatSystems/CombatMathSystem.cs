using UnityEngine;

public static class CombatMathSystem
{
    public static int PerformAttack(Character attacker, Character target)
    {
        int rawRoll = DiceRollingsystem.RollDice(DiceType.D20, 1);

        if (rawRoll == 1)
        {
            CombatEvents.LogMessage($"{attacker.Name} критично промахується по {target.Name}!");
            return 0;
        }

        weapon weapon = attacker.EquippedWeapon;
        bool isMelee = weapon == null || weapon.IsMelee;
        int statValue = isMelee ? attacker.Strength : attacker.Dexterity;
        int attackModifier = GetModifier(statValue);
        int totalAttackRoll = rawRoll + attackModifier;

        if (rawRoll == 20 || totalAttackRoll >= target.ArmorClass)
        {
            int baseDamage = (weapon != null) ? weapon.RollDamage() : 1;
            int totalDamage = baseDamage + attackModifier;

            if (rawRoll == 20)
            {
                totalDamage *= 2;
                CombatEvents.LogMessage($"КРИТИЧНЕ ВЛУЧАННЯ! {attacker.Name} кидає {totalAttackRoll} проти КБ {target.ArmorClass}.");
            }
            else
            {
                CombatEvents.LogMessage($"{attacker.Name} влучає ({totalAttackRoll} проти КБ {target.ArmorClass}).");
            }

            return Mathf.Max(0, totalDamage);
        }

        CombatEvents.LogMessage($"{attacker.Name} промахується ({totalAttackRoll} проти КБ {target.ArmorClass}).");
        return 0;
    }

    public static int GetModifier(int statScore)
    {
        return Mathf.FloorToInt((statScore - 10) / 2f);
    }
}