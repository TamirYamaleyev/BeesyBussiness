using UnityEngine;

public class Bee : MonoBehaviour
{
    [SerializeField] private BeeMovementAI beeMovementAi;
    [SerializeField] private BeeForagingController beeForagingController;

    [SerializeField] private SpriteRenderer sr;

    [SerializeField] private bool isAvailable = true; // isBeesy
    public bool IsAvailable => isAvailable;
    public bool CanStartForage => isAvailable && beeForagingController != null &&
        beeForagingController.CanStartForaging;

    public void StartForage()
    {
        if (!CanStartForage ||
            ForagingManager.Instance == null || ForagingManager.Instance.currentPollenPerForage <= 0f)
            return;

        SetAvailability(false);
        SetInvisible();
        beeForagingController.StartForaging(ForagingManager.Instance.currentPollenPerForage);

        Debug.Log("started bee forage");
    }

    public void SetAvailability(bool state)
    {
        isAvailable = state;
    }

    public void SetInvisible()
    {
        sr.enabled = false;
    }

    public void SetVisible()
    {
        sr.enabled = true;
    }

    public void ReturnToMiddle()
    {
        transform.position = new Vector3(0, 0, 0);
    }
}
