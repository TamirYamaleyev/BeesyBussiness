using UnityEngine;

public class ForagingManager : MonoBehaviour
{
    public float currentPollenPerForage = 100f;
    public static ForagingManager Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void ForageForPollen()
    {
        if (BeeManager.Instance == null)
            return;

        Bee availBee = BeeManager.Instance.GetAvailableForagingBee();

        if (availBee == null)
            return;

        Debug.Log("Got bee");
        availBee.StartForage();
    }
}
