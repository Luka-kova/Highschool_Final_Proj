using UnityEngine;

public class BreakableObjects : MonoBehaviour, IDamageable
{
    [SerializeField] protected float health;

    void IDamageable.ApplyDamage(IDamageable.Damage incommingDamage)
    {
        
        if (incommingDamage.faction == IDamageable.Faction.Player) health = Mathf.Clamp(health - incommingDamage.amount, 0f, health);
        if (health < 0.1f) HandleDeath();
        
    }

    protected virtual void HandleDeath()
    {
        Destroy(gameObject);
    }
}
