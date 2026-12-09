using UnityEngine;

public class CellHighlightCursor : MonoBehaviour
{
    [SerializeField] private GridManager gridManager;
    [SerializeField] private CombatManager combatManager;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Color validMoveColor = new Color(0.2f, 0.9f, 0.3f, 0.45f);
    [SerializeField] private Color invalidMoveColor = new Color(0.9f, 0.2f, 0.2f, 0.45f);

    private Renderer cursorRenderer;
    private TacticalClickController clickController;

    private void Awake()
    {
        cursorRenderer = GetComponent<Renderer>();
        clickController = FindAnyObjectByType<TacticalClickController>();
    }

    private void Update()
    {
        if (combatManager == null || !combatManager.IsPlayerTurn || combatManager.ActiveCharacter == null)
        {
            cursorRenderer.enabled = false;
            return;
        }

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f, groundLayer))
        {
            Vector2Int gridPos = gridManager.WorldToGrid(hit.point);

            if (!gridManager.IsWithinBounds(gridPos))
            {
                cursorRenderer.enabled = false;
                return;
            }

            cursorRenderer.enabled = true;
            transform.position = gridManager.GridToWorld(gridPos, 0.02f);

            bool isWalkable = gridManager.IsCellWalkable(gridPos);
            bool hasEnoughMovement = false;

            if (clickController != null && clickController.TryGetUnit(combatManager.ActiveCharacter, out CharacterUnit activeUnit))
            {
                int distance = gridManager.GetDistance(activeUnit.GridPosition, gridPos);
                hasEnoughMovement = distance > 0 && distance <= combatManager.ActiveCharacter.CurrentMovement;
            }

            cursorRenderer.material.color = (isWalkable && hasEnoughMovement) ? validMoveColor : invalidMoveColor;
        }
        else
        {
            cursorRenderer.enabled = false;
        }
    }
}