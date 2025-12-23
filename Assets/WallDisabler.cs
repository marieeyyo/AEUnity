using UnityEngine;

// Attach this to any object that should have its collision disabled when a candle holder activates
public class DisableOnCandleActivation : MonoBehaviour
{
    [Header("Settings")]
    public CandleHolder candleHolder; // Drag the candle holder here
    public bool destroyInstead = false; // Check this to destroy the object instead

    private Collider objectCollider;
    private bool hasBeenDisabled = false;

    void Start()
    {
        objectCollider = GetComponent<Collider>();

        if (objectCollider == null)
        {
            Debug.LogWarning($"{gameObject.name} has no Collider component!");
        }
    }

    void Update()
    {
        if (hasBeenDisabled) return;

        if (candleHolder != null && candleHolder.isActivated)
        {
            DisableCollision();
        }
    }

    void DisableCollision()
    {
        hasBeenDisabled = true;

        if (destroyInstead)
        {
            Destroy(gameObject);
            Debug.Log($"Destroyed {gameObject.name}");
        }
        else
        {
            if (objectCollider != null)
            {
                objectCollider.enabled = false;
                Debug.Log($"Disabled collision on {gameObject.name}");
            }
        }
    }
}