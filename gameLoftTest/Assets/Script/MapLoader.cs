using System.Collections.Generic;
using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    [SerializeField] private GameObject startPrefab;
    [SerializeField] private GameObject endPrefab;
    [SerializeField] private GameObject pathPrefab;
    [SerializeField] private GameObject wallPrefab;
    [SerializeField] private GameObject enemyPrefab;


    void Start()
    {
        GenerateMap();
    }

    void GenerateMap()
    {
        for (int i = 0; i < MapReader.Instance.levelData.width; i++)
        {
            for (int j = 0; j < MapReader.Instance.levelData.height; j++)
            {
                GameObject gameObject = pathPrefab;
                Instantiate(gameObject, new Vector3(i, 0, -j), Quaternion.identity);
            }
        }
        Instantiate(startPrefab, new Vector3(MapReader.Instance.levelData.start[0], 0, -MapReader.Instance.levelData.start[1]), Quaternion.identity);
        Instantiate(endPrefab, new Vector3(MapReader.Instance.levelData.end[0], 0, -MapReader.Instance.levelData.end[1]), Quaternion.identity);
        for(int i = 0; i < MapReader.Instance.levelData.decorations.Length; i++)
        {
            Instantiate(wallPrefab, new Vector3(MapReader.Instance.levelData.decorations[i].pos[0], 0, -MapReader.Instance.levelData.decorations[i].pos[1]), Quaternion.identity);
        }
        for(int i = 0; i < MapReader.Instance.levelData.enemies.Length; i++)
        {
            Instantiate(enemyPrefab, new Vector3(MapReader.Instance.levelData.enemies[i].pos[0], 0, -MapReader.Instance.levelData.enemies[i].pos[1]), Quaternion.identity);
        }
    }
}
