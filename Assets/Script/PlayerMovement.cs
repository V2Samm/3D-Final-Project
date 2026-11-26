using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
[Header("References")]
public Animator anim;
public Transform groundCheck;
[Header("Movement Settings")]
[SerializeField] private float moveSpeed = 3f;
[SerializeField] private float jumpForce = 5f;

public bool isGrounded;
private Rigidbody rb;
// Input states
private Vector2 moveInput;
private bool jumpPressed;
private void Start()
{
    rb = GetComponent<Rigidbody>();
    if (anim == null)
    anim = GetComponent<Animator>();
}
private void Update()
{
    ReadInput();
    UpdateAnimatorParameters();
    UpdateJumpAnimation();
    if (jumpPressed == false)
    {
        isGrounded = true;
    }
}
private void FixedUpdate()
{
    Move();
    Jump();
}
private void ReadInput()
{
    moveInput = Vector2.zero;
// Vertical movement (W/S + Up/Down arrows)
    if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
        moveInput.y += 1;
    if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
        moveInput.y -= 1;
// Horizontal movement (A/D + Left/Right arrows)
    if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
        moveInput.x -= 1;
    if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
        moveInput.x += 1;
        moveInput = Vector2.ClampMagnitude(moveInput, 1f);
// Jump input (spacebar) - Use ||= to ensure press events detected in Update are not missed
    if (Keyboard.current.spaceKey.wasPressedThisFrame)
    {
    jumpPressed = true;
    }
}
private void Move()
{
    Vector3 move = (transform.forward * moveInput.y + transform.right *
    moveInput.x).normalized;
    Vector3 newPosition = rb.position + move * moveSpeed *
    Time.fixedDeltaTime;
    rb.MovePosition(newPosition);
}
private void Jump()
{
        if (jumpPressed && isGrounded)
    {
        // Reset vertical velocity for consistent jump height
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f,
        rb.linearVelocity.z);
        // Apply jump force
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        // Reset the input only after the physical jump has actually been executed
        jumpPressed = false;
        isGrounded =  false;
    }
}
private void UpdateAnimatorParameters()
{
    float smoothTime = 0.1f;
    anim.SetFloat("vertical", moveInput.y, smoothTime, Time.deltaTime);
    anim.SetFloat("horizontal", moveInput.x, smoothTime, Time.deltaTime);
}
private void UpdateJumpAnimation()
    {
        // Trigger jump animation when moving upward
        anim.SetBool("jump", rb.linearVelocity.y > 0.8f);
    }
}
