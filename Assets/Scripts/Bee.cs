using UnityEngine;

public class Bee : MonoBehaviour
{
    [SerializeField] private BeeMovementAI beeMovementAi;
    [SerializeField] private BeeForagingController beeForagingController;

    [SerializeField] private SpriteRenderer sr;

    private bool isAvailable = true; // isBeesy
    public bool IsAvailable => isAvailable;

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
}
