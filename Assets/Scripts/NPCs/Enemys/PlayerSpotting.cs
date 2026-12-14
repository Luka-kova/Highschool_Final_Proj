using System.Collections;
using UnityEngine;

public class PlayerSpotting : MonoBehaviour
{
    [SerializeField] LayerMask playerMask;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] float radius;
    [SerializeField] Vector2 playerPos;
    [SerializeField] float rememberTime;
    [SerializeField] bool RemembersLastPos;
    [SerializeField] Grunt enemy;

    private void Start()
    {
        InvokeRepeating(nameof(CheckForPlayerInRadius), Random.Range(0f, 2f), 0.1f);
    }

    private void CheckForPlayerInRadius()
    {
        CheckForLOS(Physics2D.OverlapCircle(transform.position, radius, playerMask));
    }

    private void CheckForLOS(Collider2D coll)
    {
        if (coll != null)
        {
            if (!Physics2D.Linecast(transform.position, coll.transform.position, groundLayer))
            {
                if (Physics2D.Raycast(coll.transform.position, Vector2.down, 3f, groundLayer).transform.gameObject == Physics2D.Raycast(transform.position, Vector2.down, 30f, groundLayer).transform.gameObject)
                {
                    playerPos = coll.transform.position;
                    RemembersLastPos = true;

                    //enemy.playerPos = playerPos;
                    //enemy.movementState = Grunt.MovementStates.Pursuing;
                }
                else StartCoroutine(ForgetingPlayerPos());
            }
            else
            {
                StartCoroutine(ForgetingPlayerPos());
            }
        }
        else if (RemembersLastPos == true)
        {
            StartCoroutine(ForgetingPlayerPos());
        }
    }

    private IEnumerator ForgetingPlayerPos()
    {
        yield return new WaitForSeconds(rememberTime);
        RemembersLastPos = false;
        //enemy.movementState = Grunt.MovementStates.Walking;
    }
}
