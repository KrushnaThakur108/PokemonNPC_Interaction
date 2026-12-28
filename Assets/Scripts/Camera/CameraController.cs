using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Player Follow")]
    [SerializeField] private Transform playerTrans;
    [SerializeField] private float followSpeed = 5f;
    [SerializeField] private Vector3 cameraOffset = new Vector3(0f, 0f, 0f);

    [Header("Map Limits")]
    [SerializeField] private Vector2 minMapLimit;
    [SerializeField] private Vector2 maxMapLimit;

    private Camera mainCam;

    private void Awake()
    {
        Application.targetFrameRate = 120;

        mainCam = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        if (playerTrans == null) return;

        // Move toward player
        Vector3 targetPos = playerTrans.position + cameraOffset;
        Vector3 smoothPos = Vector3.Lerp(transform.position, targetPos, followSpeed * Time.deltaTime);

        // camera size
        float halfScreenHeight = mainCam.orthographicSize;
        float halfScreenWidth = halfScreenHeight * mainCam.aspect;

        // camera inside trhe limit
        float clampX  = Mathf.Clamp(smoothPos.x, minMapLimit.x + halfScreenWidth, maxMapLimit.x - halfScreenWidth);
        float clampY = Mathf.Clamp(smoothPos.y, minMapLimit.y + halfScreenHeight, maxMapLimit.y - halfScreenHeight);

        transform.position = new Vector3(clampX, clampY, cameraOffset.z);

    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 boxCenter = new Vector3((minMapLimit.x + maxMapLimit.x) / 2f, (minMapLimit.y + maxMapLimit.y) / 2f, 0f);
        Vector3 boxSize = new Vector3(maxMapLimit.x - minMapLimit.x, maxMapLimit.y - minMapLimit.y, 0f);
        Gizmos.DrawWireCube(boxCenter, boxSize);
    }

}
