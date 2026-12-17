
using UnityEngine;

public class PathNode
{
    public int X;
    public int Y;
    public Vector3 WorldPosition;
    public bool IsWalkable;

    public int GCost;
    public int HCost;
    public PathNode Parent;

    public int FCost
    {
        get { return GCost + HCost; }
    }

    public PathNode(int x, int y, Vector3 worldPosition, bool isWalkable)
    {
        X = x;
        Y = y;
        WorldPosition = worldPosition;
        IsWalkable = isWalkable;
    }
}
