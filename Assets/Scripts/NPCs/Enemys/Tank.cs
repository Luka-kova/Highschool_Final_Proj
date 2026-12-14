using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Tank : EnemyBase
{
    #region VARIABLES
    [Header("Movement")]
    [SerializeField] float speed = 2f;

    [Header("Attack Settings")]
    [SerializeField] float windUpTime;
    [SerializeField] float coolDownTime;
    [SerializeField] Vector2 attackSize;
    [SerializeField] Vector3 attackOffset;
    [SerializeField] IDamageable.AttackType attackType;
    [SerializeField] IDamageable.Faction faction;
    [SerializeField] float damage;
    private IDamageable.Damage damageInfo;
    private int lookingDir = 1;

    [Header("References")]
    private Rigidbody2D rb;
    [SerializeField] PlatformCollider currentPlatform;
    [SerializeField] Transform groundCheck;
    [SerializeField] BoxCollider2D playerColl;
    [SerializeField] LayerMask groundMask;
    [SerializeField] LayerMask platformMask;
    [SerializeField] Animator anim;
    [SerializeField] SpriteRenderer spriteRenderer;

    [Header("Checks")]
    private bool isPlayerOnPlatform;
    private bool playerInRange;
    [SerializeField] private bool isPlayerAlive = true;
    [SerializeField] float groundCheckDistance = 0.3f;
    [SerializeField] float wallCheckDistance = 0.75f;
    [SerializeField] float playerCheckDistance = 5f;


    [SerializeField] TrailRenderer tr;
    private bool canDash;
    private bool isDashing;
    [SerializeField] float dashingTime;
    [SerializeField] float dashingPower;
    [SerializeField] float gravityScale;
    [SerializeField] float dashCooldown;
    [SerializeField] int movementDir=1;
    Coroutine airbornDelay;
    #endregion

    #region STATE

    private enum State
    {
        Walking,
        Idle,
        Pursuing,
        Attacking,
        Dashing,
        Ariborn
    }

    [SerializeField] State currentState;

    private bool isGrounded;
    [SerializeField]private float moveDirX; // -1 or 1
    private Coroutine idleRoutine;
    private Coroutine isStuned;
    #endregion

    #region UNITY
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        canDash = true;
        gravityScale = rb.gravityScale;
        moveDirX = UnityEngine.Random.value < 0.5f ? -1f : 1f;
        SwitchState(State.Walking);
        InvokeRepeating(nameof(TryToIdle), 2f, 2f);
    }

    private void FixedUpdate()
    {
        lookingDir = moveDirX == 1 ? 1 : moveDirX == -1 ? -1 : lookingDir;
        spriteRenderer.flipX = moveDirX == 1 ? false : moveDirX == -1 ? true : spriteRenderer.flipX;
        anim.SetFloat("Speed", Math.Abs(rb.linearVelocityX));

        if (anim.GetBool("DashAttack"))
        {var collisions = Physics2D.OverlapBoxAll(transform.position + attackOffset * lookingDir, attackSize, 0f);
            foreach (Collider2D coll in collisions)
            {
                if (coll.gameObject.tag == "Player")
                {
                    movementDir = coll.transform.position.x >= transform.position.x ? 1 : -1;
                }
            }
        }

        UpdateGrounded();

        if (!isGrounded)
        {
            if (airbornDelay == null) airbornDelay = StartCoroutine(AirbornDelay(0.5f));
            Unsubscribe();
            return;
        }

        if (isStuned != null)
        {
            SwitchState(State.Idle);
            return;
        }

        switch (currentState)
        {
            case State.Walking:
                HandleWalking();
                break;

            case State.Idle:
                if(isGrounded) rb.linearVelocityX = 0f;
                break;

            case State.Pursuing:
                HandlePursue();
                break;
            case State.Attacking:
                return;
            case State.Dashing:
                DashingHitbox();
                return;
            case State.Ariborn:
                return;

        }

        if (currentPlatform == null && isGrounded)
        {
            FindCurrentPlatform();
        }

        if (isPlayerOnPlatform && isPlayerAlive)
        {
            TryToPursue();
        }
        else if (currentState == State.Pursuing)
        {
            playerInRange = false;
            SwitchState(State.Idle, false, 0.2f, 0.5f);
        }
    }

    private void OnDisable()
    {
        Unsubscribe();
    }
    #endregion

    #region AI LOGIC
    protected override void BeforeDeath()
    {
        Unsubscribe();
    }

    public override void OnPlayerDeath()
    {
        isPlayerAlive = false;
        playerDeathEvent.Unregister(this);
    }

    private void TryToIdle()
    {
        if (UnityEngine.Random.Range(0f, 1f) > 0.6f && currentState == State.Walking) SwitchState(State.Idle);
    }

    private void Move() => rb.linearVelocityX = moveDirX * speed;

    protected override void HandleDamage(IDamageable.Damage incommingDamage)
    {
        if (incommingDamage.faction != IDamageable.Faction.Enemy && eyeFrames == null)
        {
            health = Mathf.Clamp(health - incommingDamage.amount, 0f, health);
            SpawnParticles();
            anim.SetTrigger("Hurt");
        }
        eyeFrames = StartCoroutine(EyeFrames());
    }
    #endregion

    #region STATE LOGIC
    private void HandleWalking()
    {
        if (IsWallAhead() || IsLedgeAhead())
        {
            SwitchState(State.Idle, true, 1f, 1.5f);
            if (isGrounded) rb.linearVelocityX = 0f;

            return;
        }

        Move();
    }

    private void HandlePursue()
    {
        if (!IsInRange(
            transform.position,
            player.transform.position,
            (attackSize.x + playerColl.size.x) / 2 - 0.1f
            ))
        {
            if (player.transform.position.x > rb.position.x)
            {
                moveDirX = 1f;
            }
            else
            {
                moveDirX = -1f;
            }
        }
        else
        {
            moveDirX = 0f;
            SwitchState(State.Attacking);
        }

        Move();
    }

    private void HandleAirborn()
    {

        int i = 1000;
        while (!isGrounded && rb.linearVelocityY == 0f && i > 0)
        {
            if (rb.linearVelocityY == 0f)
            {
                if (IsLedgeAhead(1))
                {
                    rb.linearVelocityX = -1 * speed;
                    Debug.Log("ljevo pod");
                }
                else if (IsLedgeAhead(-1))
                {
                    rb.linearVelocityX = 1 * speed;
                    Debug.Log("desno pod");
                }
            }
            Debug.Log("airborn");
            i--;
        }
        SwitchState(State.Idle, false, 0.1f, 0.1f);
    }

    private void SwitchState(State newState, bool isForcedRotation = false, float idleMinTime = 1.5f, float idleMaxTime = 3f)
    {
        if (currentState == newState) return;

        StopIdleRoutine();

        currentState = newState;

        if (newState == State.Idle)
        {
            idleRoutine = StartCoroutine(IdleRoutine(isForcedRotation, idleMinTime, idleMaxTime));
        }

        if (newState == State.Attacking)
        {
            StartCoroutine(Attack());
        }
    }

    private void TryToPursue()
    {
        playerInRange = IsInRange(transform.position, player.transform.position, playerCheckDistance);

        if (playerInRange && currentState == State.Walking)
        {
            SwitchState(State.Pursuing);
        }
        else if (!playerInRange && (currentState == State.Pursuing || currentState == State.Attacking))
        {
            SwitchState(State.Idle, false, 0.2f, 0.5f);
        }
    }
    #endregion

    #region COROUTINES
    private IEnumerator IdleRoutine(bool isForced, float idleMinTime, float idleMaxTime)
    {
        if(isGrounded) rb.linearVelocityX = 0f;

        yield return new WaitForSeconds(UnityEngine.Random.Range(idleMinTime, idleMaxTime));

        if (isForced) FlipDirection();
        else ChooseRandomDirection();

        SwitchState(State.Walking);
    }

    private void StopIdleRoutine()
    {
        if (idleRoutine != null)
        {
            StopCoroutine(idleRoutine);
            idleRoutine = null;
        }
    }

    // placeholder for the real animation
    private IEnumerator Attack()
    {
        yield return new WaitForSeconds(windUpTime);
        anim.SetBool(UnityEngine.Random.Range(0f, 1f) >= 0.5f ? canDash ? "DashAttack" : "Attacking" : "Attacking", true);
    }

    public void DoAttack()
    {
        damageInfo.amount = damage;
        damageInfo.attackType = attackType;
        damageInfo.faction = faction;
        attackOffset.x = attackSize.x / 2;

        var collisions = Physics2D.OverlapBoxAll(transform.position + attackOffset * moveDirX, attackSize, 0f);
        foreach (Collider2D coll in collisions)
        {
            IDamageable target = coll.GetComponent<IDamageable>();
        
            if (target != null)
            {
                target.ApplyDamage(damageInfo);
            }
        }
    }

    public void DoDashAttack()
    {
        damageInfo.amount = damage;
        damageInfo.attackType = attackType;
        damageInfo.faction = faction;
        attackOffset.x = attackSize.x / 2;

        StartCoroutine(Dash());
    }

    public void FinishAttack()
    {
        anim.SetBool("Attacking", false);
        anim.SetBool("DashAttack", false);

        if (isPlayerAlive) SwitchState(State.Pursuing);

        tr.emitting = false;
        rb.gravityScale = gravityScale;
        DashCooldown();
        SwitchState(State.Idle, false, 0.25f, 0.5f);
        isStuned = isStuned != null ? StartCoroutine(StunedCoroutine(windUpTime / 2)) : isStuned;
    }

    private IEnumerator StunedCoroutine(float stunedTime)
    {
        yield return new WaitForSeconds(stunedTime);
        isStuned = null;
    }

    private IEnumerator Dash()
    {
        SwitchState(State.Dashing);

        rb.gravityScale = 0f;
        rb.linearVelocity = new Vector2(lookingDir * dashingPower, 0f);
        tr.emitting = true;
        yield return new WaitForSeconds(dashingTime);
    }

    private IEnumerator DashCooldown()
    {
        canDash = false;
        yield return new WaitForSeconds(1);
        canDash = true;
    }
    #endregion

    #region CHECKS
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
        Vector2 dir = new Vector2(moveDirX, 0);
        return Physics2D.Raycast(
            groundCheck.position,
            dir,
            wallCheckDistance,
            groundMask
        );
    }

    private bool IsLedgeAhead()
    {
        Vector2 offset = new Vector2(moveDirX * transform.lossyScale.x * 0.22f, 0);
        Vector2 origin = (Vector2)groundCheck.position + offset;

        return !Physics2D.Raycast(
            origin,
            Vector2.down,
            groundCheckDistance,
            groundMask
        );
    }

    private bool IsLedgeAhead(int direction)
    {
        Vector2 offset = new Vector2(direction * transform.lossyScale.x * 0.22f, 0);
        Vector2 origin = (Vector2)groundCheck.position + offset;

        return !Physics2D.Raycast(
            origin,
            Vector2.down,
            groundCheckDistance,
            groundMask
        );
    }

    private void FindCurrentPlatform()
    {
        try
        {
            currentPlatform = Physics2D.OverlapBox(
                transform.position,
                new Vector2(0.25f, 0.25f),
                0f,
                platformMask
            ).GetComponent<PlatformCollider>();
        }
        catch
        {
            if (currentPlatform == null) return;
        }

        currentPlatform.OnPlayerEnter += SetIsPlayerOnPlatform;
        currentPlatform.OnPlayerExit += SetIsPlayerOnPlatform;

        isPlayerOnPlatform = currentPlatform.isPlayerOnPlatform;
    }

    private bool IsInRange(Vector2 origin, Vector2 target, float range)
    {
        if (origin == null || target == null) return false;

        return Mathf.Pow(target.x - origin.x, 2) + Mathf.Pow(target.y - origin.y, 2) <= Mathf.Pow(range, 2);
    }
    #endregion

    #region HELPERS
    private void FlipDirection()
    {
        moveDirX *= -1f;
    }

    private void ChooseRandomDirection()
    {
        float randFloat = UnityEngine.Random.Range(-1f, 1f);
        moveDirX = randFloat < 0f ? -1f : 1f;
    }

    public void SetIsPlayerOnPlatform(bool isPlayerOnPlatform)
    {
        this.isPlayerOnPlatform = isPlayerOnPlatform;
    }

    private void Unsubscribe()
    {
        if (currentPlatform != null)
        {
            currentPlatform.OnPlayerEnter -= SetIsPlayerOnPlatform;
            currentPlatform.OnPlayerExit -= SetIsPlayerOnPlatform;
            currentPlatform = null;
        }

        SetIsPlayerOnPlatform(false);
    }

    public void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position + attackOffset * lookingDir, attackSize);
    }

    private void DashingHitbox()
    {
        var collisions = Physics2D.OverlapBoxAll(transform.position * lookingDir, attackSize, 0f);
        foreach (Collider2D coll in collisions)
        {
            IDamageable target = coll.GetComponent<IDamageable>();

            if (target != null)
            {
                target.ApplyDamage(damageInfo);
            }
        }
    }

    private IEnumerator AirbornDelay(float time, Action taskToRun = null, Coroutine coroutine = null)
    {
        SwitchState(State.Ariborn);
        yield return new WaitForSeconds(time);
        airbornDelay = null;
        HandleAirborn();
    }
    #endregion
}
