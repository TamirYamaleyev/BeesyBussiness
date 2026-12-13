
using UnityEngine;
using UnityEngine.EventSystems;

public class HoneyCellController : MonoBehaviour, IPointerClickHandler
{
    [Header("Honey Settings")]
    [SerializeField] private float conversionTime = 5f;
    [SerializeField] private float honeyPerNectar = 1f;

    private HiveCellController hiveCell;

    private float nectarAmount;
    private float timeRemaining;

    private bool isDeliveryReserved;
    private bool isConverting;
    private bool honeyReady;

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

            Debug.Log("Honey is ready!");
        }
    }

    public bool TryReserveDelivery()
    {
        if (hiveCell == null ||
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
        return true;
    }

    public bool DepositNectar(float amount)
    {
        if (!isDeliveryReserved || amount <= 0f)
            return false;

        nectarAmount += amount;

        isDeliveryReserved = false;
        isConverting = true;
        timeRemaining = conversionTime;

        Debug.Log("Deposited nectar: " + amount);

        return true;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        if (!honeyReady)
            return;

        float honeyProduced = nectarAmount * honeyPerNectar;

        InventoryController.Instance.AddHoneyResource(honeyProduced);

        Debug.Log("Collected honey: " + honeyProduced);

        nectarAmount = 0f;
        honeyReady = false;
    }
}
