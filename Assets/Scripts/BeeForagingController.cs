
using UnityEngine;

public class BeeForagingController : MonoBehaviour
{
    [SerializeField] private Bee parentScr;
    [SerializeField] private float foragingDuration = 2f;

    private float foragingResult;
    private float timeRemaining;
    private bool isForaging = false;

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
        parentScr.ReturnToMiddle();

        // The bee is carrying nectar now.
        // It will become available again after delivering it.
    }

    public float CollectNectar()
    {
        float nectar = foragingResult;
        foragingResult = 0f;

        return nectar;
    }
}
