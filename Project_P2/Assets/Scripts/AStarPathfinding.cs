using System.Collections.Generic;
using UnityEngine;

public class AStarPathfinding : MonoBehaviour
{
    [SerializeField] private GridManager _gridManager;

    public List<Vector3> FindPath(Vector3 startPosition, Vector3 targetPosition)
    {
        PathNode startNode = _gridManager.GetNodeFromWorldPosition(startPosition);
        PathNode targetNode = _gridManager.GetNodeFromWorldPosition(targetPosition);

        if (startNode == null || targetNode == null)
        {
            return null;
        }

        if (!startNode.IsWalkable || !targetNode.IsWalkable)
        {
            return null;
        }

        ResetNodes();

        List<PathNode> openList = new List<PathNode>();
        HashSet<PathNode> closedSet = new HashSet<PathNode>();

        startNode.GCost = 0;
        startNode.HCost = GetDistance(startNode, targetNode);

        openList.Add(startNode);

        while (openList.Count > 0)
        {
            PathNode currentNode = GetLowestFCostNode(openList);

            if (currentNode == targetNode)
            {
                return RetracePath(startNode, targetNode);
            }

            openList.Remove(currentNode);
            closedSet.Add(currentNode);

            foreach (PathNode neighbour in GetNeighbours(currentNode))
            {
                if (!neighbour.IsWalkable || closedSet.Contains(neighbour))
                {
                    continue;
                }

                int movementCost = GetDistance(currentNode, neighbour);
                int newCost = currentNode.GCost + movementCost;

                if (newCost < neighbour.GCost || !openList.Contains(neighbour))
                {
                    neighbour.GCost = newCost;
                    neighbour.HCost = GetDistance(neighbour, targetNode);
                    neighbour.Parent = currentNode;

                    if (!openList.Contains(neighbour))
                    {
                        openList.Add(neighbour);
                    }
                }
            }
        }

        return null;
    }

    private void ResetNodes()
    {
        for (int x = 0; x < _gridManager.Width; x++)
        {
            for (int y = 0; y < _gridManager.Height; y++)
            {
                PathNode node = _gridManager.GetNode(x, y);

                node.GCost = int.MaxValue;
                node.HCost = 0;
                node.Parent = null;
            }
        }
    }

    private PathNode GetLowestFCostNode(List<PathNode> nodes)
    {
        PathNode lowestNode = nodes[0];

        for (int i = 1; i < nodes.Count; i++)
        {
            if (nodes[i].FCost < lowestNode.FCost)
            {
                lowestNode = nodes[i];
            }
        }

        return lowestNode;
    }

    private List<PathNode> GetNeighbours(PathNode node)
    {
        List<PathNode> neighbours = new List<PathNode>();

        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                if (x == 0 && y == 0)
                {
                    continue;
                }

                int checkX = node.X + x;
                int checkY = node.Y + y;

                PathNode neighbour = _gridManager.GetNode(checkX, checkY);

                if (neighbour == null)
                {
                    continue;
                }

                if (x != 0 && y != 0)
                {
                    if (!_gridManager.IsWalkable(node.X + x, node.Y)
                        || !_gridManager.IsWalkable(node.X, node.Y + y))
                    {
                        continue;
                    }
                }

                neighbours.Add(neighbour);
            }
        }

        return neighbours;
    }

    private int GetDistance(PathNode a, PathNode b)
    {
        int distanceX = Mathf.Abs(a.X - b.X);
        int distanceY = Mathf.Abs(a.Y - b.Y);

        int diagonal = Mathf.Min(distanceX, distanceY);
        int straight = Mathf.Abs(distanceX - distanceY);

        return diagonal * 14 + straight * 10;
    }

    private List<Vector3> RetracePath(PathNode startNode, PathNode targetNode)
    {
        List<Vector3> path = new List<Vector3>();
        PathNode currentNode = targetNode;

        while (currentNode != startNode)
        {
            path.Add(currentNode.WorldPosition);
            currentNode = currentNode.Parent;
        }

        path.Reverse();

        return path;
    }
}
