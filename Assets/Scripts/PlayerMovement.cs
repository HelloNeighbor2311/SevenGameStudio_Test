using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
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
    private bool grounded;
    private Vector2 moveInput;

    private Vector3 moveDirection;

    private Rigidbody rb;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }
    private void Update()
    {
        grounded = Physics.Raycast(transform.position, Vector3.down, 0.2f, whatIsGround);
        MyInput();
        SpeedControl();
        //handle drag
        if(grounded) rb.drag = groundDrag;
        else rb.drag = 0;
    }
    private void FixedUpdate()
    {
        MovePlayer();
        if (!grounded && rb.useGravity)
            rb.AddForce(Physics.gravity * (airGravityMultiplier - 1f), ForceMode.Acceleration);
    }
    private void MyInput()
    {
        moveInput = PlayerInput.Instance.Move;
        if(PlayerInput.Instance.JumpHold && readyToJump && grounded)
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
        //reset y velocity
        rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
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
