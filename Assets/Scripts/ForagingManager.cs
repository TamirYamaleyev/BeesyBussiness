using UnityEngine;

public class ForagingManager : MonoBehaviour
{
    [SerializeField] private float currentPollenPerForage = 100f;

    public void ForageForPollen()
    {
        Bee availBee = BeeManager.Instance.GetAvailableBee();

        //availBee.
    }
}
