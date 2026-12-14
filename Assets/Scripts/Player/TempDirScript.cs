using UnityEngine;

public class TempDirScript : MonoBehaviour
{
    [SerializeField] SpriteRenderer sr;

    void Update()
    {
        this.GetComponent<SpriteRenderer>().flipY = sr.flipY;
    }
}
