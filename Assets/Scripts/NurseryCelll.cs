using UnityEngine;

public class NurseryCell : MonoBehaviour
{
    [SerializeField] private GameObject larvaPrefab;
    [SerializeField] private GameObject beePrefab;
    [SerializeField] private Transform beeRoot;

    [SerializeField] private Vector3 spawnPos;

    private GameObject currentEntity;
    private float timeRemaining;

    public bool IsNursing { get; private set; }

    private void Update()
    {
        if (!IsNursing) 
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            IsNursing = false;

            Destroy(currentEntity);

            currentEntity = Instantiate(beePrefab, new Vector3(transform.position.x, transform.position.y, 0f), Quaternion.identity);
            currentEntity.transform.SetParent(beeRoot);
            BeeManager.Instance.AddBee(currentEntity.GetComponent<Bee>());
        }
    }

    public void StartNursing(float nursingTime)
    {
        if (IsNursing)
            return;

        IsNursing = true;
        timeRemaining = nursingTime;

        currentEntity = Instantiate(larvaPrefab, new Vector3(transform.position.x, transform.position.y, 0f), Quaternion.identity);
        currentEntity.transform.SetParent(beeRoot);
    }
}