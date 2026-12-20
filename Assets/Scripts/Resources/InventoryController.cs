using System;
using UnityEngine;

public class InventoryController : MonoBehaviour
{
    public static InventoryController Instance { get; private set; }

    [SerializeField] private float honeyResource = 100f;

    [SerializeField] private float tempHoneyPerSec = 5f;
    [SerializeField] private float cooldown = 1f;

    public event Action<float> OnHoneyChange;

    private float timer;

    public float HoneyResource => honeyResource;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }    

        Instance = this;
    }

    public void AddHoneyResource(float amount)
    {
        if (amount <= 0f || float.IsNaN(amount) || float.IsInfinity(amount))
            return;

        honeyResource += amount;
        OnHoneyChange?.Invoke(honeyResource);
    }

    public bool TryPayHoney(float amount)
    {
        if (amount < 0f || float.IsNaN(amount) || float.IsInfinity(amount))
            return false;

        if (honeyResource < amount)
        {
            Debug.Log("Cant afford");
            return false;
        }

        honeyResource -= amount;
        OnHoneyChange?.Invoke(honeyResource);

        return true;
    }

    void Update()
    {
        if (cooldown <= 0f || tempHoneyPerSec <= 0f)
            return;

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            // Keep the initial payment and account for elapsed intervals.
            int intervals = Mathf.FloorToInt(-timer / cooldown) + 1;
            timer += intervals * cooldown;
            AddHoneyResource(tempHoneyPerSec * intervals);
        }
    }
}
