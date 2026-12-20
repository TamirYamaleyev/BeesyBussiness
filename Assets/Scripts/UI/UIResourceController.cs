using TMPro;
using UnityEngine;

public class UIResourceController : MonoBehaviour
{
    [SerializeField] private InventoryController inventoryController;
    [SerializeField] private TextMeshProUGUI honeyCounter;
    [SerializeField] private string honeyPrefixText;
    private string currentHoneyText;

    private void OnEnable()
    {
        if (inventoryController == null)
            return;

        inventoryController.OnHoneyChange += UpdateText;
        UpdateText(inventoryController.HoneyResource);
    }

    private void OnDisable()
    {
        if (inventoryController != null)
            inventoryController.OnHoneyChange -= UpdateText;
    }

    private void UpdateText(float currentHoney)
    {
        honeyCounter.text = honeyPrefixText + currentHoney;
    }
}
