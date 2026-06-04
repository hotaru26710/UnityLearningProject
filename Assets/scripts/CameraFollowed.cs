using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class CameraFollowed : MonoBehaviour
{
    public Transform player;
    public float smoothSpeed = 5f;
    public Vector2 offset;
    
    
    
    void LateUpdate()
    {
        Vector2 targetPos=(Vector2)player.position+offset;
        Vector2 smoothedPos=Vector2.Lerp(transform.position,targetPos,smoothSpeed*Time.deltaTime);
        transform.position=new Vector3(smoothedPos.x,smoothedPos.y,transform.position.z);
    }
}