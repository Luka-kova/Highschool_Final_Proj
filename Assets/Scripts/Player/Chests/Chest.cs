
using System.Collections.Generic;
using UnityEngine;

public class Chest : MonoBehaviour
{
    [SerializeField] Animator anim;
    [SerializeField] GameObject openedSelf;
    [SerializeField] List<GameObject> loot = new List<GameObject>();

    public void OpenChest()
    {
        int lootID = Random.Range(0, loot.Count-1);

        float dropOffsetMultiplier = Random.Range(-1, 1);

        Instantiate(loot[lootID], new Vector3(this.gameObject.transform.position.x + dropOffsetMultiplier, this.gameObject.transform.position.y + 0.5f), Quaternion.identity);
        Instantiate(openedSelf, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
