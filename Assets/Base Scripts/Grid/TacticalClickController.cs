using System.Collections.Generic;
using UnityEngine;

public class TacticalClickController : MonoBehaviour
{
    [SerializeField] private CombatManager combatManager;
    [SerializeField] private GridManager gridManager;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask unitLayer;

    private Dictionary<Character, CharacterUnit> unitLookup = new Dictionary<Character, CharacterUnit>();

    public void RegisterUnit(CharacterUnit unit)
    {
        if (unit != null && unit.Data != null)
            unitLookup[unit.Data] = unit;
    }
    public bool TryGetUnit(Character character, out CharacterUnit unit)
    {
        return unitLookup.TryGetValue(character, out unit);
    }

    private void Update()
    {
        if (!combatManager.IsPlayerTurn || combatManager.ActiveCharacter == null) return;

        if (Input.GetMouseButtonDown(0))
        {
            HandleLeftClick();
        }
    }

    private void HandleLeftClick()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit unitHit, 100f, unitLayer))
        {
            CharacterUnit clickedUnit = unitHit.collider.GetComponentInParent<CharacterUnit>();
            if (clickedUnit != null && !clickedUnit.Data.IsPlayerControlled && clickedUnit.Data.CurrentHealth > 0)
            {
                TryAttackTarget(clickedUnit);
                return;
            }
        }

        if (Physics.Raycast(ray, out RaycastHit groundHit, 100f, groundLayer))
        {
            Vector2Int targetCell = gridManager.WorldToGrid(groundHit.point);
            TryMoveActiveCharacter(targetCell);
        }
    }

    private void TryMoveActiveCharacter(Vector2Int targetCell)
    {
        if (!unitLookup.TryGetValue(combatManager.ActiveCharacter, out CharacterUnit activeUnit)) return;
        if (!gridManager.IsCellWalkable(targetCell)) return;

        int distance = gridManager.GetDistance(activeUnit.GridPosition, targetCell);
        if (distance <= 0) return;

        if (combatManager.TrySpendMovement(distance))
        {
            activeUnit.MoveTo(targetCell);
        }
    }

    private void TryAttackTarget(CharacterUnit targetUnit)
    {
        if (!unitLookup.TryGetValue(combatManager.ActiveCharacter, out CharacterUnit activeUnit)) return;

        int distance = gridManager.GetDistance(activeUnit.GridPosition, targetUnit.GridPosition);
        int attackRange = (activeUnit.Data.EquippedWeapon != null && !activeUnit.Data.EquippedWeapon.IsMelee) ? 6 : 1;

        if (distance > attackRange)
        {
            CombatEvents.LogMessage($"Ціль занадто далеко! Дистанція: {distance}, дальність зброї: {attackRange}.");
            return;
        }

        Vector3 lookDir = (targetUnit.transform.position - activeUnit.transform.position).normalized;
        if (lookDir != Vector3.zero) activeUnit.transform.rotation = Quaternion.LookRotation(lookDir);

        combatManager.PlayerAttack(targetUnit.Data);
    }
}