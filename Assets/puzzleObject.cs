// PuzzleObject.cs - Separate file
// Attach this to each interactable puzzle object
using UnityEngine;
using TMPro;

public class PuzzleObject : MonoBehaviour
{
    [Header("Interaction")]
    public float interactDistance = 3f;
    public KeyCode interactKey = KeyCode.E;

    [Header("UI")]
    public TextMeshProUGUI interactPromptTMP;
    public UnityEngine.UI.Text interactPromptLegacy;

    [Header("Visual Feedback")]
    public Material normalMaterial;
    public Material activatedMaterial;
    public Color normalColor = Color.white;
    public Color activatedColor = Color.green;

    [Header("Status")]
    public bool isActivated = false;

    [HideInInspector]
    public SequencePuzzleManager puzzleManager;

    private PlayerController player;
    private Renderer objectRenderer;
    private bool playerNearby = false;

    void Start()
    {
        player = FindObjectOfType<PlayerController>();
        objectRenderer = GetComponent<Renderer>();

        UpdateVisuals();
    }

    void Update()
    {
        if (puzzleManager != null && puzzleManager.isPuzzleSolved) return;

        if (player != null)
        {
            float distance = Vector3.Distance(transform.position, player.transform.position);
            playerNearby = distance <= interactDistance;
        }

        if (playerNearby && !isActivated)
        {
            SetPromptText(InputManager.Instance.GetInteractPrompt());
        }
        else
        {
            SetPromptText("");
        }

        if (playerNearby && InputManager.Instance.GetInteractButtonDown() && !isActivated)
        {
            Interact();
        }
    }

    void SetPromptText(string text)
    {
        if (interactPromptTMP != null)
            interactPromptTMP.text = text;
        if (interactPromptLegacy != null)
            interactPromptLegacy.text = text;
    }

    void Interact()
    {
        if (puzzleManager != null)
        {
            puzzleManager.ObjectInteracted(this);
        }
        else
        {
            Debug.LogWarning("No PuzzleManager assigned!");
        }
    }

    public void SetAsActivated()
    {
        isActivated = true;
        UpdateVisuals();
    }

    public void ResetObject()
    {
        isActivated = false;
        UpdateVisuals();
    }

    public void ResetVisuals()
    {
        isActivated = false;
        UpdateVisuals();
    }

    void UpdateVisuals()
    {
        if (objectRenderer != null)
        {
            if (activatedMaterial != null && normalMaterial != null)
            {
                objectRenderer.material = isActivated ? activatedMaterial : normalMaterial;
            }
            else
            {
                objectRenderer.material.color = isActivated ? activatedColor : normalColor;
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = isActivated ? Color.green : Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactDistance);
    }
}