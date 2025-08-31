using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class MapReader : MonoBehaviour
{
    public static MapReader Instance { get; private set; }
    string mapFileName;

    void Awake()
    {
        if (Instance == null) Instance = this;
        //string path = Path.Combine(Application.streamingAssetsPath, "level_0.json");
        //string json = File.ReadAllText(path);
        //levelData = JsonUtility.FromJson<LevelData>(json);
        readMap(PlayerPrefs.GetInt("CurrentMap"));

    }

    public void readMap(int mapIndex)
    {
        switch (mapIndex)
        {
            case 0:
                mapFileName = "level_0.json";
                break;
            case 1:
                mapFileName = "level_1.json";
                break;
            case 2:
                mapFileName = "level_2.json";
                break;
            case 3:
                mapFileName = "level_3.json";
                break;
            case 4:
                mapFileName = "level_4.json";
                break;
            case 5:
                mapFileName = "level_5.json";
                break;
            case 6:
                mapFileName = "level_6.json";
                break;
            case 7:
                mapFileName = "level_7.json";
                break;
            case 8:
                mapFileName = "level_8.json";
                break;
            case 9:
                mapFileName = "level_9.json";
                break;
        }
        string path = Path.Combine(Application.streamingAssetsPath, mapFileName);
        string json = File.ReadAllText(path);
        levelData = JsonUtility.FromJson<LevelData>(json);
    }

    [System.Serializable]
    public class EnemyData
    {
        public int[] pos;
        public int[] patrolPos;
        public int speed;
    }

    [System.Serializable]
    public class Cells
    {
        public int[] row;
    }

    [System.Serializable]
    public class Decorations
    {
        public int[] pos;
    }

    [System.Serializable]
    public class LevelData
    {
        public string difficulty;
        public int width;
        public int height;
        public int[] start;
        public int[] end;
        public Cells[] cells;
        public Decorations[] decorations;
        public EnemyData[] enemies;
    }

    public LevelData levelData;
}
