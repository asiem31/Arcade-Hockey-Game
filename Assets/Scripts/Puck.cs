using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Puck : MonoBehaviour
{
    [SerializeField] float launchSpeed = 20f;

    Rigidbody body;
    Vector3 startPosition;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        startPosition = transform.position;
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Vector2 dir = Random.insideUnitCircle.normalized;
            body.linearVelocity = new Vector3(dir.x, 0f, dir.y) * launchSpeed;
        }

        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.position = startPosition;
        }
    }
}