using System;
using System.Threading;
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
        honeyResource += amount;
    }

    public bool TryPayHoney(float amount)
    {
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
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            timer = cooldown;

            honeyResource += tempHoneyPerSec;
            OnHoneyChange?.Invoke(HoneyResource);
        }
    }
}
