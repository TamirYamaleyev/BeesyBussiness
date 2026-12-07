using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class BeeManager : MonoBehaviour
{
    [SerializeField] private List<Bee> bees;
    public static BeeManager Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void AddBee(Bee bee)
    {
        bees.Add(bee);
    }
    
    public Bee GetAvailableBee()
    {
        foreach (var bee in bees)
        {
            if (bee.IsAvailable)
                return bee;
        }

        Debug.Log("No available bee");
        return null;
    }
}
