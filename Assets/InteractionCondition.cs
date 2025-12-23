// ConditionalInteractable.cs
using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class ConditionalInteractable : MonoBehaviour
{
    [Header("Requirement")]
    public CandleHolder requiredCandleHolder;

    [Header("Interaction")]
    public float interactDistance = 3f;
    public KeyCode interactKey = KeyCode.E;

    [Header("Visual Feedback")]
    public Material lockedMaterial;
    public Material unlockedMaterial;
    public Color lockedColor = Color.red;
    public Color unlockedColor = Color.green;

    [Header("Sound Effects")]
    public AudioClip unlockSound;
    public AudioClip interactSound;
    public AudioClip lockedSound;

    [Header("Events")]
    public UnityEvent onInteract;

    [Header("Doors")]
    public GameObject[] doorsToDestroy;

    [Header("UI")]
    public TextMeshProUGUI interactPromptTMP;
    public UnityEngine.UI.Text interactPromptLegacy;

    [Header("Status")]
    public bool hasBeenInteracted = false;

    private PlayerController player;
    private Renderer objectRenderer;
    private bool playerNearby = false;
    private bool isUnlocked = false;
    private AudioSource audioSource;

    void Start()
    {
        player = FindObjectOfType<PlayerController>();
        objectRenderer = GetComponent<Renderer>();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        UpdateVisuals();
    }

    void Update()
    {
        if (!isUnlocked && requiredCandleHolder != null && requiredCandleHolder.isActivated)
        {
            Unlock();
        }

        if (player != null)
        {
            float distance = Vector3.Distance(transform.position, player.transform.position);
            playerNearby = distance <= interactDistance;
        }

        if (playerNearby && !hasBeenInteracted)
        {
            if (isUnlocked)
                SetPromptText(InputManager.Instance.GetInteractPrompt());
            else
                SetPromptText("Locked - light the candle first");
        }
        else
        {
            SetPromptText("");
        }

        if (playerNearby && !hasBeenInteracted && InputManager.Instance.GetInteractButtonDown())
        {
            if (isUnlocked)
                Interact();
            else
                PlaySound(lockedSound);
        }
    }

    void SetPromptText(string text)
    {
        if (interactPromptTMP != null)
            interactPromptTMP.text = text;
        if (interactPromptLegacy != null)
            interactPromptLegacy.text = text;
    }

    void Unlock()
    {
        isUnlocked = true;
        UpdateVisuals();
        PlaySound(unlockSound);
        Debug.Log($"{gameObject.name} is now unlocked!");
    }

    void Interact()
    {
        hasBeenInteracted = true;
        PlaySound(interactSound);
        DestroyDoors();
        onInteract?.Invoke();
        SetPromptText("");
        Debug.Log($"Interacted with {gameObject.name}");
    }

    void DestroyDoors()
    {
        if (doorsToDestroy != null)
        {
            foreach (GameObject door in doorsToDestroy)
            {
                if (door != null)
                {
                    Destroy(door);
                    Debug.Log($"Destroyed door: {door.name}");
                }
            }
        }
    }

    void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    void UpdateVisuals()
    {
        if (objectRenderer != null)
        {
            if (unlockedMaterial != null && lockedMaterial != null)
            {
                objectRenderer.material = isUnlocked ? unlockedMaterial : lockedMaterial;
            }
            else
            {
                objectRenderer.material.color = isUnlocked ? unlockedColor : lockedColor;
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = isUnlocked ? Color.green : Color.red;
        Gizmos.DrawWireSphere(transform.position, interactDistance);
    }
}