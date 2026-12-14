using UnityEngine;

public class EnemyAttackCollider : MonoBehaviour
{
    [SerializeField] float damage;
    [SerializeField] BoxCollider2D attackColl;

    private void OnTriggerEnter2D(Collider2D coll)
    {
        try
        {
            //coll.GetComponent<PlayerData>().DamagePlayer(damage);
            attackColl.enabled = false;
            Debug.Log("HA!");
        }
        catch
        {
            attackColl.enabled = false;
        }
    }
}
