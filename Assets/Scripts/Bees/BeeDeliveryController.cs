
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
    private bool hasDelivery;
    private bool resumeDelivery;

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
        if (resumeDelivery)
        {
            if (foragingController.NectarCargo <= 0f)
                resumeDelivery = false;
            else if (!bee.IsAvailable)
                return;
        }

        if (hasDelivery && (targetHoneyCell == null || !targetHoneyCell.isActiveAndEnabled ||
            targetHiveCell == null || mainCamera == null))
        {
            CancelDelivery();
            return;
        }

        if (targetHoneyCell == null)
        {
            if (mainCamera == null)
                mainCamera = Camera.main;

            if (foragingController.IsForaging || foragingController.NectarCargo <= 0f)
                return;

            if (mainCamera == null)
            {
                PauseDelivery();
                return;
            }

            FindHoneyCell();
            if (targetHoneyCell == null)
                PauseDelivery();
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

            if (cell.TryReserveDelivery(bee))
            {
                targetHoneyCell = cell;
                targetHiveCell = cell.GetComponent<HiveCellController>();
                hasDelivery = true;
                if (resumeDelivery)
                {
                    bee.SetAvailability(false);
                    resumeDelivery = false;
                }
                movementAI.enabled = false;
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
        if (targetHoneyCell.DepositNectar(foragingController.NectarCargo, bee))
        {
            foragingController.CollectNectar();
            targetHoneyCell = null;
            targetHiveCell = null;
            hasDelivery = false;
        }
        else
            CancelDelivery();
    }

    private void CancelDelivery()
    {
        if (targetHoneyCell != null)
            targetHoneyCell.CancelDeliveryReservation(bee);
        targetHoneyCell = null;
        targetHiveCell = null;
        hasDelivery = false;
        if (movementAI != null)
            movementAI.enabled = true;
        PauseDelivery();
    }

    private void PauseDelivery()
    {
        if (bee != null && foragingController != null && foragingController.NectarCargo > 0f)
        {
            resumeDelivery = true;
            bee.SetAvailability(true);
        }
    }

    private void OnDisable()
    {
        if (hasDelivery)
            CancelDelivery();

        if (!resumeDelivery && bee != null && foragingController != null &&
            !foragingController.IsForaging && foragingController.NectarCargo > 0f)
        {
            PauseDelivery();
        }
    }
}
