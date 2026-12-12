using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public event Action OnGameOver;
    [Header("References")]
    [Header("Movement")]
    public float movementSpeed;
    public float groundDrag;
    public Transform orientation;
    public float jumpForce;
    public float jumpCooldown;
    [Min(1f), Tooltip("Gravity multiplier while airborne. Higher values make jumps lower and shorter.")]
    public float airGravityMultiplier = 2.5f;
    public float airMultiplier;
    bool readyToJump = true;

    [Header("Ground Check")]
    public float playerHeight;
    public LayerMask whatIsGround;
    public LayerMask deadZone;
    private bool grounded;
    public bool IsJumping { get; private set; }
    private Vector2 moveInput;

    private Vector3 moveDirection;
    private float idleTimer;
    private float idleQuitTime = 5f;
    private float idleVelocityThreshold = 0.05f;

    private Rigidbody rb;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }
    private void Update()
    {
        grounded = !IsJumping && Physics.Raycast(transform.position, Vector3.down, 0.2f, whatIsGround);
        if(Physics.Raycast(transform.position, Vector3.down, 0.2f, deadZone) == true)
        {
            OnGameOver?.Invoke();
        }
        MyInput();
        SpeedControl();
        //handle drag
        if(grounded) rb.drag = groundDrag;
        else rb.drag = 0;
        CheckRageQuit();
    }
    private void CheckRageQuit()
    {
    if (rb.velocity.sqrMagnitude > idleVelocityThreshold * idleVelocityThreshold)
    {
        idleTimer = 0f;
        return;
    }
    idleTimer += Time.deltaTime;
    if (idleTimer >= idleQuitTime) OnGameOver?.Invoke();
    }
    private void FixedUpdate()
    {
        MovePlayer();
        if (!grounded && rb.useGravity)
            rb.AddForce(Physics.gravity * (airGravityMultiplier - 1f), ForceMode.Acceleration);
    }
    private void MyInput()
    {
        moveInput = PlayerInputReader.Instance.Move;
        if (PlayerInputReader.Instance.JumpPressed && readyToJump && grounded)
        {
            readyToJump = false;
            HandleJump();
            Invoke(nameof(ResetJump), jumpCooldown);
        }
    }
    private void MovePlayer()
    {
        //calculate movement direction
        moveDirection = orientation.forward * moveInput.y + orientation.right * moveInput.x;

        //on ground
        if(grounded)
            rb.AddForce(moveDirection.normalized*movementSpeed*10f, ForceMode.Force);
        else if(!grounded)
            rb.AddForce(moveDirection.normalized*movementSpeed*10f*airMultiplier, ForceMode.Force);
    }
    private void SpeedControl()
    {
        Vector3 flatVel = new Vector3(rb.velocity.x,0f,rb.velocity.z);
        //limit velocity if needed
        if (flatVel.magnitude > movementSpeed)
        {
            Vector3 limitedVel = flatVel.normalized * movementSpeed;
            rb.velocity = new Vector3(limitedVel.x, rb.velocity.y, limitedVel.z);
        }
    }
    private void HandleJump()
    {
        IsJumping = true;
        grounded = false;
        //reset y velocity
        rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
    }

    private void OnCollisionEnter(Collision collision) => CheckLanding(collision);
    private void OnCollisionStay(Collision collision) => CheckLanding(collision);

    private void CheckLanding(Collision collision)
    {
        if (!IsJumping || (whatIsGround.value & (1 << collision.gameObject.layer)) == 0)
            return;

        for (int i = 0; i < collision.contactCount; i++)
        {
            ContactPoint contact = collision.GetContact(i);
            if (contact.normal.y < 0.5f)
                continue;

            // Ignore floor contacts that persist for the first physics step of takeoff.
            Vector3 groundVelocity = collision.rigidbody ? collision.rigidbody.GetPointVelocity(contact.point) : Vector3.zero;
            if (Vector3.Dot(rb.GetPointVelocity(contact.point) - groundVelocity, contact.normal) <= 0.1f)
            {
                IsJumping = false;
                return;
            }
        }
    }

    private void ResetJump()
    {
        readyToJump = true;
    }
    public bool IsMoving()
    {
        return moveInput != Vector2.zero;
    }
}
