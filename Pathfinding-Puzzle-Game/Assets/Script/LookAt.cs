using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class LookAt : MonoBehaviour
{
    private GameObject target;
    // Update is called once per frame
    void LateUpdate()
    {
        transform.forward = -(Camera.main.transform.forward);
        Vector3 dir = -(Camera.main.transform.forward);
        dir.y = 0;
        if(dir.sqrMagnitude > 0.01f)
        {
            Quaternion lookRoot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Lerp(transform.rotation, lookRoot, 1 * Time.deltaTime);
        }
    }
}
