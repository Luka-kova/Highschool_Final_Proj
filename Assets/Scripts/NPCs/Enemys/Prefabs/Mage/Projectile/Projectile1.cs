
using UnityEngine;

public class Projectile1 : ProjectileBase
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float steerSpeed = 1f;
    private Vector2 currentDirection = Vector2.up;

    private void Start()
    {
        currentDirection = (target.transform.position - transform.position).normalized;
    }

    protected override void Movement()
    {
        Vector2 desiredDirection = (target.transform.position - transform.position).normalized;

        currentDirection = Vector2.Lerp(currentDirection, desiredDirection, steerSpeed * Time.deltaTime).normalized;

        transform.Translate((Vector3)currentDirection * speed * Time.deltaTime, Space.World);
    }
}