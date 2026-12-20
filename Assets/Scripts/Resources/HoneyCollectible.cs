using UnityEngine;

public class HoneyCollectible : MonoBehaviour
{
    private HoneyCellController honeyCell;
    private float honeyAmount;

    public void Initialize(HoneyCellController cell, float amount)
    {
        honeyCell = cell;
        honeyAmount = amount;
    }

    public void Collect()
    {
        if (honeyCell == null)
        {
            Debug.LogError("HoneyCollectible: HoneyCellController is missing!");
            return;
        }

        honeyCell.CollectHoney(honeyAmount);
    }
}