using System.Collections;
using System.Collections.Generic;
using System.Data.SqlTypes;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyPartrolling : MonoBehaviour
{
    private List<Vector3> patrolPoints;
    private int targetPoint;
    private float speed;
    bool goBack = false;
    // Start is called before the first frame update
    void Start()
    {
        patrolPoints = new List<Vector3>();
        targetPoint = 0;
        speed = MapReader.Instance.levelData.enemies[0].speed;
        patrolPoints.Add(new Vector3(transform.position.x, 1, transform.position.z));
        for (int i = 0; i < MapReader.Instance.levelData.enemies.Length; i++)
        {
            if (MapReader.Instance.levelData.enemies[i].pos[0] == transform.position.x && MapReader.Instance.levelData.enemies[i].pos[1] == -transform.position.z)
            {
                patrolPoints.Add(new Vector3(MapReader.Instance.levelData.enemies[i].patrolPos[0], 1, -MapReader.Instance.levelData.enemies[i].patrolPos[1]));
                break;
            }
        }
        int[] temp = { -1, 0, 1 };
        float nextX = patrolPoints[1].x + temp[Random.Range(0, temp.Length)];
        float nextZ = patrolPoints[1].z + temp[Random.Range(0, temp.Length)];
        for (int i = 0; i < 30; i++)
        {
            if ((int)nextX < MapReader.Instance.levelData.width && (int)nextX >= 0 && -(int)nextZ < MapReader.Instance.levelData.height && -(int)nextZ >= 0)
            {
                if ((nextX != patrolPoints[0].x || nextZ != patrolPoints[0].z) && (nextX != patrolPoints[1].x || nextZ != patrolPoints[1].z))
                {
                    if (((int)nextX != MapReader.Instance.levelData.start[0] || -(int)nextZ != MapReader.Instance.levelData.start[1])
                    && ((int)nextX != MapReader.Instance.levelData.end[0] || -(int)nextZ != MapReader.Instance.levelData.end[1]))
                    {
                        Debug.Log("Ok");
                        patrolPoints.Add(new Vector3(nextX, 1, nextZ));
                        break;
                    }
                }
            }
            if(patrolPoints.Count <3)
            {
                nextX = patrolPoints[1].x + temp[Random.Range(0, temp.Length)];
                nextZ = patrolPoints[1].z + temp[Random.Range(0, temp.Length)];
            }
        }
        //if(nextX < MapReader.Instance.levelData.width && nextX >= 0 && -nextZ < MapReader.Instance.levelData.height && -nextZ >= 0)
        //{
        //    if(nextX != MapReader.Instance.levelData.start[0] && -nextZ != MapReader.Instance.levelData.start[1])
        //    {
        //        if(nextX != MapReader.Instance.levelData.end[0] && -nextZ != MapReader.Instance.levelData.end[1])
        //        {
        //            patrolPoints.Add(new Vector3(nextX, 1, nextZ));
        //        }
        //    }
            
        //}

    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position == patrolPoints[targetPoint])
        {
            if (goBack)
            {
                decreaseT();
            }
            else
            {
               increaseT();
            }
        }
        if (targetPoint == patrolPoints.Count - 1)
        {
            goBack = true;
        }
        else if(targetPoint == 0)
        {
            goBack = false;
        }
        transform.position = Vector3.MoveTowards(transform.position, patrolPoints[targetPoint], speed * Time.deltaTime);
    }

    void increaseT()
    {
        
        targetPoint++;
    }

    void decreaseT()
    {
        targetPoint--;
    }
}
