using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

public class CameraZoom : MonoBehaviour
{
    public float zoomSpeed = 2f;
    public float minRadius = 5f;
    public float maxRadius = 20f;

    CinemachineOrbitalFollow orbital;

    void Awake()
    {
        orbital = GetComponent<CinemachineOrbitalFollow>();
    }

    void Update()
    {
        if (Mouse.current == null) return;

        float scroll = Mouse.current.scroll.ReadValue().y;
        if (scroll != 0f)
        {
            float newRadius = orbital.Radius - Mathf.Sign(scroll) * zoomSpeed;
            orbital.Radius = Mathf.Clamp(newRadius, minRadius, maxRadius);
        }
    }
}