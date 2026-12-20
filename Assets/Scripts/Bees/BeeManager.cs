
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BeeManager : MonoBehaviour
{
    [SerializeField] private List<Bee> bees = new List<Bee>();
    [SerializeField] private List<GameObject> larvae = new List<GameObject>();

    [SerializeField] private TextMeshProUGUI beeCounter;
    [SerializeField] private string beePrefixText;

    public static BeeManager Instance { get; private set; }
    private Transform pollenDropPoint;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Scene bees can reference scene objects that the prefab cannot.
        if (bees == null)
            return;

        foreach (Bee bee in bees)
        {
            if (bee != null && bee.TryGetComponent<BeeForagingController>(out var forage) &&
                forage.PollenDropPoint != null)
            {
                pollenDropPoint = forage.PollenDropPoint;
                break;
            }
        }
    }

    public GameObject GetLarva()
    {
        for (int i = 0; i < larvae.Count; i++)
        {
            if (larvae[i] == null)
            {
                larvae.RemoveAt(i);
                i--;
                continue;
            }

            GameObject larva = larvae[i];
            larvae.RemoveAt(i);

            return larva;
        }

        return null;
    }

    public void AddBee(Bee bee)
    {
        if (bee == null)
            return;

        if (bee.TryGetComponent<BeeForagingController>(out var forage))
            forage.SetPollenDropPointIfMissing(pollenDropPoint);

        bees.Add(bee);
        UpdateText();
    }

    public void AddLarva(GameObject larva)
    {
        if (larva != null && !larvae.Contains(larva))
            larvae.Add(larva);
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

    public Bee GetAvailableForagingBee()
    {
        foreach (Bee bee in bees)
        {
            if (bee != null && bee.CanStartForage)
                return bee;
        }

        return null;
    }

    private void UpdateText()
    {
        beeCounter.text = beePrefixText + bees.Count;
    }
}
