using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss_1 : MonoBehaviour, IDamageable, IPlayerDeathListener
{
    #region VARIABLES
    [Header("Movement")]
    [SerializeField] float speed = 2f;

    [Header("Attack Settings")]
    [SerializeField] float windUpTime = 1.5f;
    [SerializeField] float coolDownTime = 1f;
    [SerializeField] float timeBetweenAttacks = 2f;
    [SerializeField] float attackPhaseInterval = 8f;   // how often boss enters attack state
    [SerializeField] int attacksPerPhase = 3;        // how many lasers before going back to walking
    [SerializeField] Vector2 attackSize;
    [SerializeField] Vector3 attackOffset;
    [SerializeField] IDamageable.AttackType attackType;
    [SerializeField] IDamageable.Faction faction;
    [SerializeField] float damage;
    [SerializeField] float minTimeBetweenPhases;
    private Coroutine Resting;
    private IDamageable.Damage damageInfo;

    [Header("Arena")]
    [SerializeField] GameObject topLeftArena;
    [SerializeField] GameObject bottomRightArena;
    [SerializeField] GameObject AttackToSpawn;
    [SerializeField] int spawnPointsHorizontal = 12;   // points along top/bottom
    [SerializeField] int spawnPointsVertical = 5;   // points along left/right
    [Range(0.2f, 0.8f)]
    [SerializeField] float gapRatio = 0.4f;            // fraction of a side left open (safe gaps)

    [Header("References")]
    private Rigidbody2D rb;
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] BoxCollider2D playerColl;
    [SerializeField] LayerMask groundMask;
    [SerializeField] Animator anim;
    [SerializeField] ParticleSystem particleSys;
    private ParticleSystem particleSysInstance;

    [Header("Checks")]
    [SerializeField] private bool isPlayerAlive = true;
    [SerializeField] float wallCheckDistance = 0.75f;
    [SerializeField] float offsetWallCheck = 1.7f;

    [Header("Base")]
    [SerializeField] protected float health;
    [SerializeField] protected PlayerDeathEvent playerDeathEvent;
    [SerializeField] protected GameObject player;
    #endregion

    #region STATE
    private enum State { Walking, Attacking }

    [SerializeField] State currentState;

    private float moveDirX;
    private Coroutine attackPhaseCoroutine;
    #endregion

    #region SPAWN POINT DATA
    public enum Side { Bottom, Right, Top, Left }

    private struct SpawnPoint
    {
        public Vector2 position;
        public Quaternion rotation; // faces inward
        public Side side;
    }

    private SpawnPoint[] allSpawnPoints;
    #endregion

    #region UNITY
    private void OnEnable() => playerDeathEvent.Register(this);
    private void OnDisable() => playerDeathEvent.Unregister(this);

    private void Awake() => rb = GetComponent<Rigidbody2D>();

    private void Start()
    {
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        moveDirX = Random.value < 0.5f ? -1f : 1f;

        allSpawnPoints = GenerateSpawnPoints();

        SwitchState(State.Walking);

        // Start the repeating attack phase timer
        InvokeRepeating(nameof(TriggerAttackPhase), attackPhaseInterval, attackPhaseInterval);
    }

    private void Update()
    {
        if (health <= 0)
        {
            BeforeDeath();
            playerDeathEvent.Unregister(this);
            Destroy(gameObject);
        }
    }

    public virtual void OnPlayerDeath() => playerDeathEvent.Unregister(this);
    protected virtual void BeforeDeath() 
    {
        damageInfo.amount = damage;
        damageInfo.attackType = attackType;
        damageInfo.faction = faction;
        player.GetComponent<IDamageable>().ApplyDamage(damageInfo);

    }

    void IDamageable.ApplyDamage(IDamageable.Damage incommingDamage) => HandleDamage(incommingDamage);

    protected virtual void HandleDamage(IDamageable.Damage incommingDamage)
    {
        if (incommingDamage.faction == IDamageable.Faction.Player && currentState == State.Walking)
        { 
            health = Mathf.Clamp(health - incommingDamage.amount, 0f, health);
            anim.SetTrigger("Hurt");
            SpawnParticles();
        }
    }

    protected void SpawnParticles()
    {
        particleSysInstance = Instantiate(particleSys, transform.position, Quaternion.identity);
    }
    #endregion

    #region BEHAVIOR
    private void FixedUpdate()
    {
        spriteRenderer.flipX = moveDirX == -1;

        if (currentState == State.Walking) Move();
    }

    private void Move()
    {
        rb.linearVelocityX = moveDirX * speed;
        if (IsWallAhead()) moveDirX *= -1f;
    }

    private void TriggerAttackPhase()
    {
        if (Resting != null) return;
        if (currentState == State.Attacking) return;
        if (attackPhaseCoroutine != null) StopCoroutine(attackPhaseCoroutine);
        attackPhaseCoroutine = StartCoroutine(AttackPhase());
    }
    #endregion

    #region ATTACK PHASE

    private IEnumerator AttackPhase()
    {
        SwitchState(State.Attacking);
        anim.SetBool("Attacking", true);
        rb.linearVelocityX = 0f;

        for (int i = 0; i < attacksPerPhase; i++)
        {
            // Wind up — telegraph to the player
            yield return new WaitForSeconds(windUpTime);

            DoAttack();

            yield return new WaitForSeconds(timeBetweenAttacks);
        }

        yield return new WaitForSeconds(coolDownTime);
        anim.SetBool("Attacking", false);
        Resting = StartCoroutine(BetweenAttackPhaseRest());
        SwitchState(State.Walking);
    }

    private IEnumerator BetweenAttackPhaseRest()
    {
        yield return new WaitForSeconds(minTimeBetweenPhases);
        Resting = null;
    }

    private void DoAttack()
    {
        int pattern = Random.Range(0, 4);

        switch (pattern)
        {
            case 0: SpawnOnSide(RandomSide()); break;                        // one random side
            case 1: SpawnOnOppositeSides(RandomSide()); break;               // two opposite sides
            case 2: SpawnOnSide(RandomSide()); break;                        // can add more variety later
            case 3: SpawnOnAdjacentSides(RandomSide()); break;               // two adjacent sides
        }
    }

    // Spawn lasers across one side with gaps left open
    private void SpawnOnSide(Side side)
    {
        List<SpawnPoint> pts = GetPointsForSide(side);
        SpawnWithGaps(pts);
    }

    // Spawn lasers across two adjacent sides with gaps left open
    private void SpawnOnAdjacentSides(Side side)
    {
        // Pick the clockwise neighbor
        Side adjacent = (Side)(((int)side + 1) % 4);

        List<SpawnPoint> pts = GetPointsForSide(side);
        pts.AddRange(GetPointsForSide(adjacent));
        SpawnWithGaps(pts);
    }

    private void SpawnOnOppositeSides(Side side)
    {
        // Pick the opposite side
        Side opposite = (Side)(((int)side + 2) % 4);

        List<SpawnPoint> pts = GetPointsForSide(side);
        pts.AddRange(GetPointsForSide(opposite));
        SpawnWithGaps(pts);
    }

    // Takes a list of points, removes gapRatio of them randomly, spawns lasers on the rest
    private void SpawnWithGaps(List<SpawnPoint> pts)
    {
        // Shuffle so gaps are random positions
        for (int i = pts.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (pts[i], pts[j]) = (pts[j], pts[i]);
        }

        int spawnCount = Mathf.RoundToInt(pts.Count * (1f - gapRatio));
        spawnCount = Mathf.Max(1, spawnCount);
        for (int i = 0; i < spawnCount; i++)
        {
            var spawned = Instantiate(AttackToSpawn, pts[i].position, pts[i].rotation);
            spawned.SetActive(true);
        }
    }

    #endregion

    #region SPAWN POINT GENERATION

    private SpawnPoint[] GenerateSpawnPoints()
    {
        Vector2 a = topLeftArena.transform.position;
        Vector2 b = bottomRightArena.transform.position;

        Vector2 BL = new Vector2(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y));
        Vector2 BR = new Vector2(Mathf.Max(a.x, b.x), Mathf.Min(a.y, b.y));
        Vector2 TL = new Vector2(Mathf.Min(a.x, b.x), Mathf.Max(a.y, b.y));
        Vector2 TR = new Vector2(Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));

        int total = spawnPointsHorizontal * 2 + spawnPointsVertical * 2;
        SpawnPoint[] points = new SpawnPoint[total];
        int index = 0;

        // Bottom — lasers shoot UP
        for (int i = 0; i < spawnPointsHorizontal; i++)
        {
            float t = (float)i / spawnPointsHorizontal;
            points[index++] = new SpawnPoint
            {
                position = Vector2.Lerp(BL, BR, t),
                rotation = Quaternion.Euler(0f, 0f, 90f),
                side = Side.Bottom
            };
        }

        // Right — lasers shoot LEFT
        for (int i = 0; i < spawnPointsVertical; i++)
        {
            float t = (float)i / spawnPointsVertical;
            points[index++] = new SpawnPoint
            {
                position = Vector2.Lerp(BR, TR, t),
                rotation = Quaternion.Euler(0f, 0f, 180f),
                side = Side.Right
            };
        }

        // Top — lasers shoot DOWN
        for (int i = 0; i < spawnPointsHorizontal; i++)
        {
            float t = (float)i / spawnPointsHorizontal;
            points[index++] = new SpawnPoint
            {
                position = Vector2.Lerp(TR, TL, t),
                rotation = Quaternion.Euler(0f, 0f, 270f),
                side = Side.Top
            };
        }

        // Left — lasers shoot RIGHT
        for (int i = 0; i < spawnPointsVertical; i++)
        {
            float t = (float)i / spawnPointsVertical;
            points[index++] = new SpawnPoint
            {
                position = Vector2.Lerp(TL, BL, t),
                rotation = Quaternion.Euler(0f, 0f, 0f),
                side = Side.Left
            };
        }

        return points;
    }

    private List<SpawnPoint> GetPointsForSide(Side side)
    {
        List<SpawnPoint> result = new();
        foreach (var sp in allSpawnPoints)
            if (sp.side == side) result.Add(sp);
        return result;
    }

    private Side RandomSide() => (Side)Random.Range(0, 4);

    #endregion

    #region HELPERS
    private void SwitchState(State newState)
    {
        if (currentState == newState) return;
        currentState = newState;
        if (!isPlayerAlive)
        {
            currentState = State.Walking;
            CancelInvoke(nameof(TriggerAttackPhase));
        }
    }

    private bool IsWallAhead()
    {
        Vector2 dir = new Vector2(moveDirX, 0);
        return Physics2D.Raycast(
            new Vector2(transform.position.x, transform.position.y + offsetWallCheck),
            dir, wallCheckDistance, groundMask
        );
    }

    void OnDrawGizmos()
    {
        if (topLeftArena == null || bottomRightArena == null) return;

        var pts = GenerateSpawnPoints();
        foreach (var sp in pts)
        {
            Gizmos.color = sp.side switch
            {
                Side.Bottom => Color.blue,
                Side.Top => Color.red,
                Side.Left => Color.green,
                Side.Right => Color.yellow,
                _ => Color.white
            };
            Gizmos.DrawWireSphere(sp.position, 0.15f);

            Gizmos.color = Color.white;
            //Gizmos.DrawLine(sp.position, sp.position + (Vector3)(sp.rotation * Vector2.right) * 0.4f);
        }
    }
    #endregion
}