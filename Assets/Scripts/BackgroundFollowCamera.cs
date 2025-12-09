using UnityEngine;

public class BackgroundFollowCamera : MonoBehaviour
{
    public Transform cameraTransform;
    public Vector3 offset = new Vector3(0f, 0f, 10f);

    void LateUpdate()
    {
        if (cameraTransform == null) return;

        Vector3 pos = cameraTransform.position + offset;
        transform.position = pos;
    }
}