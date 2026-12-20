using UnityEngine;

public class HoneyClickManager : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask honeyLayer;

    private void Awake()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        Debug.Log("HoneyClickManager initialized.");
    }

    private void Update()
    {
        if (!Input.GetMouseButtonDown(0))
            return;

        Debug.Log("HoneyClickManager detected a mouse click.");

        if (mainCamera == null)
        {
            Debug.LogError("Main Camera is missing!");
            return;
        }

        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        RaycastHit2D hit = Physics2D.GetRayIntersection(
            ray,
            Mathf.Infinity,
            honeyLayer
        );

        if (hit.collider == null)
        {
            Debug.Log("Raycast did not hit anything on the Collectible layer.");
            return;
        }

        Debug.Log("Raycast hit: " + hit.collider.name);

        HoneyCollectible collectible =
            hit.collider.GetComponentInParent<HoneyCollectible>();

        if (collectible == null)
        {
            Debug.LogError("Hit object has no HoneyCollectible component.");
            return;
        }

        Debug.Log("Calling Collect()!");
        collectible.Collect();
    }
}