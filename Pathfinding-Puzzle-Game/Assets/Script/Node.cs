using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Node
{
    private Vector2 gridPos;
    private int gCost;
    private int hCost;
    private bool walkable;
    private Node parent;

    public Node(Vector2 gridPost, bool walkable)
    {
        this.gridPos = gridPost;
        this.walkable = walkable;
    }

    public void setGCost(int cost)
    {
        this.gCost = cost;
    }
    public void setHCost(int cost)
    {
        this.hCost = cost;
    }

    public int getGCost()
    {
        return gCost;
    }

    public int getFCost()
    {
        return hCost + gCost;
    }

    public int getHCost()
    {
        return hCost;
    }

    public bool isWalkable()
    {
        return walkable;
    }

    public void setWalkable(bool walkable)
    {
        this.walkable = walkable;
    }

    public void setParentNode(Node node) 
    {
        parent = node;
    }

    public Node getParent() 
    {
        return parent;
    }

    public Vector2 getGridPos()
    {
        return gridPos;
    }
}

