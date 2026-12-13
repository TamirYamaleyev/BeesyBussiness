
using UnityEngine;

public class BeeNursingController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float interactionDistance = 0.2f;
    [SerializeField] private BeeMovementAI moveAi;
    [SerializeField] private Transform carryPoint;

    private GameObject larva;
    private NurseryCell nursingCell;
    private bool carryingLarva;

    private void Update()
    {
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
                larva.transform.SetParent(carryPoint);
                larva.transform.localPosition = Vector3.zero;

                carryingLarva = true;
                return;
            }

            if (NurseryManager.Instance.TryNurseBee(nursingCell, larva))
            {
                larva = null;
                nursingCell = null;
                carryingLarva = false;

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
