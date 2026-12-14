
using UnityEngine;

public interface IMovementModule
{
    void Tick();
    void SetMoveDirection(float dir);

    bool IsGrounded {  get; }
    bool CanMoveForward { get; }
}

public class GroundMovementModule : IMovementModule
{
    private float moveDir;
    private Rigidbody2D rb;
    private bool isGrounded;
    private float speed;
    private float wallCheckDistance;
    private float groundCheckDistance;
    private Transform groundCheck;
    private LayerMask groundMask;

    public bool IsGrounded => isGrounded;
    public bool CanMoveForward => CanWalk();

    public GroundMovementModule(
        Rigidbody2D rb, float speed, 
        float wallCheckDistance, float groundCheckDistance, 
        Transform groundCheck, LayerMask groundMask
        )
    {
        this.rb = rb;
        this.speed = speed;
        this.groundCheck = groundCheck;
        this.wallCheckDistance = wallCheckDistance;
        this.groundCheckDistance = groundCheckDistance;
        this.groundMask = groundMask;
    }

    public void Tick()
    {
        UpdateGrounded();

        Debug.Log(IsGrounded);

        if (CanMoveForward && moveDir != 0) Move();
    }

    public void SetMoveDirection(float dir) => moveDir = dir;

    private void UpdateGrounded()
    {
        isGrounded = Physics2D.Raycast(
            groundCheck.position,
            Vector2.down,
            groundCheckDistance,
            groundMask
        );
    }

    private bool IsWallAhead()
    {
        Vector2 dir = new Vector2(moveDir, 0);
        return Physics2D.Raycast(
            groundCheck.position,
            dir,
            wallCheckDistance,
            groundMask
        );
    }

    private bool IsLedgeAhead()
    {
        Vector2 offset = new Vector2(moveDir * 0.6f, 0);
        Vector2 origin = (Vector2)groundCheck.position + offset;

        return !Physics2D.Raycast(
            origin,
            Vector2.down,
            groundCheckDistance,
            groundMask
        );
    }

    private void Move() => rb.linearVelocityX = moveDir * speed;

    private bool CanWalk()
    {
        if (IsWallAhead() || IsLedgeAhead())
        {
            return false;
        }

        return true;
    }

    public void StopMoving() => rb.linearVelocityX = 0f;
}
