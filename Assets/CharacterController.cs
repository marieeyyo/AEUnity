// PlayerController.cs
using UnityEngine;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public float gravity = -9.81f;

    [Header("Camera")]
    public Transform cameraTransform;
    public float mouseSensitivity = 2f;
    public float maxLookAngle = 80f;

    [Header("Interaction")]
    public float interactDistance = 3f;
    public KeyCode interactKey = KeyCode.E;
    public Transform candleHoldPosition;

    [Header("Sound Effects")]
    public AudioClip candlePickupSound;

    [Header("UI")]
    public TextMeshProUGUI interactPromptTMP;
    public UnityEngine.UI.Text interactPromptLegacy;

    private UnityEngine.CharacterController controller;
    private Vector3 velocity;
    private float cameraPitch = 0f;
    private Candle heldCandle;
    private AudioSource audioSource;

    void Start()
    {
        controller = GetComponent<UnityEngine.CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        HandleMovement();
        HandleCamera();
        HandleInteraction();
    }

    void HandleMovement()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * moveSpeed * Time.deltaTime);

        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f;

        if (InputManager.Instance.GetJumpButtonDown() && controller.isGrounded)
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void HandleCamera()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(Vector3.up * mouseX);

        cameraPitch -= mouseY;
        cameraPitch = Mathf.Clamp(cameraPitch, -maxLookAngle, maxLookAngle);
        cameraTransform.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    void HandleInteraction()
    {
        Candle targetCandle = FindClosestCandle();

        if (targetCandle != null && heldCandle == null)
        {
            SetPromptText(InputManager.Instance.GetInteractPromptWithCustomText("pick up candle"));
        }
        else
        {
            SetPromptText("");
        }

        if (InputManager.Instance.GetInteractButtonDown())
        {
            if (heldCandle == null && targetCandle != null)
                PickupCandle(targetCandle);
        }
    }

    void SetPromptText(string text)
    {
        if (interactPromptTMP != null)
            interactPromptTMP.text = text;
        if (interactPromptLegacy != null)
            interactPromptLegacy.text = text;
    }

    Candle FindClosestCandle()
    {
        Candle[] allCandles = FindObjectsOfType<Candle>();
        Candle closest = null;
        float closestDist = interactDistance;

        foreach (Candle candle in allCandles)
        {
            if (candle.isHeld) continue;

            float dist = Vector3.Distance(transform.position, candle.transform.position);
            if (dist < closestDist)
            {
                closestDist = dist;
                closest = candle;
            }
        }

        return closest;
    }

    void PickupCandle(Candle candle)
    {
        heldCandle = candle;
        candle.isHeld = true;

        PlaySound(candlePickupSound);

        if (candleHoldPosition != null)
        {
            candle.transform.SetParent(candleHoldPosition);
            candle.transform.localPosition = Vector3.zero;
            candle.transform.localRotation = Quaternion.identity;
        }
        else
        {
            candle.transform.SetParent(cameraTransform);
            candle.transform.localPosition = new Vector3(0.3f, -0.2f, 0.5f);
            candle.transform.localRotation = Quaternion.identity;
        }
    }

    void DropCandle()
    {
        if (heldCandle == null) return;

        heldCandle.transform.SetParent(null);
        heldCandle.isHeld = false;
        heldCandle = null;
    }

    public bool IsHoldingCandle()
    {
        return heldCandle != null;
    }

    public void DestroyHeldCandle()
    {
        if (heldCandle != null)
        {
            Destroy(heldCandle.gameObject);
            heldCandle = null;
        }
    }

    void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}