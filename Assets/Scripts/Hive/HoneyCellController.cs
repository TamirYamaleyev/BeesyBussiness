using UnityEngine;

public class HoneyCellController : MonoBehaviour
{
    [Header("Honey Settings")]
    [SerializeField] private float conversionTime = 5f;
    [SerializeField] private float honeyPerNectar = 1f;
    [SerializeField] private GameObject honeyPrefab;

    [Header("Bee Settings")]
    [SerializeField] private float beeDepartureDistance = 0.5f;

    private HiveCellController hiveCell;

    private float nectarAmount;
    private float timeRemaining;

    private bool isDeliveryReserved;
    private Bee deliveryReservedBy;
    private bool isConverting;
    private bool honeyReady;

    private Bee waitingBee;
    private BeeMovementAI waitingBeeMovement;

    private GameObject honeyObject;

    private void Awake()
    {
        hiveCell = GetComponent<HiveCellController>();
    }

    private void Update()
    {
        if (!isConverting)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            isConverting = false;
            honeyReady = true;

            SpawnHoney();

            Debug.Log("Honey is ready!");

            ReleaseBee();
        }
    }

    public bool TryReserveDelivery()
    {
        return TryReserveDelivery(null);
    }

    public bool TryReserveDelivery(Bee bee)
    {
        if (!isActiveAndEnabled || hiveCell == null ||
            !hiveCell.IsBuilt ||
            hiveCell.CellType != HiveCellController.HiveCellType.Honey ||
            isDeliveryReserved ||
            isConverting ||
            honeyReady ||
            nectarAmount > 0f)
        {
            return false;
        }

        isDeliveryReserved = true;
        deliveryReservedBy = bee;
        return true;
    }

    public void CancelDeliveryReservation(Bee bee)
    {
        if (isDeliveryReserved && deliveryReservedBy == bee)
        {
            isDeliveryReserved = false;
            deliveryReservedBy = null;
        }
    }

    public bool DepositNectar(float amount, Bee bee)
    {
        if (!isActiveAndEnabled || !isDeliveryReserved || amount <= 0f ||
            (deliveryReservedBy != null && deliveryReservedBy != bee))
            return false;

        nectarAmount += amount;

        waitingBee = bee;

        if (waitingBee != null)
            waitingBeeMovement = waitingBee.GetComponent<BeeMovementAI>();

        isDeliveryReserved = false;
        deliveryReservedBy = null;
        isConverting = true;
        timeRemaining = conversionTime;

        Debug.Log("Deposited nectar: " + amount);

        return true;
    }

    private void SpawnHoney()
    {
        if (honeyPrefab == null)
        {
            Debug.LogError("Honey prefab is missing!");
            return;
        }

        Vector3 spawnPosition = hiveCell.GetWorldPosition(Camera.main);

        honeyObject = Instantiate(
            honeyPrefab,
            spawnPosition,
            Quaternion.identity
        );

        HoneyCollectible collectible =
            honeyObject.GetComponent<HoneyCollectible>();

        if (collectible == null)
        {
            Debug.LogError("HoneyCollectible is missing from the honey prefab!");
            return;
        }

        collectible.Initialize(this, nectarAmount * honeyPerNectar);
    }

    private void ReleaseBee()
    {
        if (waitingBee == null)
            return;

        Vector3 departureDirection =
            (waitingBee.transform.position - transform.position).normalized;

        if (departureDirection == Vector3.zero)
            departureDirection = Vector3.up;

        waitingBee.transform.position +=
            departureDirection * beeDepartureDistance;

        waitingBee.SetAvailability(true);

        if (waitingBeeMovement != null)
            waitingBeeMovement.enabled = true;

        waitingBee = null;
        waitingBeeMovement = null;
    }

    private void OnDisable()
    {
        isDeliveryReserved = false;
        deliveryReservedBy = null;
        ReleaseBee();
    }

    public void CollectHoney(float amount)
    {
        if (!honeyReady)
            return;

        InventoryController.Instance.AddHoneyResource(amount);

        Debug.Log("Collected honey: " + amount);

        Destroy(honeyObject);
        honeyObject = null;

        nectarAmount = 0f;
        honeyReady = false;
    }
}
