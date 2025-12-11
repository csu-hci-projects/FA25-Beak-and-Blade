using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform Target; 
    public float SmoothSpeed = 5f; 


    void LateUpdate()
    {
        if (Target == null) return;


        Vector3 targetPosition = new Vector3(Target.position.x, Target.position.y, transform.position.z);


        transform.position = Vector3.Lerp(transform.position, targetPosition, SmoothSpeed * Time.deltaTime);
    }
}