using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CombatManager : MonoBehaviour
{
    public List<Character> TurnOrder { get; private set; } = new List<Character>();
    public Character ActiveCharacter { get; private set; }
    public bool IsPlayerTurn { get; private set; }

    private int currentTurnIndex = -1;
    private bool isCombatActive = false;

    public void StartCombat(List<Character> participants)
    {
        currentTurnIndex = -1;
        isCombatActive = true;

        foreach (Character character in participants)
        {
            character.Initiative = DiceRollingsystem.RollDice(DiceType.D20, 1) + CombatMathSystem.GetModifier(character.Dexterity);
        }

        TurnOrder.Clear();
        TurnOrder.AddRange(participants.OrderByDescending(c => c.Initiative));

        CombatEvents.LogMessage("=== Бій розпочато! ===");
        CombatEvents.CombatStarted(TurnOrder);
        NextTurn();
    }

    public void NextTurn()
    {
        if (!isCombatActive || TurnOrder.Count == 0) return;

        int checkedCount = 0;
        do
        {
            currentTurnIndex = (currentTurnIndex + 1) % TurnOrder.Count;
            ActiveCharacter = TurnOrder[currentTurnIndex];
            checkedCount++;

            if (checkedCount > TurnOrder.Count) return;
        }
        while (ActiveCharacter.CurrentHealth <= 0);

        ActiveCharacter.ResetTurnResources();
        CombatEvents.TurnChanged(ActiveCharacter);

        if (ActiveCharacter.IsPlayerControlled)
        {
            IsPlayerTurn = true;
            CombatEvents.LogMessage($"--> Хід гравця: {ActiveCharacter.Name} (HP: {ActiveCharacter.CurrentHealth}/{ActiveCharacter.MaxHealth} | Рух: {ActiveCharacter.CurrentMovement})");
        }
        else
        {
            IsPlayerTurn = false;
            StartCoroutine(EnemyTurnRoutine(ActiveCharacter));
        }
    }

    // Action list

    //Atack
    public void PlayerAttack(Character target)
    {
        if (!CanAct() || !ActiveCharacter.HasAction)
        {
            CombatEvents.LogMessage("Немає доступної основної дії для атаки!");
            return;
        }
        if (target == null || target.CurrentHealth <= 0) return;

        ActiveCharacter.HasAction = false;
        ExecuteAttack(ActiveCharacter, target);
        CombatEvents.StatsChanged(target);
        if (!CheckCombatEnd())
        {
            CheckAutoEndTurn();
        }
    }
    //def
    public void PlayerDefend()
    {
        if (!CanAct() || !ActiveCharacter.HasAction)
        {
            CombatEvents.LogMessage("Немає доступної основної дії для захисту!");
            return;
        }

        ActiveCharacter.HasAction = false;
        ActiveCharacter.IsDefending = true;
        CombatEvents.LogMessage($"{ActiveCharacter.Name} стає в захисну стійку (+2 до КБ до наступного ходу).");

        CheckAutoEndTurn();
    }

    // RUN FORREST RUN
    public void PlayerFlee()
    {
        if (!CanAct() || !ActiveCharacter.HasAction)
        {
            CombatEvents.LogMessage("Немає доступної основної дії для втечі!");
            return;
        }

        ActiveCharacter.HasAction = false;
        int fleeRoll = DiceRollingsystem.RollDice(DiceType.D20, 1) + CombatMathSystem.GetModifier(ActiveCharacter.Dexterity);

        if (fleeRoll >= 12)
        {
            isCombatActive = false;
            IsPlayerTurn = false;
            CombatEvents.LogMessage($"{ActiveCharacter.Name} успішно тікає з бою (кидок {fleeRoll})!");
            CombatEvents.CombatEnded(false);
        }
        else
        {
            CombatEvents.LogMessage($"{ActiveCharacter.Name} не зміг вткти (кидок {fleeRoll})!");
            CheckAutoEndTurn();
        }
    }

    // potikn
    public void PlayerUsePotion(Item potion)
    {
        if (!CanAct() || !ActiveCharacter.HasBonusAction)
        {
            CombatEvents.LogMessage("Немає бонусної дії для зілля!");
            return;
        }
        if (potion == null) return;

        int healAmount = ActiveCharacter.Inventory.UseItem(potion, ActiveCharacter);
        if (healAmount <= 0) return;

        ActiveCharacter.HasBonusAction = false;

        CombatEvents.StatsChanged(ActiveCharacter);
        CombatEvents.InventoryChanged(ActiveCharacter);
        CombatEvents.LogMessage($"{ActiveCharacter.Name} випиває {potion.Name} і відновлює {healAmount} HP.");

        CheckAutoEndTurn();
    }

    // movement
    public bool TrySpendMovement(int tilesCost)
    {
        if (!CanAct() || ActiveCharacter.CurrentMovement < tilesCost) return false;

        ActiveCharacter.CurrentMovement -= tilesCost;
        CombatEvents.LogMessage($"{ActiveCharacter.Name} переміщується (залишилось руху: {ActiveCharacter.CurrentMovement}/{ActiveCharacter.MaxMovement}).");
        return true;
    }

    public void EndPlayerTurn()
    {
        if (!CanAct()) return;

        IsPlayerTurn = false;
        CombatEvents.LogMessage($"{ActiveCharacter.Name} завершує свій хід.");
        NextTurn();
    }

    // Checks + ai 

    private bool CanAct()
    {
        return isCombatActive && IsPlayerTurn && ActiveCharacter != null;
    }

    private void CheckAutoEndTurn()
    {
        if (!ActiveCharacter.HasAnyResourcesLeft())
        {
            EndPlayerTurn();
        }
    }

    private IEnumerator EnemyTurnRoutine(Character enemy)
    {
        CombatEvents.LogMessage($"--> Хід ворога: {enemy.Name}...");
        yield return new WaitForSeconds(1.5f);

        var alivePlayers = TurnOrder.Where(c => c.IsPlayerControlled && c.CurrentHealth > 0).ToList();
        if (alivePlayers.Count > 0 && enemy.HasAction)
        {
            enemy.HasAction = false;
            Character target = alivePlayers[Random.Range(0, alivePlayers.Count)];
            ExecuteAttack(enemy, target);
            CombatEvents.StatsChanged(target);
        }

        if (!CheckCombatEnd())
        {
            NextTurn();
        }
    }

    private void ExecuteAttack(Character attacker, Character target)
    {
        int damage = CombatMathSystem.PerformAttack(attacker, target);
        if (damage > 0)
        {
            target.TakeDamage(damage);
            CombatEvents.LogMessage($"{attacker.Name} влучає по {target.Name} і завдає {damage} шкоди (HP: {target.CurrentHealth}/{target.MaxHealth}).");
        }
        else
        {
            CombatEvents.LogMessage($"{attacker.Name} промахується по {target.Name}!");
        }

        CombatEvents.AttackPerformed(attacker, target);
    }

    private bool CheckCombatEnd()
    {
        bool anyEnemyAlive = TurnOrder.Any(c => !c.IsPlayerControlled && c.CurrentHealth > 0);
        bool anyPlayerAlive = TurnOrder.Any(c => c.IsPlayerControlled && c.CurrentHealth > 0);

        if (!anyEnemyAlive)
        {
            isCombatActive = false;
            IsPlayerTurn = false;
            CombatEvents.LogMessage("=== Перемога! Усі вороги переможені. ===");
            CombatEvents.CombatEnded(true);
            return true;
        }

        if (!anyPlayerAlive)
        {
            isCombatActive = false;
            IsPlayerTurn = false;
            CombatEvents.LogMessage("=== Поразка! Загін гравця впав у бою. ===");
            CombatEvents.CombatEnded(false);
            return true;
        }
        return false;
    }
}