
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;

public class TouchTest : MonoBehaviour
{
    private string deviceInfo = "";
    private string touchInfo = "AWAITING TOUCH...";
    private Vector2 position;

    private GUIStyle style;

    void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    void OnDisable()
    {
        EnhancedTouchSupport.Disable();
    }

    void Update()
    {
        deviceInfo = "";

        foreach (var device in InputSystem.devices)
        {
            if (device is Touchscreen)
            {
                deviceInfo +=
                    device.displayName +
                    " | Remote: " + device.remote +
                    " | Enabled: " + device.enabled + "\n";
            }
        }

        var touches =
            UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches;

        if (touches.Count > 0)
        {
            touchInfo = "TOUCH DETECTED!";
            position = touches[0].screenPosition;
        }
        else
        {
            touchInfo = "AWAITING TOUCH...";
        }
    }

    void OnGUI()
    {
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label);
            style.fontSize = 22;
            style.normal.textColor = Color.white;
        }

        GUI.Label(new Rect(20, 30, 1000, 100),
            "TOUCHSCREEN DEVICES:\n" + deviceInfo, style);

        GUI.Label(new Rect(20, 150, 1000, 50),
            touchInfo, style);

        GUI.Label(new Rect(20, 200, 1000, 50),
            "Position: " + position, style);
    }
}
