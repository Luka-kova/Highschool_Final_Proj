using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.HID;
using UnityEngine.InputSystem.Utilities;

public class PlayerMovement : MonoBehaviour
{
    #region VARIABLES
    [Header("Player Component References")]
    [SerializeField] Rigidbody2D rb;
    [SerializeField] SpriteRenderer rbSprite;
    [SerializeField] TrailRenderer tr;
    [SerializeField] PlayerData playerData;
    [SerializeField] LayerMask playerLayer;
    [SerializeField] Animator anim;
    [SerializeField] BoxCollider2D playerCol;

    [Header("Physics Settings")]
    [SerializeField] float gravity;
    [SerializeField] float gravityScale;

    [Header("Player Settings")]
    [SerializeField] float speed;
    [SerializeField] float jumpingPower;
    [SerializeField] float coyoteTime;
    [SerializeField] float maxFallSpeed;
    [SerializeField] float dashingPower;
    [SerializeField] float dashCooldown;
    [SerializeField] float dashingTime;
    [SerializeField] int dashCount;

    [Header("Grounding")]
    [SerializeField] LayerMask groundLayer;
    [SerializeField] Transform groundCheck;
    [SerializeField] float groundCheckOffset;

    private float horizontal;
    private float vertical;
    private float coyoteTimeCounter;
    private bool doubleJump;
    private bool isDashing;
    private bool canDash;
    Coroutine droppingDown;
    Coroutine C_dashWindow;
    #endregion

    private void Start()
    {
        canDash = true;
        isDashing = false;
    }

    private void FixedUpdate()
    {
        if(isDashing)
        {
            return;
        }

        if (IsGrounded())
        {
            coyoteTimeCounter = coyoteTime;
            doubleJump = true;
        }
        else if (coyoteTimeCounter > -1f)
        {
            coyoteTimeCounter -= Time.deltaTime;
        }

        if (rb.linearVelocityX < 0f)
        {
            rbSprite.flipX = true;
            playerData.direction = -1;
            playerCol.offset = new Vector2(-0.08f, 0f);
        }
        else if(rb.linearVelocityX > 0f)
        {
            rbSprite.flipX = false;
            playerData.direction = 1;
            playerCol.offset = new Vector2(0.06f, 0f);
        }

            rb.linearVelocity = new Vector2(horizontal * speed, rb.linearVelocity.y);

        anim.SetFloat("Speed", Math.Abs(rb.linearVelocityX));
        anim.SetFloat("FallingSpeed", rb.linearVelocityY);

        if (rb.linearVelocity.y < 0)
        {
            rb.gravityScale = gravity * gravityScale;
        }
        else
        {
            rb.gravityScale = gravity;
        }

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Max(rb.linearVelocity.y, -maxFallSpeed));
    }

    #region PLAYER_CONTROLS
    public void Move(InputAction.CallbackContext context)
    {
        horizontal = context.ReadValue<Vector2>().x;
        vertical = context.ReadValue<Vector2>().y;
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if(context.performed && vertical < -0.5f && IsGrounded())
        {
            if (droppingDown == null) droppingDown = StartCoroutine(DropDownThroughPlatform());
        }
        else if(context.performed && coyoteTimeCounter > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpingPower);
            anim.SetTrigger("Jump");
            coyoteTimeCounter = -1f;
        }
        else if(context.performed && doubleJump)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpingPower);
            anim.SetTrigger("Jump");
            doubleJump = false;
        }
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCapsule(new Vector2(transform.position.x, transform.position.y - groundCheckOffset), new Vector2(0.9f, 0.1f), CapsuleDirection2D.Horizontal, 0, groundLayer) && Math.Abs(rb.linearVelocityY) < 4f;
    }

    public void StartDash(InputAction.CallbackContext context)
    {
        if(context.performed && dashCount > 0 && canDash)
        {
            if (rb.linearVelocity.x != 0f) StartCoroutine(Dash());
        }
    }

    public void DropDown(InputAction.CallbackContext context)
    {
        if(droppingDown == null) droppingDown = StartCoroutine(DropDownThroughPlatform());
    }

    private IEnumerator Dash()
    {
        dashCount --;
        isDashing = true;
        if (C_dashWindow == null && dashCount > 0)
        {
            C_dashWindow = StartCoroutine(Timer(0.5f));
        }
        else if (dashCount > 0)
        {
            C_dashWindow = null;
            C_dashWindow = StartCoroutine(Timer(0.5f, DashCooldown()));
        }
        anim.SetTrigger("Dash");
        playerData.eyeFrames = playerData.StartCoroutine(playerData.EyeFrames(0.5f));
        rb.gravityScale = 0f;
        rb.linearVelocity = new Vector2(Mathf.Sign(rb.linearVelocity.x) * dashingPower, 0f);
        tr.emitting = true;
        yield return new WaitForSeconds(dashingTime);
        tr.emitting = false;
        rb.gravityScale = gravityScale;
        isDashing = false;
        yield return new WaitForSeconds(dashCooldown);
        dashCount ++;
    }

    private IEnumerator DashCooldown()
    {
        C_dashWindow = null;
        canDash = false;
        yield return new WaitForSeconds(1);
        canDash = true;
    }

    private IEnumerator Timer(float time, Action taskToRun = null)
    {
        yield return new WaitForSeconds(time);
        taskToRun?.Invoke();
    }

    private IEnumerator Timer(float time, IEnumerator coroutine)
    {
        yield return new WaitForSeconds(time);
        if (coroutine != null)
        {
            StartCoroutine(coroutine);
        }
    }

    private IEnumerator DropDownThroughPlatform()
    {
        RaycastHit2D hit = Physics2D.Raycast(new Vector2(transform.position.x, transform.position.y - groundCheckOffset), Vector2.down, 0.3f, groundLayer);

        if (hit.collider != null && hit.collider.CompareTag("TwoWayPlatform"))
        {
            PlatformEffector2D effector = hit.collider.GetComponent<PlatformEffector2D>();

            if (effector != null)
            {
                LayerMask originalMask = effector.colliderMask;

                effector.colliderMask &= ~(1 << gameObject.layer);

                yield return new WaitForSeconds(0.8f);

                effector.colliderMask = originalMask;
            }
        }

        droppingDown = null;
    }
    #endregion

    public void StopAttackingEvent()
    {
        anim.SetBool("IsAttacking", false);
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawRay(new Vector2(transform.position.x, transform.position.y - groundCheckOffset), new Vector2(0.9f, 0.1f));
    }
}
