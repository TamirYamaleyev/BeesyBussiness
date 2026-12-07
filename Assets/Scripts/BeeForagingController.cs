using UnityEngine;

public class BeeForagingController : MonoBehaviour
{
    [SerializeField] private Bee parentScr;
    [SerializeField] private float foragingDuration = 5f;

    private float foragingResult;
    private float timeRemaining;
    private bool isForaging = false;

    public bool IsForaging => isForaging;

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

    public void StartForaging(float gatheredPollen)
    {
        parentScr.SetAvailability(true);
        foragingResult = gatheredPollen;
        parentScr.SetInvisible();
    }

    private void ReturnFromForaging()
    {
        parentScr.SetAvailability(true);
        InventoryController.Instance.AddHoneyResource(foragingResult);
        parentScr.SetVisible();
    }
}
