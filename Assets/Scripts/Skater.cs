using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Skater : MonoBehaviour
{
    [SerializeField] float topSpeed = 9f;
    [SerializeField] float acceleration = 18f;
    [SerializeField] float glideSlowdown = 4f;
    [SerializeField] float turboMultiplier = 1.5f;
    [SerializeField] float turnSpeed = 540f;

    Rigidbody body;
    InputAction moveAction;
    InputAction turboAction;
    Vector2 moveInput;
    bool turbo;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.maxLinearVelocity = 30f;
        moveAction = InputSystem.actions.FindAction("Player/Move");
        turboAction = InputSystem.actions.FindAction("Player/Sprint");
    }

    void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();
        turbo = turboAction.IsPressed();
    }

    void FixedUpdate()
    {
        Vector3 direction = Vector3.ClampMagnitude(new Vector3(moveInput.x, 0f, moveInput.y), 1f);
        bool skating = direction.sqrMagnitude > 0.01f;

        float speed = turbo ? topSpeed * turboMultiplier : topSpeed;
        float rate = skating ? acceleration : glideSlowdown;

        body.linearVelocity = Vector3.MoveTowards(body.linearVelocity, direction * speed, rate * Time.fixedDeltaTime);

        if (skating)
        {
            Quaternion facing = Quaternion.LookRotation(direction);
            body.MoveRotation(Quaternion.RotateTowards(body.rotation, facing, turnSpeed * Time.fixedDeltaTime));
        }
    }
}