using UnityEngine;
using UnityEngine.InputSystem;

public class Test : WeaponBase
{

    [SerializeField] IDamageable.AttackType attackType;
    [SerializeField] IDamageable.Faction faction;
    private IDamageable.Damage damageInfo;
    [SerializeField] Vector2 size;
    [SerializeField] PlayerData playerData;
    [SerializeField] PlayerDataSO playerDataSO;

    private void Awake()
    {
        damageInfo.amount = (Damage + playerDataSO.additionalDamage) * playerDataSO.additionalDamagePerc;
        damageInfo.attackType = attackType;
        damageInfo.faction = faction;

        playerData = GetComponentInParent<PlayerData>();
    }

    public override void LightAttack()
    {
        playerAnim = GetComponentInParent<Animator>();
        //Debug.Log(playerAnim + " <- player animator");

        damageInfo.amount = (Damage + playerDataSO.additionalDamage) * playerDataSO.additionalDamagePerc;
        damageInfo.attackType = attackType;
        damageInfo.faction = faction;

        if (CanAttack)
        {
            playerAnim.SetBool("IsAttacking", true);
            Vector2 pos = new Vector2(transform.position.x + size.x/2 * playerData.direction, transform.position.y);

            var collisions = Physics2D.OverlapBoxAll(pos, size, 0f);
            foreach (Collider2D coll in collisions)
            {
                IDamageable target = coll.GetComponent<IDamageable>();

                if (target != null)
                {
                    target.ApplyDamage(damageInfo);
                }
            }

            Debug.Log("Swing Sword! Damage: " + damageInfo.amount);
            StartCoroutine(Cooldown(1 / AttackSpeed));
        }
    }
    /*
    public void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Vector2 pos = new Vector2(transform.position.x + size.x / 2 * playerData.direction, transform.position.y);
        Gizmos.DrawWireCube(pos, size);
    }*/
}
