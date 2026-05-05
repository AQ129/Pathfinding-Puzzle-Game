using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathFinding : MonoBehaviour 
{
    public static PathFinding Instance { get; private set;}

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
    }

    public List<Node> FindPath(Vector2 startPos, Vector2 endPos)
    {
        Node startNode = GridManager.Instance.GetNode((int)startPos.x, (int)-startPos.y);
        Node endNode = GridManager.Instance.GetNode((int)endPos.x, (int)-endPos.y);
        List<Node> openSet = new List<Node>();
        List<Node> closeSet = new List<Node>();
        openSet.Add(startNode);
        while(openSet.Count > 0)
        {
            Node currentNode = openSet[0];
            for (int i = 1; i < openSet.Count; i++) 
            {
                if (openSet[i].getFCost() < currentNode.getFCost() || 
                    openSet[i].getFCost() == currentNode.getFCost() && openSet[i].getHCost() < currentNode.getHCost())
                {
                    currentNode = openSet[i];
                }
            }
            openSet.Remove(currentNode);
            closeSet.Add(currentNode);
            if (currentNode == endNode) 
            {
                return RetracePath(startNode, endNode);
            }
            foreach(Node neighbor in GetNeighbors(currentNode)) 
            {
                if((!neighbor.isWalkable() && neighbor != endNode) || closeSet.Contains(neighbor))
                {
                    continue;
                }
                int newCostToNeighbor = currentNode.getGCost() + 1;
                if(newCostToNeighbor < neighbor.getHCost() || !openSet.Contains(neighbor))
                {
                    neighbor.setGCost(newCostToNeighbor);
                    neighbor.setHCost(Heuristic(neighbor.getGridPos(), endPos));
                    neighbor.setParentNode(currentNode);
                    if (!openSet.Contains(neighbor))
                    {
                        openSet.Add(neighbor);
                    }
                }
            }
        }
        return null;
    }

    public List<Node> RetracePath(Node startNode, Node endNode)
    { 
        List<Node> path = new List<Node>();
        Node currentNode = endNode;
        while (currentNode != startNode)
        {
            path.Add(currentNode);
            currentNode = currentNode.getParent();
        }
        path.Reverse();
        return path;
    }

    public List<Node> GetNeighbors(Node currentNode) 
    {
        List<Node> neighbors = new List<Node>();
        Node temp;
        if((temp = GridManager.Instance.GetNode((int)currentNode.getGridPos().x, (int)(-currentNode.getGridPos().y) + 1)) != null)
        {
            neighbors.Add(temp);
        }
        if ((temp = GridManager.Instance.GetNode((int)currentNode.getGridPos().x, (int)(-currentNode.getGridPos().y) - 1)) != null)
        {
            neighbors.Add(temp);
        }
        if ((temp = GridManager.Instance.GetNode((int)currentNode.getGridPos().x + 1, (int)(-currentNode.getGridPos().y))) != null)
        {
            neighbors.Add(temp);
        }
        if ((temp = GridManager.Instance.GetNode((int)currentNode.getGridPos().x - 1, (int)(-currentNode.getGridPos().y))) != null)
        {
            neighbors.Add(temp);
        }
        return neighbors;
    }
    public int Heuristic(Vector2 a, Vector2 b)
    {
        return (int)Mathf.Abs(a.x - b.x) + (int)Mathf.Abs(a.y - b.y);
    }
}
