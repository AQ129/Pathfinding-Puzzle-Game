using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [SerializeField] private int width;
    [SerializeField] private int height;
    private Node[,] mapNodes;
    public static GridManager Instance { get; private set; }
    private string[,] map =
    {
        { "S","P","P","P","E" },
        { "P","P","P","P","P" },
        { "P","P","P","P","P" },
        { "P","P","P","P","P" },
        { "P","P","P","P","P" }
    };
    private void Awake()
    {
        mapNodes = new Node[width, height];
        for (int i = 0; i < width; i++)
        {
            for (int y = 0; y < height; y++)
            {
                mapNodes[i, y] = new Node(new Vector2(i, -y), map[i, y] != "X");
            }
        }
        if(Instance == null)
        {
            Instance = this;
        }
    }
    public Node GetNode(int i, int y)
    {
        if (i < 0 || y < 0 || i >= width || y >= height)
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
