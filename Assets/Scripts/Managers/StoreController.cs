using UnityEngine;

public class StoreController : MonoBehaviour
{
    [SerializeField] private float beePrice = 50f;

    [SerializeField] private GameObject beePrefab;
    [SerializeField] private Transform beeSpawnPoint;
    [SerializeField] private Transform beeRoot;

    public void BuyBee()
    {
        if (InventoryController.Instance == null || NurseryManager.Instance == null ||
            NurseryManager.Instance.PickNursery() == null)
        {
            Debug.Log("No Nurseries Available");
            return;
        }

        if (!InventoryController.Instance.TryPayHoney(beePrice))
        {
            Debug.Log("Not Enough Honey");
            return;
        }

        if (!NurseryManager.Instance.TryNurseBee())
        {
            InventoryController.Instance.AddHoneyResource(beePrice);
            Debug.Log("No Nurseries Available");
            return;
        }
    }
}
