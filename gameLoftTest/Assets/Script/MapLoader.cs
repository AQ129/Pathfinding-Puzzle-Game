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
        { "S","P","P","P","E" },
        { "P","P","P","P","P" },
        { "P","P","P","P","P" },
        { "P","P","P","P","P" },
        { "P","P","P","P","P" }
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
                        Instantiate(gameObject, new Vector3(i, 0, -j), Quaternion.identity);
                        break;
                    case "S":
                        Instantiate(gameObject, new Vector3(i, 0, -j), Quaternion.identity);
                        gameObject = startPrefab;
                        Instantiate(gameObject, new Vector3(i, 0, -j), Quaternion.identity);
                        break;
                    case "X":
                        Instantiate(gameObject, new Vector3(i, 0, -j), Quaternion.identity);
                        gameObject = wallPrefab;
                        Instantiate(gameObject, new Vector3(i, 0, -j), Quaternion.identity);
                        break;
                    case "E":
                        Instantiate(gameObject, new Vector3(i, 0, -j), Quaternion.identity);
                        gameObject = endPrefab;
                        Instantiate(gameObject, new Vector3(i, 0, -j), Quaternion.identity);
                        break;
                }
            }
        }
    }
}
