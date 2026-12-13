
using UnityEngine;

public class BeeConstructionController : MonoBehaviour
{
    [Header("Construction Settings")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float constructionTime = 5f;

    [Header("References")]
    [SerializeField] private Bee bee;
    [SerializeField] private BeeMovementAI movementAI;

    private HiveCellController targetCell;
    private float constructionTimer;
    private bool isConstructing;

    private Camera mainCamera;

    private void Awake()
    {
        if (bee == null)
            bee = GetComponent<Bee>();

        if (movementAI == null)
            movementAI = GetComponent<BeeMovementAI>();
    }

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (targetCell == null)
        {
            if (!bee.IsAvailable)
                return;

            FindConstructionTarget();
            return;
        }

        if (!isConstructing)
        {
            MoveToCell();
        }
        else
        {
            ConstructCell();
        }
    }

    private void FindConstructionTarget()
    {
        HiveCellController[] allCells =
            FindObjectsByType<HiveCellController>(FindObjectsSortMode.None);

        foreach (HiveCellController cell in allCells)
        {
            if (cell == null)
                continue;

            if (cell.TryStartConstruction())
            {
                targetCell = cell;

                bee.SetAvailability(false);
                movementAI.enabled = false;

                return;
            }
        }
    }

    private void MoveToCell()
    {
        Vector3 targetPosition = targetCell.GetWorldPosition(mainCamera);

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, targetPosition) <= 0.1f)
        {
            isConstructing = true;
            constructionTimer = constructionTime;
        }
    }

    private void ConstructCell()
    {
        constructionTimer -= Time.deltaTime;

        if (constructionTimer <= 0f)
        {
            targetCell.CompleteConstruction();

            targetCell = null;
            isConstructing = false;

            bee.SetAvailability(true);
            movementAI.enabled = true;
        }
    }
}
