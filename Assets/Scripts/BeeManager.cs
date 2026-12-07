using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BeeManager : MonoBehaviour
{
    [SerializeField] private List<Bee> bees;

    [SerializeField] private TextMeshProUGUI beeCounter;
    [SerializeField] private string beePrefixText;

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
        UpdateText();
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

    private void UpdateText()
    {
        beeCounter.text = beePrefixText + bees.Count;
    }
}
