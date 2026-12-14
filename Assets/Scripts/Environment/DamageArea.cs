
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageArea : MonoBehaviour
{
    [SerializeField] IDamageable.AttackType attackType;
    [SerializeField] IDamageable.Faction faction;
    [SerializeField] float damage;
    [SerializeField] IDamageable.Damage damageInfo;
    [SerializeField] float damageDelayTime;
    private List<Collider2D> colliders = new List<Collider2D>();
    private Coroutine damagaDelay;

    private void Update()
    {
        damageInfo.amount = damage;
        damageInfo.attackType = attackType;
        damageInfo.faction = faction;

        if (colliders.Count == 0 || damagaDelay != null) return;
        foreach (Collider2D collider in colliders)
        {
            try
            {
                IDamageable target = collider.GetComponent<IDamageable>();
                target.ApplyDamage(damageInfo);
            }
            catch
            {
                colliders.Remove(collider);
            }
        }
        damagaDelay = StartCoroutine(DamageDelay(damageDelayTime));
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        colliders.Add(collision);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        colliders.Remove(collision);
    }

    private IEnumerator DamageDelay(float delayTime)
    {
        yield return new WaitForSeconds(delayTime);
        damagaDelay = null;
    }
}
