using UnityEngine;

public class BeeProductionManager : MonoBehaviour
{
    [SerializeField] private GameObject larvaPrefab;
    [SerializeField] private Transform queenPosition;
    [SerializeField] private float spawnFrequency = 10f;
    [SerializeField] private bool canSpawn = true;
    private float timeRemaining;

    void Start()
    {
        timeRemaining = spawnFrequency;  
    }

    void Update()
    {
        if (!canSpawn)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            ProduceBee();
            timeRemaining = spawnFrequency;
        }
    }

    private void ProduceBee()
    {
        GameObject larva = Instantiate(larvaPrefab, queenPosition.position, Quaternion.identity);
        BeeManager.Instance.AddLarva(larva);
        //NurseryManager.Instance.TryNurseBee();
    }
}
