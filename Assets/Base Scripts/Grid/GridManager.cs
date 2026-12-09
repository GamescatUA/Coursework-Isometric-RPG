using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Header("Налаштування арени (для стандартного Plane 10x10)")]
    [SerializeField] private int minBound = -5;
    [SerializeField] private int maxBound = 4;
    [SerializeField] private float cellSize = 1f;

    private Dictionary<Vector2Int, CharacterUnit> occupiedCells = new Dictionary<Vector2Int, CharacterUnit>();

    public Vector2Int WorldToGrid(Vector3 worldPosition)
    {
        int x = Mathf.RoundToInt(worldPosition.x / cellSize);
        int z = Mathf.RoundToInt(worldPosition.z / cellSize);
        return new Vector2Int(x, z);
    }

    public Vector3 GridToWorld(Vector2Int gridPos, float yOffset = 0f)
    {
        return new Vector3(gridPos.x * cellSize, yOffset, gridPos.y * cellSize);
    }

    public bool IsWithinBounds(Vector2Int gridPos)
    {
        return gridPos.x >= minBound && gridPos.x <= maxBound &&
               gridPos.y >= minBound && gridPos.y <= maxBound;
    }

    public bool IsCellWalkable(Vector2Int gridPos)
    {
        if (!IsWithinBounds(gridPos)) return false;
        return !occupiedCells.ContainsKey(gridPos);
    }

    public void SetCellOccupant(Vector2Int gridPos, CharacterUnit unit)
    {
        if (unit == null)
            occupiedCells.Remove(gridPos);
        else
            occupiedCells[gridPos] = unit;
    }

    public int GetDistance(Vector2Int a, Vector2Int b)
    {
        return Mathf.Max(Mathf.Abs(a.x - b.x), Mathf.Abs(a.y - b.y));
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0f, 1f, 0f, 0.35f);
        for (int x = minBound; x <= maxBound; x++)
        {
            for (int z = minBound; z <= maxBound; z++)
            {
                Vector3 center = GridToWorld(new Vector2Int(x, z), 0.02f);
                Gizmos.DrawWireCube(center, new Vector3(cellSize, 0.01f, cellSize));
            }
        }
    }
}