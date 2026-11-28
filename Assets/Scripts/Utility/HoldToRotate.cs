using UnityEngine;
using UnityEngine.InputSystem;

public class HoldToRotate : MonoBehaviour
{
    MonoBehaviour controller;

    void Awake()
    {
        foreach (MonoBehaviour c in GetComponents<MonoBehaviour>())
        {
            if (c.GetType().Name.Contains("InputAxisController"))
            {
                controller = c;
            }
        }
    }

    void Update()
    {
        if (controller != null && Mouse.current != null)
        {
            controller.enabled = Mouse.current.rightButton.isPressed;
        }
    }
}