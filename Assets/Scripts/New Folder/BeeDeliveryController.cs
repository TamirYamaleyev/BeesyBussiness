
using UnityEngine;

public class BeeDeliveryController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 3f;

    [Header("References")]
    [SerializeField] private Bee bee;
    [SerializeField] private BeeMovementAI movementAI;
    [SerializeField] private BeeForagingController foragingController;

    private HoneyCellController targetHoneyCell;
    private HiveCellController targetHiveCell;

    private Camera mainCamera;

    private void Awake()
    {
        if (bee == null)
            bee = GetComponent<Bee>();

        if (movementAI == null)
            movementAI = GetComponent<BeeMovementAI>();

        if (foragingController == null)
            foragingController = GetComponent<BeeForagingController>();
    }

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (targetHoneyCell == null)
        {
            if (foragingController.IsForaging || foragingController.NectarCargo <= 0f)
                return;

            movementAI.enabled = false;

            FindHoneyCell();
            return;
        }

        MoveToHoneyCell();
    }

    private void FindHoneyCell()
    {
        HoneyCellController[] honeyCells =
            FindObjectsByType<HoneyCellController>(FindObjectsSortMode.None);

        foreach (HoneyCellController cell in honeyCells)
        {
            if (cell == null)
                continue;

            if (cell.TryReserveDelivery())
            {
                targetHoneyCell = cell;
                targetHiveCell = cell.GetComponent<HiveCellController>();

                return;
            }
        }
    }

    private void MoveToHoneyCell()
    {
        Vector3 targetPosition =
            targetHiveCell.GetWorldPosition(mainCamera);

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, targetPosition) <= 0.1f)
        {
            DeliverNectar();
        }
    }

    private void DeliverNectar()
    {
        float nectar = foragingController.CollectNectar();

        if (targetHoneyCell.DepositNectar(nectar))
        {
            targetHoneyCell = null;
            targetHiveCell = null;

            bee.SetAvailability(true);
            movementAI.enabled = true;
        }
    }
}
