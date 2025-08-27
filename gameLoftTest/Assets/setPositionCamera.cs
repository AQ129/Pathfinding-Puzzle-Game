using System.Runtime.InteropServices;
using UnityEngine;

public class SetPositionCamera : MonoBehaviour
{
    [SerializeField] private int width;
    [SerializeField] private int height;
    [SerializeField]private Camera _camera;

    void Start()
    {
        Vector3 centerPos = new Vector3(width / 2f, 0, -height / 2f);
        transform.position = centerPos;
        float aspect = (float)Screen.width / Screen.height;
        float angle = 30 * Mathf.Deg2Rad; 
        float sizeBasedOnHeight = (height * Mathf.Cos(angle) + width * Mathf.Sin(angle)) / 2f;
        float sizeBasedOnWidth = width / (2f * aspect);
        float boundBonues = width / height;
        _camera.orthographicSize = Mathf.Max(sizeBasedOnHeight, sizeBasedOnWidth);
        //Debug.Log("width: " + sizeBasedOnWidth);
        //Debug.Log("height" + sizeBasedOnHeight);



    }
}
