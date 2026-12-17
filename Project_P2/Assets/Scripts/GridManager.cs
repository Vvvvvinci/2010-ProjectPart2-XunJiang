using UnityEngine;
using UnityEngine.Tilemaps;

public class GridManager : MonoBehaviour
{
    [SerializeField] private Grid _grid;
    [SerializeField] private Tilemap _ground;
    [SerializeField] private Tilemap _obstacles;

    private PathNode[,] _nodes;
    private BoundsInt _bounds;

    public int Width
    {
        get { return _nodes.GetLength(0); }
    }

    public int Height
    {
        get { return _nodes.GetLength(1); }
    }

    private void Awake()
    {
        InitializeGrid();
    }

    public void InitializeGrid()
    {
        _bounds = _ground.cellBounds;

        _nodes = new PathNode[_bounds.size.x, _bounds.size.y];

        for (int x = 0; x < _bounds.size.x; x++)
        {
            for (int y = 0; y < _bounds.size.y; y++)
            {
                Vector3Int cell = new Vector3Int(
                    _bounds.xMin + x,
                    _bounds.yMin + y,
                    0
                );

                Vector3 worldPosition = _grid.GetCellCenterWorld(cell);

                bool isWalkable = _ground.HasTile(cell)
                    && !_obstacles.HasTile(cell);

                _nodes[x, y] = new PathNode(
                    x,
                    y,
                    worldPosition,
                    isWalkable
                );
            }
        }
    }

    public PathNode GetNode(int x, int y)
    {
        if (x < 0 || y < 0 || x >= Width || y >= Height)
        {
            return null;
        }

        return _nodes[x, y];
    }

    public PathNode GetNodeFromWorldPosition(Vector3 worldPosition)
    {
        Vector3Int cell = _grid.WorldToCell(worldPosition);

        int x = cell.x - _bounds.xMin;
        int y = cell.y - _bounds.yMin;

        return GetNode(x, y);
    }

    public bool IsWalkable(int x, int y)
    {
        PathNode node = GetNode(x, y);

        return node != null && node.IsWalkable;
    }

    private void OnDrawGizmosSelected()
    {
        if (_nodes == null)
        {
            return;
        }

        foreach (PathNode node in _nodes)
        {
            Gizmos.color = node.IsWalkable
                ? new Color(0, 1, 0, 0.15f)
                : new Color(1, 0, 0, 0.4f);

            Gizmos.DrawCube(
                node.WorldPosition,
                Vector3.one * 0.12f
            );
        }
    }
}
