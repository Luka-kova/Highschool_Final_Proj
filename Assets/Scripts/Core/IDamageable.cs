using UnityEngine;

public interface IDamageable
{
    public enum Faction
    {
        Player,
        Enemy,
        Environment,
        Boss
    }

    public enum AttackType
    {
        Melee,
        Magic,
        Ranged
    }

    public struct Damage
    {
        public float amount;
        public Faction faction;
        public AttackType attackType;
    }

    public void ApplyDamage(Damage incommingDamage);
}
