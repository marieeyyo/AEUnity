using UnityEngine;

// InputManager.cs
// Attach this to an empty GameObject in your scene (call it "InputManager")
using UnityEngine;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance;

    [Header("Input Settings")]
    public bool usingController = false;
    public string controllerType = "None"; // Xbox, PlayStation, Generic

    [Header("Button Mappings")]
    public KeyCode keyboardInteract = KeyCode.E;
    public KeyCode keyboardJump = KeyCode.Space;

    // Controller button names (Unity's Input system)
    public string controllerInteract = "joystick button 0"; // A/X button
    public string controllerJump = "joystick button 1"; // B/Circle button

    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        DetectController();
    }

    void DetectController()
    {
        string[] controllers = Input.GetJoystickNames();

        if (controllers.Length > 0 && !string.IsNullOrEmpty(controllers[0]))
        {
            usingController = true;

            // Detect controller type
            string controllerName = controllers[0].ToLower();
            if (controllerName.Contains("xbox") || controllerName.Contains("microsoft"))
            {
                controllerType = "Xbox";
                controllerInteract = "joystick button 0"; // A button
            }
            else if (controllerName.Contains("playstation") || controllerName.Contains("dualshock") || controllerName.Contains("sony"))
            {
                controllerType = "PlayStation";
                controllerInteract = "joystick button 1"; // X button (note: different mapping!)
            }
            else
            {
                controllerType = "Generic";
                controllerInteract = "joystick button 0";
            }
        }
        else
        {
            usingController = false;
            controllerType = "None";
        }
    }

    // Universal input check for interact
    public bool GetInteractButtonDown()
    {
        if (usingController)
        {
            return Input.GetKeyDown(controllerInteract);
        }
        else
        {
            return Input.GetKeyDown(keyboardInteract);
        }
    }

    // Universal input check for jump
    public bool GetJumpButtonDown()
    {
        if (usingController)
        {
            return Input.GetKeyDown(controllerJump);
        }
        else
        {
            return Input.GetKeyDown(keyboardJump);
        }
    }

    // Get the correct prompt text
    public string GetInteractPrompt()
    {
        if (usingController)
        {
            if (controllerType == "Xbox")
                return "Press A to interact";
            else if (controllerType == "PlayStation")
                return "Press X to interact";
            else
                return "Press Button to interact";
        }
        else
        {
            return "Press E to interact";
        }
    }

    public string GetInteractPromptWithCustomText(string action)
    {
        if (usingController)
        {
            if (controllerType == "Xbox")
                return $"Press A to {action}";
            else if (controllerType == "PlayStation")
                return $"Press X to {action}";
            else
                return $"Press Button to {action}";
        }
        else
        {
            return $"Press E to {action}";
        }
    }
}
