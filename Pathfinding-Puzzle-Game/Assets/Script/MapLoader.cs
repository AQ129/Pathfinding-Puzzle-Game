using System.Collections.Generic;
using UnityEngine;

public class MapLoader : MonoBehaviour
{
    [SerializeField] private GameObject startPrefab;
    [SerializeField] private GameObject endPrefab;
    [SerializeField] private GameObject pathPrefab;
    [SerializeField] private GameObject[] wallPrefab;
    [SerializeField] private GameObject[] enemyPrefab;
    public Dictionary<Vector3, GameObject> wallDict = new Dictionary<Vector3, GameObject>();
    public static MapLoader Instance { get; private set; }

    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        GenerateMap(PlayerPrefs.GetInt("CurrentMap"));
    }

    public void GenerateMap(int indexMap)
    {
        MapReader.Instance.readMap(indexMap);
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
            Vector3 tempVector = new Vector3(MapReader.Instance.levelData.decorations[i].pos[0], 0, -MapReader.Instance.levelData.decorations[i].pos[1]);
            GameObject wall = Instantiate(wallPrefab[Random.Range(0, wallPrefab.Length)], tempVector, Quaternion.identity);
            wallDict[tempVector] = wall;
        }
        for(int i = 0; i < MapReader.Instance.levelData.enemies.Length; i++)
        {
            Instantiate(enemyPrefab[Random.Range(0,enemyPrefab.Length)], new Vector3(MapReader.Instance.levelData.enemies[i].pos[0], 0, -MapReader.Instance.levelData.enemies[i].pos[1]), Quaternion.identity);
        }
    }
}
