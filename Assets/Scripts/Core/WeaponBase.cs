using System.Collections;
using UnityEngine;

public abstract class WeaponBase : MonoBehaviour
{
    public Animator playerAnim;

    [Header("Identity")]
    [SerializeField] Sprite weaponIcon;
    [SerializeField] string weaponID; // Set this in the inspector (e.g., "Sword_01")
    public string WeaponID => weaponID;

    [Header("Weapon Stats")]
    [SerializeField] string weaponName;
    [SerializeField] string weaponType;
    [SerializeField] int damage;
    [SerializeField] float attackSpeed;
    [SerializeField] bool canAttack = true;

    public string WeaponName => weaponName;
    public string WeaponType => weaponType;
    public int Damage => damage;
    public float AttackSpeed => attackSpeed;
    public bool CanAttack => canAttack;

    public Sprite WeaponIcon => weaponIcon;

    [Header("Item Instance")]
    public GameObject weaponItemPrefab;

    public abstract void LightAttack();

    public IEnumerator Cooldown(float cooldownTime)
    {
        canAttack = false;
        yield return new WaitForSeconds(cooldownTime);
        canAttack = true;
    }
    public void Start()
    {
        playerAnim = GetComponentInParent<Animator>();
    }
}
