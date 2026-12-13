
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

    private void Update()
    {
        // Do not start a nursing task while unavailable.
        if (!carryingLarva && !bee.IsAvailable)
            return;

        if (!carryingLarva)
        {
            if (larva == null)
                larva = BeeManager.Instance.GetLarva();

            if (larva == null)
                return;

            if (nursingCell == null)
                nursingCell = NurseryManager.Instance.PickNursery();

            if (nursingCell == null)
                return;
        }

        moveAi.enabled = false;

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
                bee.SetAvailability(false);

                return;
            }

            // Deliver larva
            if (NurseryManager.Instance.TryNurseBee(nursingCell, larva))
            {
                larva = null;
                nursingCell = null;
                carryingLarva = false;

                bee.SetAvailability(true);
                moveAi.enabled = true;
            }

            return;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );
    }
}
