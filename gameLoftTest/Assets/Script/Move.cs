using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Move : MonoBehaviour 
{
    [SerializeField] private float speed;
    private Coroutine coroutine;
    public void Update()
    {
        if (Input.GetMouseButton(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                foreach (Node node in GridManager.Instance.getMapNode())
                {
                    node.setGCost(0);
                    node.setHCost(0);
                    node.setParentNode(null);
                }

                foreach (Node node in GridManager.Instance.getMapNode())
                {
                    Debug.Log(node.getParent());
                }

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
        foreach (Node node in path)
        {
            Vector3 endPos = GridManager.Instance.GridToWorld(node.getGridPos());
            Vector3 endPostPlayer = new Vector3(endPos.x, 1, endPos.z);
            while (Vector3.Distance(transform.position, endPostPlayer) > 0.01f) 
            {
                transform.position = Vector3.MoveTowards(transform.position, endPostPlayer, speed * Time.deltaTime);
                yield return null;

            }
            transform.position = endPostPlayer;
        }
    }
}
