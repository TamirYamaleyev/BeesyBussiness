
using UnityEngine;

public class BeeForagingController : MonoBehaviour
{
    [SerializeField] private Bee parentScr;
    [SerializeField] private float foragingDuration = 2f;
    [SerializeField] private Transform carryPoint;
    [SerializeField] private Transform pollenDropPoint;
    [SerializeField] private GameObject pollenPrefab;

    private float foragingResult;
    private float timeRemaining;
    private bool isForaging = false;

    private GameObject pollenObject;

    public bool IsForaging => isForaging;
    public float NectarCargo => foragingResult;
    public Transform PollenDropPoint => pollenDropPoint;

    public void SetPollenDropPointIfMissing(Transform point)
    {
        if (pollenDropPoint == null)
            pollenDropPoint = point;
    }

    public bool CanStartForaging => !isForaging && foragingResult <= 0f &&
        parentScr != null && pollenDropPoint != null && carryPoint != null &&
        pollenPrefab != null && pollenPrefab.GetComponent<PollenController>() != null;

    void Update()
    {
        if (!isForaging)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            isForaging = false;
            ReturnFromForaging();
        }
    }

    public void StartForaging(float gatheredNectar)
    {
        if (!CanStartForaging || gatheredNectar <= 0f)
            return;

        timeRemaining = foragingDuration;
        parentScr.SetAvailability(false);

        foragingResult = gatheredNectar;

        parentScr.SetInvisible();
        isForaging = true;
    }

    private void ReturnFromForaging()
    {
        parentScr.SetVisible();
        parentScr.transform.position = pollenDropPoint.position;

        pollenObject = Instantiate(pollenPrefab, carryPoint);
        pollenObject.transform.localPosition = Vector3.zero;
        pollenObject.transform.localRotation = Quaternion.identity;

        PollenController pollen = pollenObject.GetComponent<PollenController>();
        pollen.Initialize(foragingResult);
    }

    public float CollectNectar()
    {
        // The stored amount is authoritative even if the visual was destroyed.
        float nectar = foragingResult;
        if (pollenObject != null)
            Destroy(pollenObject);
        pollenObject = null;
        foragingResult = 0f;

        return nectar;
    }

    private void OnDisable()
    {
        if (!isForaging)
            return;

        isForaging = false;
        foragingResult = 0f;
        if (parentScr != null)
        {
            parentScr.SetVisible();
            parentScr.SetAvailability(true);
        }
    }
}
