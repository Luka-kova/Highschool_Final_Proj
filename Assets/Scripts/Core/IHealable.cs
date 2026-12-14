using UnityEngine;

public interface IHealable
{
    public enum HealingType
    {
        Item,
        Food,
        Effect
    }

    public struct Heal
    {
        public float amount;
        public HealingType healingType;
    }

    void ApplyHeal(Heal incommingHeal);
}
