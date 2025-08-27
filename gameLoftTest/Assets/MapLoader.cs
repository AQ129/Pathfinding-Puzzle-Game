using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    [SerializeField] private int width;
    [SerializeField] private int height;

    [SerializeField] private GameObject startPrefab;
    [SerializeField] private GameObject endPrefab;
    [SerializeField] private GameObject pathPrefab;
    [SerializeField] private GameObject wallPrefab;

    private string[,] map =
    {
        { "S","P","P","X","E" },
        { "X","X","P","X","X" },
        { "X","X","P","P","P" },
        { "X","X","X","X","X" },
        { "X","X","X","X","X" }
    };

    void Start()
    {
        GenerateMap();
    }

    void GenerateMap()
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                string cell = map[i, j];
                GameObject gameObject = pathPrefab;
                switch (cell)
                {
                    default:
                        break;
                    case "S":
                        gameObject = startPrefab;
                        break;
                    case "X":
                        gameObject = wallPrefab;
                        break;
                    case "E":
                        gameObject = endPrefab;
                        break;
                }
                Instantiate(gameObject, new Vector3(i, 0, -j), Quaternion.identity);
            }
        }
    }
}
