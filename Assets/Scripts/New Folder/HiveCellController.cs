
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HiveCellController : MonoBehaviour, IPointerClickHandler
{
    public enum HiveCellState
    {
        Locked,
        Purchased,
        UnderConstruction,
        Built
    }

    public enum HiveCellType
    {
        None,
        Breeding,
        Honey
    }

    [Header("Cell Settings")]
    [SerializeField] private bool isStartingCell;
    [SerializeField] private float purchasePrice = 100f;
    [SerializeField] private Image cellImage;

    private Color originalColor;

    public HiveCellState State { get; private set; }
    public HiveCellType CellType { get; private set; }

    public bool IsBuilt => State == HiveCellState.Built;

    public bool IsPurchasedOrBuilt =>
        State == HiveCellState.Purchased ||
        State == HiveCellState.Built;

    private void Awake()
    {
        if (cellImage == null)
            cellImage = GetComponent<Image>();

        if (cellImage != null)
            originalColor = cellImage.color;
    }

    private void Start()
    {
        if (isStartingCell)
        {
            State = HiveCellState.Built;
            CellType = HiveCellType.Breeding;
        }
        else
        {
            State = HiveCellState.Locked;
            CellType = HiveCellType.None;
        }

        UpdateVisuals();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            TryPurchase();
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            ChooseCellType();
        }
    }

    public void TryPurchase()
    {
        if (State != HiveCellState.Locked)
            return;

        if (!IsConnectedToBuiltCell())
        {
            Debug.Log("This cell must be connected to another purchased cell.");
            return;
        }

        if (!InventoryController.Instance.TryPayHoney(purchasePrice))
        {
            Debug.Log("Not enough honey to purchase this cell.");
            return;
        }

        State = HiveCellState.Purchased;

        UpdateVisuals();

        Debug.Log("Cell purchased.");
    }

    private bool IsConnectedToBuiltCell()
    {
        HiveCellController[] allCells =
            FindObjectsByType<HiveCellController>(FindObjectsSortMode.None);

        float nearestDistance = float.MaxValue;

        foreach (HiveCellController cell in allCells)
        {
            if (cell == this)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                cell.transform.position
            );

            if (distance < nearestDistance)
                nearestDistance = distance;
        }

        if (nearestDistance == float.MaxValue)
            return false;

        foreach (HiveCellController cell in allCells)
        {
            if (cell == this)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                cell.transform.position
            );

            if (distance <= nearestDistance * 1.15f &&
                cell.IsPurchasedOrBuilt)
                return true;
        }

        return false;
    }

    private void ChooseCellType()
    {
        if (State != HiveCellState.Purchased)
            return;

        if (CellType == HiveCellType.Breeding)
            CellType = HiveCellType.Honey;
        else
            CellType = HiveCellType.Breeding;

        Debug.Log("Cell type selected: " + CellType);
    }

    private void UpdateVisuals()
    {
        if (cellImage == null)
            return;

        cellImage.color = State == HiveCellState.Locked
            ? Color.gray
            : originalColor;
    }
}
