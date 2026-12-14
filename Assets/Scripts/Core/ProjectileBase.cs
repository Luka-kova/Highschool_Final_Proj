using UnityEngine;

public class ProjectileBase : MonoBehaviour
{
    [Header("Weapon Stats")]
    private IDamageable.Damage damageInfo;
    public GameObject target { get; private set; }
    public int moveDir = 0;

    [Header("References")]
    [SerializeField] BoxCollider2D coll;
    [SerializeField] LayerMask[] layerMask;

    private void Update()
    {
        Movement();
    }

    public void SetupProjectile(IDamageable.Damage damageInfo, GameObject target = null)
    {
        this.damageInfo = damageInfo;
        this.target = target;
    }

    protected virtual void Movement()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log(collision);
        try
        {
            IDamageable target = collision.gameObject.GetComponent<IDamageable>();
            target.ApplyDamage(damageInfo);
            Destroy(gameObject);
        }
        catch { }
        Destroy(gameObject);
    }
}
