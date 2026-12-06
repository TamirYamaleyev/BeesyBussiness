using UnityEngine;

public class BeeMovementAI : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;

    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float moveRange = 3f;
    [SerializeField] private float waitTime = 1f;

    private Vector3 targetPosition;
    private float waitTimer;

    private void Start()
    {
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
        targetPosition = transform.position + new Vector3(
            Random.Range(-moveRange, moveRange),
            Random.Range(-moveRange, moveRange),
            0f
        );
    }
}