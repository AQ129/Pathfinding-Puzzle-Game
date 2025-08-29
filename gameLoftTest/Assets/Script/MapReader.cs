using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class MapReader : MonoBehaviour
{
    public static MapReader Instance { get; private set; }

    void Awake()
    {
        if (Instance == null) Instance = this;
        string path = Path.Combine(Application.streamingAssetsPath, "level_3.json");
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
