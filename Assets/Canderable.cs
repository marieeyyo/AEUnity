// CandleHolder.cs
using UnityEngine;
using TMPro;

public class CandleHolder : MonoBehaviour
{
    [Header("Interaction")]
    public float interactDistance = 3f;
    public KeyCode interactKey = KeyCode.E;

    [Header("UI")]
    public TextMeshProUGUI interactPromptTMP;
    public UnityEngine.UI.Text interactPromptLegacy;

    [Header("Light Settings")]
    public Transform lightSpawnPosition;
    public Transform additionalLightSpawnPosition; // Second light position
    public Color lightColor = new Color(1f, 0.7f, 0.3f);
    public float lightIntensity = 2f;
    public float lightRange = 10f;

    [Header("Sound Effects")]
    public AudioClip candlePlacedSound;

    [Header("Status")]
    public bool isActivated = false;

    private Light candleLight;
    private PlayerController player;
    private AudioSource audioSource;

    void Start()
    {
        player = FindObjectOfType<PlayerController>();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        if (lightSpawnPosition == null)
            lightSpawnPosition = transform;
    }

    void Update()
    {
        if (isActivated) return;

        if (player != null)
        {
            float distance = Vector3.Distance(transform.position, player.transform.position);
            bool playerNearby = distance <= interactDistance;

            if (playerNearby && player.IsHoldingCandle())
            {
                SetPromptText(InputManager.Instance.GetInteractPromptWithCustomText("place candle in holder"));
            }
            else if (playerNearby && !player.IsHoldingCandle())
            {
                SetPromptText("Find a candle to light this holder");
            }
            else
            {
                SetPromptText("");
            }

            if (playerNearby && InputManager.Instance.GetInteractButtonDown())
            {
                if (player.IsHoldingCandle())
                {
                    ActivateHolder();
                }
            }
        }
    }

    void SetPromptText(string text)
    {
        if (interactPromptTMP != null)
            interactPromptTMP.text = text;
        if (interactPromptLegacy != null)
            interactPromptLegacy.text = text;
    }

    void ActivateHolder()
    {
        player.DestroyHeldCandle();
        PlaySound(candlePlacedSound);
        CreateLight();
        isActivated = true;
        SetPromptText("");
        Debug.Log($"{gameObject.name} has been activated!");
    }

    void CreateLight()
    {
        // Create first light
        GameObject lightObj = new GameObject("CandleLight");
        lightObj.transform.SetParent(lightSpawnPosition);
        lightObj.transform.localPosition = Vector3.zero;

        candleLight = lightObj.AddComponent<Light>();
        candleLight.type = LightType.Point;
        candleLight.color = lightColor;
        candleLight.intensity = lightIntensity;
        candleLight.range = lightRange;
        candleLight.shadows = LightShadows.Soft;

        lightObj.AddComponent<CandleFlicker>();

        // Create second light if position is set
        if (additionalLightSpawnPosition != null)
        {
            GameObject lightObj2 = new GameObject("CandleLight2");
            lightObj2.transform.SetParent(additionalLightSpawnPosition);
            lightObj2.transform.localPosition = Vector3.zero;

            Light light2 = lightObj2.AddComponent<Light>();
            light2.type = LightType.Point;
            light2.color = lightColor;
            light2.intensity = lightIntensity;
            light2.range = lightRange;
            light2.shadows = LightShadows.Soft;

            lightObj2.AddComponent<CandleFlicker>();
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = isActivated ? Color.yellow : Color.white;
        Gizmos.DrawWireSphere(transform.position, interactDistance);
    }

    void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}

public class CandleFlicker : MonoBehaviour
{
    private Light candleLight;
    private float baseIntensity;
    public float flickerSpeed = 10f;
    public float flickerAmount = 0.2f;

    void Start()
    {
        candleLight = GetComponent<Light>();
        baseIntensity = candleLight.intensity;
    }

    void Update()
    {
        float flicker = Mathf.PerlinNoise(Time.time * flickerSpeed, 0f);
        candleLight.intensity = baseIntensity + (flicker - 0.5f) * flickerAmount;
    }
}