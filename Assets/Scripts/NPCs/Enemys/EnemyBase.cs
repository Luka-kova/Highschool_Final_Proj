using System.Collections;
using UnityEngine;

public class EnemyBase : MonoBehaviour, IDamageable, IPlayerDeathListener
{
    [SerializeField] protected float health;
    [SerializeField] protected PlayerDeathEvent playerDeathEvent;
    [SerializeField] protected GameObject player;
    [SerializeField] protected Coroutine eyeFrames;
    [SerializeField] protected ParticleSystem particleSys;
    protected ParticleSystem particleSysInstance;

    private void OnEnable()
    {
        playerDeathEvent.Register(this);
    }

    private void OnDisable()
    {
        playerDeathEvent.Unregister(this);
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

    public virtual void OnPlayerDeath()
    {
        playerDeathEvent.Unregister(this);
        //Enemy overrides if needed
    }

    protected virtual void BeforeDeath()
    {
        //Enemy overrides if needed
    }

    void IDamageable.ApplyDamage(IDamageable.Damage incommingDamage)
    {
        HandleDamage(incommingDamage);
    }

    protected virtual void HandleDamage(IDamageable.Damage incommingDamage)
    {
        if (incommingDamage.faction != IDamageable.Faction.Enemy && eyeFrames == null) health = Mathf.Clamp(health - incommingDamage.amount, 0f, health);
        eyeFrames = StartCoroutine(EyeFrames());
    }

    protected IEnumerator EyeFrames(float time = 0.25f)
    {
        yield return new WaitForSeconds(time);
        eyeFrames = null;
    }

    protected void SpawnParticles()
    {
        particleSysInstance = Instantiate(particleSys, transform.position, Quaternion.identity);
    }
}
