using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    private Node[,] mapNodes;
    public static GridManager Instance { get; private set; }
    private void Start()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        createGrid();
    }

    public void createGrid()
    {
        mapNodes = new Node[MapReader.Instance.levelData.width, MapReader.Instance.levelData.height];
        for (int i = 0; i < MapReader.Instance.levelData.width; i++)
        {
            for (int y = 0; y < MapReader.Instance.levelData.height; y++)
            {
                mapNodes[i, y] = new Node(new Vector2(i, -y), true);
            }
        }
        for (int i = 0; i < MapReader.Instance.levelData.decorations.Length; i++)
        {
            GetNode((int)MapReader.Instance.levelData.decorations[i].pos[0], (int)MapReader.Instance.levelData.decorations[i].pos[1]).setWalkable(false);
        }
    }

    public Node GetNode(int i, int y)
    {
        if (i < 0 || y < 0 || i >= MapReader.Instance.levelData.width || y >= MapReader.Instance.levelData.height)
        {
            return null;
        }
        //Debug.Log(mapNodes[i, y]);
        return mapNodes[i, y];
    }
    
    public Vector3 GridToWorld(Vector2 gridPos)
    {
        return new Vector3(gridPos.x, 0, gridPos.y);
    }
    public Node[,] getMapNode()
    {
        return mapNodes;
    }

}
