using System.Collections.Generic;
using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    [SerializeField] private GameObject startPrefab;
    [SerializeField] private GameObject endPrefab;
    [SerializeField] private GameObject pathPrefab;
    [SerializeField] private GameObject wallPrefab;


    void Start()
    {
        GenerateMap();
    }

    void GenerateMap()
    {
        Debug.Log(MapReader.Instance.levelData.width);
        for (int i = 0; i < MapReader.Instance.levelData.width; i++)
        {
            for (int j = 0; j < MapReader.Instance.levelData.height; j++)
            {
                GameObject gameObject = pathPrefab;
                Instantiate(gameObject, new Vector3(i, 0, -j), Quaternion.identity);
            }
        }
    }
}
