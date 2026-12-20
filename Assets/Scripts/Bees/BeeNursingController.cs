
using UnityEngine;

public class BeeNursingController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float interactionDistance = 0.2f;
    [SerializeField] private BeeMovementAI moveAi;
    [SerializeField] private Transform carryPoint;
    [SerializeField] private Bee bee;

    private GameObject larva;
    private NurseryCell nursingCell;
    private bool carryingLarva;
    private bool hasNursingTask;

    private void Update()
    {
        if (hasNursingTask && (nursingCell == null || !nursingCell.isActiveAndEnabled ||
            nursingCell.IsNursing || larva == null || NurseryManager.Instance == null))
        {
            CancelNursing();
            return;
        }

        if (nursingCell == null)
        {
            if (larva != null)
            {
                CancelNursing();
                return;
            }

            if (!bee.IsAvailable ||
                BeeManager.Instance == null || NurseryManager.Instance == null)
                return;

            NurseryCell nursery = NurseryManager.Instance.PickNursery();
            if (nursery == null || !nursery.TryReserve(bee))
                return;

            larva = BeeManager.Instance.GetLarva();
            if (larva == null)
            {
                nursery.ReleaseReservation(bee);
                return;
            }

            nursingCell = nursery;
            hasNursingTask = true;
            bee.SetAvailability(false);
            moveAi.enabled = false;
        }

        if (larva == null)
        {
            CancelNursing();
            return;
        }

        Transform target = carryingLarva
            ? nursingCell.transform
            : larva.transform;

        Vector3 targetPosition = target.position;
        targetPosition.z = transform.position.z;

        float distance = Vector2.Distance(transform.position, targetPosition);

        if (distance <= interactionDistance)
        {
            if (!carryingLarva)
            {
                // Pick up larva
                larva.transform.SetParent(carryPoint);
                larva.transform.localPosition = Vector3.zero;

                carryingLarva = true;
                return;
            }

            // Deliver larva
            nursingCell.ReleaseReservation(bee);
            if (NurseryManager.Instance.TryNurseBee(nursingCell, larva))
            {
                larva = null;
                nursingCell = null;
                carryingLarva = false;
                hasNursingTask = false;

                bee.SetAvailability(true);
                moveAi.enabled = true;
            }
            else
            {
                CancelNursing();
            }

            return;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );
    }

    private void CancelNursing()
    {
        if (nursingCell != null)
            nursingCell.ReleaseReservation(bee);

        if (larva != null)
        {
            if (carryingLarva)
                larva.transform.SetParent(null, true);
            if (BeeManager.Instance != null)
                BeeManager.Instance.AddLarva(larva);
        }

        larva = null;
        nursingCell = null;
        carryingLarva = false;
        hasNursingTask = false;
        if (bee != null)
            bee.SetAvailability(true);
        if (moveAi != null)
            moveAi.enabled = true;
    }

    private void OnDisable()
    {
        if (hasNursingTask)
            CancelNursing();
    }
}
