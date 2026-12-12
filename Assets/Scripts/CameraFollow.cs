using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] Vector3 offset = new Vector3(0f, 15f, -5.5f);
    [SerializeField] float smoothTime = 0.2f;
    [SerializeField] Vector2 limits = new Vector2(8f, 3f);

    Vector3 velocity;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 focus = new Vector3(
            Mathf.Clamp(target.position.x, -limits.x, limits.x),
            0f,
            Mathf.Clamp(target.position.z, -limits.y, limits.y));

        transform.position = Vector3.SmoothDamp(transform.position, focus + offset, ref velocity, smoothTime);
    }
}