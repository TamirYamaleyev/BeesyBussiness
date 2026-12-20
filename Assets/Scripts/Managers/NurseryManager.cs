using System.Collections.Generic;
using UnityEngine;

public class NurseryManager : MonoBehaviour
{
    public static NurseryManager Instance { get; private set; }

    [SerializeField] private List<NurseryCell> nurseries = new List<NurseryCell>();
    [SerializeField] private float nursingTime = 3f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void RegisterNursery(NurseryCell nursery)
    {
        if (nursery != null && !nurseries.Contains(nursery))
            nurseries.Add(nursery);
    }

    public void UnregisterNursery(NurseryCell nursery)
    {
        nurseries.Remove(nursery);
    }

    public bool TryNurseBee()
    {
        NurseryCell nursery = PickNursery();

        if (nursery == null)
            return false;

        return nursery.TryStartNursing(nursingTime);
    }

    public bool TryNurseBee(NurseryCell nursery, GameObject larva)
    {
        if (nursery == null || !nursery.isActiveAndEnabled || larva == null ||
            nursery.IsNursing || nursery.IsReserved)
            return false;

        HiveCellController cell = nursery.GetComponent<HiveCellController>();
        if (cell == null || !cell.IsBuilt || cell.CellType != HiveCellController.HiveCellType.Breeding)
            return false;

        return nursery.StartNursing(larva, nursingTime);
    }

    public NurseryCell PickNursery()
    {
        foreach (NurseryCell nursery in nurseries)
        {
            if (nursery == null || !nursery.isActiveAndEnabled)
                continue;

            HiveCellController hiveCell = nursery.GetComponent<HiveCellController>();

            if (hiveCell == null)
                continue;

            if (hiveCell.IsBuilt &&
                hiveCell.CellType == HiveCellController.HiveCellType.Breeding &&
                !nursery.IsNursing && !nursery.IsReserved && nursery.CanProduceBee)
            {
                return nursery;
            }
        }

        return null;
    }
}
