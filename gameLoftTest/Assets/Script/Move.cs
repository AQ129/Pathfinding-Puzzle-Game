using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Move : MonoBehaviour 
{
    [SerializeField] private float speed;
    [SerializeField] LayerMask pathMask;
    private LookAt lookAt;
    private StartAnimator startAnimator;
    private Coroutine coroutine;
    private bool isMoving = false;
    private Vector2 tempVecToCheck;

    public void Start()
    {
        lookAt = GetComponent<LookAt>();
        startAnimator = GetComponent<StartAnimator>();
        tempVecToCheck = new Vector2(MapReader.Instance.levelData.start[0], -MapReader.Instance.levelData.start[1]);
    }

    public void Update()
    {
        if (!isMoving)
            lookAt.enabled = true;
        else
            lookAt.enabled = false;

        bool pointerDown = Input.GetMouseButtonDown(0)
                           || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began);

        if (pointerDown
            && !PlayerManager.Instance.getTriggerLocked()
            && MyGameManager.Instance.isGamePlaying()
            && !PauseUI.gameIsPaused)
        {
            Vector3 pointerPos = Input.mousePosition;
            if (Input.touchCount > 0)
            {
                pointerPos = Input.GetTouch(0).position;
            }

            Ray ray = Camera.main.ScreenPointToRay(pointerPos);
            if (Physics.Raycast(ray, out RaycastHit hit, 500f, pathMask))
            {
                if (Mathf.Sqrt(Mathf.Pow(hit.transform.position.x - tempVecToCheck.x, 2) +
                               Mathf.Pow(hit.transform.position.z - tempVecToCheck.y, 2)) > 0.1f)
                {
                    if (coroutine != null)
                    {
                        StopCoroutine(coroutine);
                    }
                    tempVecToCheck = new Vector2(hit.transform.position.x, hit.transform.position.z);
                    MoveTo(tempVecToCheck);
                }
            }
        }
    }


    public void MoveTo(Vector2 endPos)
    {
        List<Node> path = PathFinding.Instance.FindPath(
            new Vector2(Mathf.RoundToInt(transform.position.x), Mathf.RoundToInt(transform.position.z)), new Vector2(endPos.x, endPos.y));
        if(path != null)
        {
            coroutine =  StartCoroutine(FollowPath(path));

        }
    }

    public IEnumerator FollowPath(List<Node> path)
    {
        isMoving = true;
        startAnimator.setWalking(isMoving);
        foreach (Node node in path)
        {
            Vector3 endPos = GridManager.Instance.GridToWorld(node.getGridPos());
            Vector3 endPostPlayer = new Vector3(endPos.x, 0, endPos.z);
            while (Vector3.Distance(transform.position, endPostPlayer) > 0.01f) 
            {
                Vector3 dir = endPostPlayer - transform.position;
                dir.y = 0;
                if (dir.sqrMagnitude > 0.01f)
                {
                    Quaternion lookRot = Quaternion.LookRotation(dir);
                    transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, 5 * Time.deltaTime);
                }
                transform.position = Vector3.MoveTowards(transform.position, endPostPlayer, speed * Time.deltaTime);
                yield return null;

            }
            AudioManager.instance.PlaySFX(AudioManager.instance.Footstep);
            transform.position = endPostPlayer;
        }
        StopMoving();
    }

    public void StopMoving()
    {
       isMoving = false;
       startAnimator.setWalking(isMoving);
       StopCoroutine(coroutine);
        coroutine = null;
    }

    public void ResetTempVecToCheck()
    {
        tempVecToCheck = new Vector2(MapReader.Instance.levelData.start[0], -MapReader.Instance.levelData.start[1]);
    }

}
