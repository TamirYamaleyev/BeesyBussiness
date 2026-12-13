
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
        if (pollenObject == null)
        {
            Debug.LogError("Pollen object is missing!");
            return 0f;
        }

        if (!pollenObject.TryGetComponent<PollenController>(out PollenController pollen))
        {
            Debug.LogError("PollenController is missing from the instantiated pollen object!");
            return 0f;
        }

        float nectar = pollen.CollectNectar();

        Destroy(pollenObject);
        pollenObject = null;
        foragingResult = 0f;

        return nectar;
    }
}
