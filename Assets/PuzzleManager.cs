// PuzzleManager.cs - ONLY SequencePuzzleManager (no PuzzleObject)
using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class SequencePuzzleManager : MonoBehaviour
{
    [Header("Puzzle Setup")]
    public PuzzleObject[] correctSequence = new PuzzleObject[3];

    [Header("Reward")]
    public GameObject candlePrefab;
    public Transform candleSpawnPoint;
    public GameObject[] objectsToChangeMaterial;
    public Material solvedMaterial;

    [Header("Sound Effects")]
    public AudioClip correctStepSound;
    public AudioClip wrongStepSound;
    public AudioClip puzzleSolvedSound;

    [Header("UI")]
    public TextMeshProUGUI puzzlePromptTMP;
    public UnityEngine.UI.Text puzzlePromptLegacy;
    public string puzzleInstructions = "Interact with objects in the correct order";

    [Header("Events")]
    public UnityEvent onPuzzleSolved;
    public UnityEvent onPuzzleReset;

    [Header("Status")]
    public bool isPuzzleSolved = false;

    private int currentStep = 0;
    private Material[] originalMaterials;
    private GameObject spawnedCandle;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        foreach (PuzzleObject obj in correctSequence)
        {
            if (obj != null)
                obj.puzzleManager = this;
        }

        if (objectsToChangeMaterial != null && objectsToChangeMaterial.Length > 0)
        {
            originalMaterials = new Material[objectsToChangeMaterial.Length];
            for (int i = 0; i < objectsToChangeMaterial.Length; i++)
            {
                if (objectsToChangeMaterial[i] != null)
                {
                    Renderer renderer = objectsToChangeMaterial[i].GetComponent<Renderer>();
                    if (renderer != null)
                        originalMaterials[i] = renderer.material;
                }
            }
        }
    }

    void Update()
    {
        if (isPuzzleSolved && spawnedCandle == null)
        {
            RestoreMaterials();
        }

        if (!isPuzzleSolved)
        {
            SetPromptText($"{puzzleInstructions} ({currentStep}/{correctSequence.Length})");
        }
        else
        {
            SetPromptText("");
        }
    }

    void SetPromptText(string text)
    {
        if (puzzlePromptTMP != null)
            puzzlePromptTMP.text = text;
        if (puzzlePromptLegacy != null)
            puzzlePromptLegacy.text = text;
    }

    public void ObjectInteracted(PuzzleObject obj)
    {
        if (isPuzzleSolved) return;

        if (correctSequence[currentStep] == obj)
        {
            Debug.Log($"Correct! Step {currentStep + 1} of {correctSequence.Length}");
            PlaySound(correctStepSound);
            obj.SetAsActivated();
            currentStep++;

            if (currentStep >= correctSequence.Length)
            {
                SolvePuzzle();
            }
        }
        else
        {
            Debug.Log("Wrong order! Resetting puzzle...");
            PlaySound(wrongStepSound);
            ResetPuzzle();
        }
    }

    void SolvePuzzle()
    {
        isPuzzleSolved = true;
        Debug.Log("Puzzle solved!");

        PlaySound(puzzleSolvedSound);
        ChangeMaterials();
        SpawnCandle();

        foreach (PuzzleObject obj in correctSequence)
        {
            if (obj != null)
                obj.ResetVisuals();
        }

        onPuzzleSolved?.Invoke();
    }

    void ChangeMaterials()
    {
        if (objectsToChangeMaterial != null && solvedMaterial != null)
        {
            foreach (GameObject obj in objectsToChangeMaterial)
            {
                if (obj != null)
                {
                    Renderer renderer = obj.GetComponent<Renderer>();
                    if (renderer != null)
                    {
                        renderer.material = solvedMaterial;
                        Debug.Log($"Changed material on {obj.name}");
                    }
                }
            }
        }
    }

    void RestoreMaterials()
    {
        if (objectsToChangeMaterial != null && originalMaterials != null)
        {
            for (int i = 0; i < objectsToChangeMaterial.Length; i++)
            {
                if (objectsToChangeMaterial[i] != null && originalMaterials[i] != null)
                {
                    Renderer renderer = objectsToChangeMaterial[i].GetComponent<Renderer>();
                    if (renderer != null)
                    {
                        renderer.material = originalMaterials[i];
                        Debug.Log($"Restored material on {objectsToChangeMaterial[i].name}");
                    }
                }
            }
        }
    }

    void SpawnCandle()
    {
        if (candlePrefab != null && candleSpawnPoint != null)
        {
            spawnedCandle = Instantiate(candlePrefab, candleSpawnPoint.position, candleSpawnPoint.rotation);
            Debug.Log("Candle spawned!");
        }
        else
        {
            Debug.LogWarning("Candle prefab or spawn point not set!");
        }
    }

    void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    void ResetPuzzle()
    {
        currentStep = 0;

        foreach (PuzzleObject obj in correctSequence)
        {
            if (obj != null)
                obj.ResetObject();
        }

        onPuzzleReset?.Invoke();
    }
}