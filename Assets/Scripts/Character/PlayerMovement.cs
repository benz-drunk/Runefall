using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Stamina))]
[RequireComponent(typeof(Health))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Speed")]
    [Range(1f, 15f)] public float walkSpeed = 5f;
    [Range(1f, 25f)] public float sprintSpeed = 9f;
    public float turnSpeed = 12f;

    [Header("Jump")]
    [Range(0.5f, 5f)] public float jumpHeight = 1.5f;
    public float gravity = -20f;

    [Header("Dodge roll (Left Ctrl)")]
    public float rollSpeed = 14f;
    public float rollDuration = 0.35f;
    public float rollInvulnerableTime = 0.25f;   // how long you can't be hurt, from the start of the roll
    public float rollCooldown = 0.8f;
    public float rollStaminaCost = 25f;

    public bool IsRolling { get; private set; }

    CharacterController controller;
    Stamina stamina;
    Health health;
    Transform cam;
    float verticalVelocity;

    float rollEndTime;
    float nextRollTime;
    Vector3 rollDirection;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        stamina = GetComponent<Stamina>();
        health = GetComponent<Health>();
        cam = Camera.main.transform;
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        // Read WASD
        float h = 0f;
        float v = 0f;
        if (kb.dKey.isPressed) h += 1f;
        if (kb.aKey.isPressed) h -= 1f;
        if (kb.wKey.isPressed) v += 1f;
        if (kb.sKey.isPressed) v -= 1f;

        // Make movement relative to the camera
        Vector3 forward = cam.forward;
        Vector3 right = cam.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 move = forward * v + right * h;
        if (move.magnitude > 1f) move.Normalize();

        bool isMoving = move.sqrMagnitude > 0.001f;

        // Start a roll: Left Ctrl, on the ground, off cooldown, enough stamina
        if (!IsRolling && kb.leftCtrlKey.wasPressedThisFrame
            && controller.isGrounded && Time.time >= nextRollTime
            && stamina.TryUse(rollStaminaCost))
        {
            StartRoll(move);
        }

        // While rolling, the roll controls movement and nothing else does
        if (IsRolling)
        {
            if (Time.time >= rollEndTime)
            {
                IsRolling = false;
            }
            else
            {
                ApplyGravity();
                Vector3 rollVelocity = rollDirection * rollSpeed + Vector3.up * verticalVelocity;
                controller.Move(rollVelocity * Time.deltaTime);
                return;
            }
        }

        // Turn the character to face the direction it moves
        if (isMoving)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        }

        // Sprint: Left Shift, only while moving and not exhausted. Drains stamina.
        bool sprinting = kb.leftShiftKey.isPressed && isMoving && stamina.CanSprint;
        if (sprinting)
        {
            stamina.Drain(stamina.sprintDrainPerSecond * Time.deltaTime);
        }
        float currentSpeed = sprinting ? sprintSpeed : walkSpeed;

        // Jump: Space, only on the ground, and costs stamina
        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        if (controller.isGrounded && kb.spaceKey.wasPressedThisFrame && stamina.TryUse(stamina.jumpCost))
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = move * currentSpeed + Vector3.up * verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
    }

    void StartRoll(Vector3 move)
    {
        // Roll the way you're moving, or the way you're facing if you're standing still
        Vector3 direction = move;
        if (direction.sqrMagnitude < 0.001f)
        {
            direction = transform.forward;
            direction.y = 0f;
        }
        direction.Normalize();

        rollDirection = direction;
        transform.rotation = Quaternion.LookRotation(direction);

        IsRolling = true;
        rollEndTime = Time.time + rollDuration;
        nextRollTime = Time.time + rollCooldown;

        health.GrantInvulnerability(rollInvulnerableTime);
    }

    void ApplyGravity()
    {
        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;
    }
}