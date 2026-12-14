
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Beam : MonoBehaviour
{
    [SerializeField] GameObject beamPrefab;
    [SerializeField] int countOfBeams = 1;
    [SerializeField] float distanceOfBeams = 3f;
    [SerializeField] float PeakBeamAdditionalTime = 0f;
    List<GameObject> beamList = new List<GameObject>();

    private void Start()
    {
        beamList.Add(gameObject);

        for(int i = countOfBeams; i > 0; i--)
        {
            Vector3 spawnPos = transform.position + transform.right * distanceOfBeams * i;
            beamList.Add(Instantiate(beamPrefab, spawnPos, transform.rotation, transform));
        }
    }

    public void DestroySelf()
    {
        Destroy(gameObject);
    }

    public void StartDamage()
    {
        foreach(GameObject beam in beamList)
        {
            beam.GetComponent<BoxCollider2D>().enabled = true;
        }
    }

    public IEnumerator HoldFrame()
    {
        if (PeakBeamAdditionalTime > 0f)
        {
            foreach (GameObject beam in beamList)
            {
                if (beam.TryGetComponent(out Animator anim))
                {
                    anim.speed = 0f;
                }
            }

            yield return new WaitForSeconds(PeakBeamAdditionalTime);

            foreach (GameObject beam in beamList)
            {
                if (beam.TryGetComponent(out Animator anim))
                {
                    anim.speed = 1f;
                }
            }
        }
    }
}
