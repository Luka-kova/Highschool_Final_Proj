using System;
using UnityEngine;

public class PlatformCollider : MonoBehaviour
{
    public bool isPlayerOnPlatform {  get; private set; }
    public event Action<bool> OnPlayerEnter;
    public event Action<bool> OnPlayerExit;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            //Debug.Log("Player!");
            isPlayerOnPlatform = true;
            OnPlayerEnter?.Invoke(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            //Debug.Log("No player:(");
            isPlayerOnPlatform = false;
            OnPlayerExit?.Invoke(false);
        }
    }
}
