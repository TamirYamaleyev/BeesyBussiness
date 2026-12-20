using UnityEngine;

public class BeeMovementAI : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;

    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float moveRange = 3f;
    [SerializeField] private float waitTime = 1f;

    private Vector3 targetPosition;
    private float waitTimer;

    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;

        targetPosition = transform.position;
        PickNewDestination();
    }

    private void Update()
    {
        if (waitTimer > 0)
        {
            waitTimer -= Time.deltaTime;
            return;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        float direction = targetPosition.x - transform.position.x;

        if (direction != 0)
            spriteRenderer.flipX = direction < 0;

        if (Vector3.Distance(transform.position, targetPosition) < 0.05f)
        {
            waitTimer = waitTime;
            PickNewDestination();
        }
    }

    private void PickNewDestination()
    {
        float distance = Mathf.Abs(mainCamera.transform.position.z - transform.position.z);

        Vector3 screenMin = mainCamera.ViewportToWorldPoint(new Vector3(0, 0, distance));
        Vector3 screenMax = mainCamera.ViewportToWorldPoint(new Vector3(1, 1, distance));

        targetPosition = transform.position + new Vector3(
            Random.Range(-moveRange, moveRange),
            Random.Range(-moveRange, moveRange),
            0f
        );

        targetPosition.x = Mathf.Clamp(targetPosition.x, screenMin.x, screenMax.x);
        targetPosition.y = Mathf.Clamp(targetPosition.y, screenMin.y, screenMax.y);
    }
}