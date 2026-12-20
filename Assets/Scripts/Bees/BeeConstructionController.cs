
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
    private bool hasConstruction;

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
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (hasConstruction && (targetCell == null || !targetCell.isActiveAndEnabled || mainCamera == null))
        {
            CancelConstruction();
            return;
        }

        if (targetCell == null)
        {
            if (!bee.IsAvailable || mainCamera == null)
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
                hasConstruction = true;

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
            hasConstruction = false;
            isConstructing = false;

            bee.SetAvailability(true);
            movementAI.enabled = true;
        }
    }

    private void CancelConstruction()
    {
        if (targetCell != null)
            targetCell.CancelConstruction();
        targetCell = null;
        hasConstruction = false;
        isConstructing = false;
        if (bee != null)
            bee.SetAvailability(true);
        if (movementAI != null)
            movementAI.enabled = true;
    }

    private void OnDisable()
    {
        if (hasConstruction)
            CancelConstruction();
    }
}
