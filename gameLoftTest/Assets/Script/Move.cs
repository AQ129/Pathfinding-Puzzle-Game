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

    public void Start()
    {
        lookAt = GetComponent<LookAt>();
        startAnimator = GetComponent<StartAnimator>();
    }

    public void Update()
    {
        if (!isMoving) 
        {
            lookAt.enabled = true;
        }
        else
        {
            lookAt.enabled = false;
        }
        if (Input.GetMouseButtonDown(0) && !PlayerManager.Instance.getTriggerLocked() && PlayerManager.Instance.getPlayerHealth()>0)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit,500f, pathMask))
            {
                if (coroutine != null)
                {
                    StopCoroutine(coroutine);
                }
                MoveTo(new Vector2(hit.transform.position.x, hit.transform.position.z));
            }
            else
            {
                Debug.Log("no hit");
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
            transform.position = endPostPlayer;
        }
        StopMoving();
    }

    public void StopMoving()
    {
       isMoving = false;
       startAnimator.setWalking(isMoving);
       StopCoroutine(coroutine);
    }

}
