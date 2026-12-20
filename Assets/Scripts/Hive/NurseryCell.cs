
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
    private Bee reservedBy;
    public bool IsReserved => reservedBy != null;
    public bool CanProduceBee => beePrefab != null && beePrefab.GetComponent<Bee>() != null;

    public bool TryReserve(Bee bee)
    {
        if (bee == null || IsNursing || IsReserved)
            return false;

        reservedBy = bee;
        return true;
    }

    public void ReleaseReservation(Bee bee)
    {
        if (reservedBy == bee)
            reservedBy = null;
    }

    private void OnDestroy()
    {
        if (NurseryManager.Instance != null)
            NurseryManager.Instance.UnregisterNursery(this);
    }

    private void Update()
    {
        if (!IsNursing)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            IsNursing = false;

            Destroy(currentEntity);

            currentEntity = Instantiate(
                beePrefab,
                new Vector3(transform.position.x, transform.position.y, 0f),
                Quaternion.identity,
                beeRoot
            );

            BeeManager.Instance.AddBee(currentEntity.GetComponent<Bee>());
        }
    }

    public void StartNursing(float nursingTime)
    {
        TryStartNursing(nursingTime);
    }

    public bool TryStartNursing(float nursingTime)
    {
        if (IsNursing || IsReserved || !CanProduceBee || larvaPrefab == null)
            return false;

        IsNursing = true;
        timeRemaining = nursingTime;

        currentEntity = Instantiate(
            larvaPrefab,
            transform.position,
            Quaternion.identity,
            beeRoot
        );

        currentEntity.transform.position = new Vector3(
            transform.position.x,
            transform.position.y,
            0f
        );
        return true;
    }

    public bool StartNursing(GameObject larva, float nursingTime)
    {
        if (IsNursing || IsReserved || !CanProduceBee || larva == null)
            return false;

        IsNursing = true;
        timeRemaining = nursingTime;

        currentEntity = larva;
        currentEntity.transform.SetParent(beeRoot, true);
        currentEntity.transform.position = new Vector3(
            transform.position.x,
            transform.position.y,
            0f
        );

        return true;
    }
}
