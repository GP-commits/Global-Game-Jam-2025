using UnityEngine;
using System.Collections;

public class CubeController2D : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpForce = 14f;
    public float forwardBoostOnJump = 3f;

    [Header("Wall Jump")]
    public float wallSlideSpeed = 1.5f;
    public float wallJumpX = 12f;
    public float wallJumpY = 16f;
    public float wallInputLock = 0.15f;

    [Header("Dash")]
    public float dashForce = 20f;
    public float dashCooldown = 0.4f;

    [Header("Teleport")]
    public float teleportDistance = 0.5f;
    public float teleportCooldown = 0.5f;

    [Header("Checks")]
    public Transform groundCheck;
    public Transform wallCheckLeft;
    public Transform wallCheckRight;
    public float checkRadius = 0.2f;
    public LayerMask groundLayer;
    public LayerMask wallLayer;

    Rigidbody2D rb;
    float moveInput;
    bool isGrounded;
    bool onLeftWall;
    bool onRightWall;

    float wallLockCounter;
    bool canDash = true;
    bool canTeleport = true;
    int facingDir = 1;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        if (moveInput != 0)
            facingDir = (int)Mathf.Sign(moveInput);

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);
        onLeftWall = Physics2D.OverlapCircle(wallCheckLeft.position, checkRadius, wallLayer);
        onRightWall = Physics2D.OverlapCircle(wallCheckRight.position, checkRadius, wallLayer);

 
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x + forwardBoostOnJump, jumpForce);
        }


        if (Input.GetKeyDown(KeyCode.Space) && !isGrounded && (onLeftWall || onRightWall))
        {
            int dir = onLeftWall ? 1 : -1;
            rb.linearVelocity = new Vector2(dir * wallJumpX, wallJumpY);
            wallLockCounter = wallInputLock;
            facingDir = dir;
        }

      
        if (Input.GetKeyDown(KeyCode.LeftControl) && canDash)
        {
            StartCoroutine(Dash());
        }

      
        if (Input.GetKeyDown(KeyCode.LeftShift) && canTeleport)
        {
            StartCoroutine(TeleportBack());
        }
    }

    void FixedUpdate()
    {
        if (wallLockCounter > 0)
        {
            wallLockCounter -= Time.fixedDeltaTime;
        }
        else
        {
            rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
        }

        // WALL SLIDE
        if (!isGrounded && rb.linearVelocity.y < 0 && (onLeftWall || onRightWall))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, -wallSlideSpeed);
        }
    }

    IEnumerator Dash()
    {
        canDash = false;
        rb.linearVelocity = new Vector2(dashForce, rb.linearVelocity.y);
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    IEnumerator TeleportBack()
    {
        canTeleport = false;
        transform.position += Vector3.left * facingDir * teleportDistance;
        yield return new WaitForSeconds(teleportCooldown);
        canTeleport = true;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, checkRadius);
        }
        if (wallCheckLeft)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(wallCheckLeft.position, checkRadius);
        }
        if (wallCheckRight)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(wallCheckRight.position, checkRadius);
        }
    }
}
