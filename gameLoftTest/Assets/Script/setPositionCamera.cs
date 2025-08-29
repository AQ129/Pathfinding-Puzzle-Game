using System.Runtime.InteropServices;
using UnityEngine;

public class SetPositionCamera : MonoBehaviour
{
    [SerializeField]private Camera _camera;

    void Start()
    {
        Vector3 centerPos = new Vector3(MapReader.Instance.levelData.width / 2f, 0, -MapReader.Instance.levelData.height / 2f);
        transform.position = centerPos;
        float aspect = (float)Screen.width / Screen.height;
        float angle = 30 * Mathf.Deg2Rad; 
        float sizeBasedOnHeight = (MapReader.Instance.levelData.height * Mathf.Cos(angle) + MapReader.Instance.levelData.width * Mathf.Sin(angle)) / 2f;
        float sizeBasedOnWidth = MapReader.Instance.levelData.width / (2f * aspect);
        float boundBonues = MapReader.Instance.levelData.width / MapReader.Instance.levelData.height;
        _camera.orthographicSize = Mathf.Max(sizeBasedOnHeight, sizeBasedOnWidth)*0.95f;
        //Debug.Log("width: " + sizeBasedOnWidth);
        //Debug.Log("height" + sizeBasedOnHeight);



    }
}
