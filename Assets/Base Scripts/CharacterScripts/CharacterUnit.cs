using System.Collections;
using UnityEngine;

public class CharacterUnit : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;

    public Character Data { get; private set; }
    public Vector2Int GridPosition { get; private set; }

    private GridManager gridManager;
    private Coroutine moveCoroutine;

    public void Initialize(Character characterData, Vector2Int startGridPos, GridManager grid)
    {
        Data = characterData;
        gridManager = grid;
        GridPosition = startGridPos;

        transform.position = gridManager.GridToWorld(startGridPos);
        gridManager.SetCellOccupant(startGridPos, this);
    }

    public void MoveTo(Vector2Int targetGridPos)
    { 
        gridManager.SetCellOccupant(GridPosition, null);
        GridPosition = targetGridPos;
        gridManager.SetCellOccupant(targetGridPos, this);

        Vector3 targetWorldPos = gridManager.GridToWorld(targetGridPos);

        if (moveCoroutine != null) StopCoroutine(moveCoroutine);
        moveCoroutine = StartCoroutine(SmoothMoveRoutine(targetWorldPos));
    }

    private IEnumerator SmoothMoveRoutine(Vector3 targetPosition)
    {
        //rotation
        Vector3 direction = (targetPosition - transform.position).normalized;
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }

        while (Vector3.Distance(transform.position, targetPosition) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            yield return null;
        }

        transform.position = targetPosition;
    }
}