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

    public bool TryNurseBee()
    {
        NurseryCell nursery = PickNursery();

        if (nursery == null)
            return false;

        nursery.StartNursing(nursingTime);

        return true;
    }

    public bool TryNurseBee(NurseryCell nursery, GameObject larva)
    {
        if (nursery == null || larva == null || nursery.IsNursing)
            return false;

        return nursery.StartNursing(larva, nursingTime);
    }

    public NurseryCell PickNursery()
    {
        foreach (NurseryCell nursery in nurseries)
        {
            if (nursery == null)
                continue;

            HiveCellController hiveCell = nursery.GetComponent<HiveCellController>();

            if (hiveCell == null)
                continue;

            if (hiveCell.IsBuilt &&
                hiveCell.CellType == HiveCellController.HiveCellType.Breeding &&
                !nursery.IsNursing)
            {
                return nursery;
            }
        }

        return null;
    }
}