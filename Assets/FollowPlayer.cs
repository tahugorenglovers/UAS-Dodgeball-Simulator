using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public Transform cameraOffset; // assign Camera Offset object

    void LateUpdate()
    {
        transform.position = cameraOffset.position;
        transform.rotation = cameraOffset.rotation;
    }
}
