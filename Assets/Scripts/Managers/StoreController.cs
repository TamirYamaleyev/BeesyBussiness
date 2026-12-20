using UnityEngine;

public class StoreController : MonoBehaviour
{
    [SerializeField] private float beePrice = 50f;

    [SerializeField] private GameObject beePrefab;
    [SerializeField] private Transform beeSpawnPoint;
    [SerializeField] private Transform beeRoot;

    public void BuyBee()
    {
        // can still pay without having space! (if (canShoot) Shoot())

        if (!InventoryController.Instance.TryPayHoney(beePrice))
        {
            Debug.Log("Not Enough Honey");
            return;
        }

        if (!NurseryManager.Instance.TryNurseBee())
        {
            Debug.Log("No Nurseries Available");
            return;
        }
    }
}
