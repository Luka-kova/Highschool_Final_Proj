
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Component References")]
    [SerializeField] PlayerMovement player;

    [Header("Layer Mask")]
    [SerializeField] LayerMask specialArea;

    [Header("Camera Settings")]
    [SerializeField] float cameraSpeed;
    [SerializeField] Vector2 offset = new Vector2(0f, 0f);

    private Vector3 targetPos = new Vector3(0f, 0f, -10f);

    void FixedUpdate()
    {
        Collider2D hit = Physics2D.OverlapPoint(player.transform.position, specialArea);

        if (hit != null)
        {
            SpecialAreaData data = hit.GetComponent<SpecialAreaData>();
            Vector2 specialPos = hit.transform.position;

            targetPos.x = Mathf.Lerp(transform.position.x, player.transform.position.x + offset.x, cameraSpeed);
            targetPos.y = Mathf.Lerp(transform.position.y, player.transform.position.y + offset.y, cameraSpeed);

            if (data.camLockDir.x)
                targetPos.x = Mathf.Lerp(transform.position.x, specialPos.x, cameraSpeed);

            if (data.camLockDir.y)
                targetPos.y = Mathf.Lerp(transform.position.y, specialPos.y, cameraSpeed);
        }
        else
        {
            targetPos.x = Mathf.Lerp(transform.position.x, player.transform.position.x, cameraSpeed);
            targetPos.y = Mathf.Lerp(transform.position.y, player.transform.position.y, cameraSpeed);
        }

        transform.position = targetPos;
    }
}
