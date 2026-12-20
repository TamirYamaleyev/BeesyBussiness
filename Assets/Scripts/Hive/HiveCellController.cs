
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

    [Header("Cell Colors")]
    [SerializeField] private Color lockedColor = Color.gray;
    [SerializeField] private Color purchasedColor = new Color(0.7f, 0.7f, 0.7f);
    [SerializeField] private Color breedingColor = new Color(0.4f, 0.7f, 1f);
    [SerializeField] private Color honeyColor = new Color(1f, 0.8f, 0.3f);

    private Color originalColor;
    private bool constructionConfirmed;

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
        RegisterBuiltNursery();
    }

    private void RegisterBuiltNursery()
    {
        if (IsBuilt && CellType == HiveCellType.Breeding && NurseryManager.Instance != null)
            NurseryManager.Instance.RegisterNursery(GetComponent<NurseryCell>());
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (State == HiveCellState.Locked)
                TryPurchase();
            else if (State == HiveCellState.Purchased)
                ConfirmConstruction();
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

        Debug.Log("Cell purchased. Right-click to select its type.");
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
        if (State != HiveCellState.Purchased || constructionConfirmed)
            return;

        if (CellType == HiveCellType.Breeding)
            CellType = HiveCellType.Honey;
        else
            CellType = HiveCellType.Breeding;

        UpdateVisuals();

        Debug.Log("Selected cell type: " + CellType +
                  ". Left-click to confirm construction.");
    }

    private void ConfirmConstruction()
    {
        if (CellType == HiveCellType.None)
        {
            Debug.Log("Select a cell type first.");
            return;
        }

        if (constructionConfirmed)
            return;

        constructionConfirmed = true;

        Debug.Log("Construction confirmed for: " + CellType);
    }

    public bool TryStartConstruction()
    {
        if (State != HiveCellState.Purchased ||
            CellType == HiveCellType.None ||
            !constructionConfirmed)
            return false;

        State = HiveCellState.UnderConstruction;
        UpdateVisuals();

        return true;
    }

    public void CompleteConstruction()
    {
        if (State != HiveCellState.UnderConstruction)
            return;

        State = HiveCellState.Built;
        UpdateVisuals();
        RegisterBuiltNursery();

        Debug.Log("Cell construction completed: " + CellType);
    }

    public void CancelConstruction()
    {
        if (State != HiveCellState.UnderConstruction)
            return;

        State = HiveCellState.Purchased;
        UpdateVisuals();
    }

    public Vector3 GetWorldPosition(Camera worldCamera)
    {
        Canvas canvas = GetComponentInParent<Canvas>();

        Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : canvas.worldCamera;

        Vector2 screenPosition = RectTransformUtility.WorldToScreenPoint(
            uiCamera,
            transform.position
        );

        float cameraDistance = Mathf.Abs(worldCamera.transform.position.z);

        Vector3 worldPosition = worldCamera.ScreenToWorldPoint(
            new Vector3(screenPosition.x, screenPosition.y, cameraDistance)
        );

        worldPosition.z = 0f;

        return worldPosition;
    }

    private void UpdateVisuals()
    {
        if (cellImage == null)
            return;

        switch (State)
        {
            case HiveCellState.Locked:
                cellImage.color = lockedColor;
                break;

            case HiveCellState.Purchased:
                if (CellType == HiveCellType.None)
                    cellImage.color = purchasedColor;
                else if (CellType == HiveCellType.Breeding)
                    cellImage.color = breedingColor;
                else if (CellType == HiveCellType.Honey)
                    cellImage.color = honeyColor;
                break;

            case HiveCellState.UnderConstruction:
            case HiveCellState.Built:
                if (CellType == HiveCellType.Breeding)
                    cellImage.color = breedingColor;
                else if (CellType == HiveCellType.Honey)
                    cellImage.color = honeyColor;
                break;
        }
    }
}
