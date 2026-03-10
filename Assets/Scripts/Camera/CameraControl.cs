using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 摄像头控制
/// </summary>
public class CameraControl : MonoBehaviour
{
    public Transform target;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 pos = new Vector3(target.position.x, target.position.y, transform.position.z);
        transform.position = pos;
    }
}
