
using UnityEngine;

public class PollenController : MonoBehaviour
{
    public float NectarAmount { get; private set; }

    public bool IsClaimed { get; private set; }

    public void Initialize(float nectarAmount)
    {
        NectarAmount = nectarAmount;
    }

    public bool TryClaim()
    {
        if (IsClaimed)
            return false;

        IsClaimed = true;
        return true;
    }

    public void Release()
    {
        IsClaimed = false;
    }

    public float CollectNectar()
    {
        float amount = NectarAmount;
        NectarAmount = 0f;
        return amount;
    }
}
