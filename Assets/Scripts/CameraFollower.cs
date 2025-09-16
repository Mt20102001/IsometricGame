using UnityEngine;

public class CameraFollower : MonoBehaviour
{
    private Vector3 currentVelocity;
    [SerializeField] private Vector3 offset;
    [SerializeField] private Transform target;
    [SerializeField] private float smoothTime;


    void Update()
    {
        Vector3 targetPos = target.position + offset;
        this.transform.position = Vector3.SmoothDamp(this.transform.position, targetPos, ref currentVelocity, smoothTime);
    }
}
