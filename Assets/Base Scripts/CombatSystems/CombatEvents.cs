using System;
using System.Collections.Generic;

public enum CombatResult
{
    Victory,
    Defeat,
    Fled
}

public static class CombatEvents
{
    // Channels
    public static event Action<string> OnLogMessage;
    public static event Action<Character> OnStatsChanged;
    public static event Action<List<Character>> OnCombatStarted;
    public static event Action<bool> OnCombatStateChanged;
    public static event Action<bool> OnCombatEnded;
    public static event Action<Character> OnTurnChanged;
    public static event Action<Character, Character> OnAttackPerformed;
    public static event Action<Character> OnInventoryChanged;

    
    public static void ClearAllObjectListeners()
    {
        OnLogMessage = null;
        OnStatsChanged = null;
        OnCombatStarted = null;
        OnCombatStateChanged = null;
        OnCombatEnded = null;
        OnTurnChanged = null;
        OnAttackPerformed = null;
        OnInventoryChanged = null;
    }

    // Triggers
    public static void LogMessage(string message) => OnLogMessage?.Invoke(message);
    public static void StatsChanged(Character character) => OnStatsChanged?.Invoke(character);
    public static void CombatStarted(List<Character> turnOrder) => OnCombatStarted?.Invoke(turnOrder);
    public static void CombatStateChanged(bool isInCombat) => OnCombatStateChanged?.Invoke(isInCombat);
    public static void CombatEnded(bool result) => OnCombatEnded?.Invoke(result);   
    public static void TurnChanged(Character activeCharacter) => OnTurnChanged?.Invoke(activeCharacter);
    public static void AttackPerformed(Character attacker, Character target) => OnAttackPerformed?.Invoke(attacker, target);
    public static void InventoryChanged(Character owner) => OnInventoryChanged?.Invoke(owner);
}