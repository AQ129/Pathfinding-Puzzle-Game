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
    private float waitTime = 1.5f;
    private float waitCounter = 0f;
    private LookAt lookAt;
    private EnemyAnimator enemyAnimator;
    private bool isMoving = false;
    public static List<Vector3> patrolPointsAll = new List<Vector3>();
    // Start is called before the first frame update
    void Start()
    {
        enemyAnimator = GetComponent<EnemyAnimator>();
        lookAt = GetComponent<LookAt>();
        patrolPoints = new List<Vector3>();
        targetPoint = 0;
        speed = MapReader.Instance.levelData.enemies[0].speed;
        patrolPoints.Add(new Vector3(transform.position.x, 0, transform.position.z));
        for (int i = 0; i < MapReader.Instance.levelData.enemies.Length; i++)
        {
            if (MapReader.Instance.levelData.enemies[i].pos[0] == transform.position.x && MapReader.Instance.levelData.enemies[i].pos[1] == -transform.position.z)
            {
                patrolPoints.Add(new Vector3(MapReader.Instance.levelData.enemies[i].patrolPos[0], 0, -MapReader.Instance.levelData.enemies[i].patrolPos[1]));
                break;
            }
        }
        patrolPointsAll.Add(patrolPoints[0]);
        patrolPointsAll.Add(patrolPoints[1]);
        int[] temp = { -1, 0, 1 };
        float nextX = patrolPoints[1].x + temp[Random.Range(0, temp.Length)];
        float nextZ = patrolPoints[1].z + temp[Random.Range(0, temp.Length)];
        Vector3 tempVector = new Vector3(nextX, 0, nextZ);
        for (int i = 0; i < 30; i++)
        {
            if ((int)nextX < MapReader.Instance.levelData.width && (int)nextX >= 0 && -(int)nextZ < MapReader.Instance.levelData.height && -(int)nextZ >= 0)
            {
                if (!patrolPointsAll.Contains(tempVector))
                {
                    if (((int)nextX != MapReader.Instance.levelData.start[0] || -(int)nextZ != MapReader.Instance.levelData.start[1])
                    && ((int)nextX != MapReader.Instance.levelData.end[0] || -(int)nextZ != MapReader.Instance.levelData.end[1]))
                    {
                        if (MapLoader.Instance.wallDict.TryGetValue(tempVector, out GameObject tempWall))
                        {
                            Destroy(tempWall);
                            MapLoader.Instance.wallDict.Remove(tempVector);
                            GridManager.Instance.GetNode((int)tempVector.x, -(int)tempVector.z).setWalkable(true);
                        }
                        patrolPoints.Add(tempVector);
                        patrolPointsAll.Add(tempVector);
                        break;
                    }
                }
            }
            if(patrolPoints.Count <3)
            {
                nextX = patrolPoints[1].x + temp[Random.Range(0, temp.Length)];
                nextZ = patrolPoints[1].z + temp[Random.Range(0, temp.Length)];
                tempVector = new Vector3(nextX, 0, nextZ);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (PlayerManager.Instance.getPlayerHealth() > 0 && !enemyAnimator.getIsAttacking() && MyGameManager.Instance.isGamePlaying())
        {
            if (transform.position == patrolPoints[targetPoint])
            {
                lookAt.enabled = true;
                isMoving = false;
                enemyAnimator.setWalking(isMoving);
                waitCounter += Time.deltaTime;
                if (waitCounter >= waitTime)
                {
                    waitCounter = 0;
                    if (goBack)
                    {
                        decreaseT();
                    }
                    else
                    {
                        increaseT();
                    }
                    lookAt.enabled = false;
                    isMoving = true;
                    enemyAnimator.setWalking(isMoving);
                }

            }
            if (targetPoint == patrolPoints.Count - 1)
            {
                goBack = true;
            }
            else if (targetPoint == 0)
            {
                goBack = false;
            }
            Vector3 dir = (patrolPoints[targetPoint] - transform.position);
            dir.y = 0;
            if (dir.sqrMagnitude > 0.001f)// tính khoảng cách giữa start -> target
            {
                Quaternion lookRot = Quaternion.LookRotation(dir);
                transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, 5 * Time.deltaTime);
            }
            transform.position = Vector3.MoveTowards(transform.position, patrolPoints[targetPoint], speed * Time.deltaTime);
        }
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
