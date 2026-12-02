using UnityEngine;

public class StoreController : MonoBehaviour
{
    [SerializeField] private float beePrice = 50f;

    [SerializeField] private GameObject beePrefab;
    [SerializeField] private Transform beeSpawnPoint;
    [SerializeField] private Transform beeRoot;

    public void BuyBee()
    {
        if (!InventoryController.Instance.TryPayHoney(beePrice))
            return;

        GameObject bee = Instantiate(beePrefab, beeSpawnPoint);
        bee.transform.SetParent(beeRoot);
    }
}
