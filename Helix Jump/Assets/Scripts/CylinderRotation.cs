using UnityEngine;
using UnityEngine.InputSystem; // Adăugat namespace-ul pentru New Input System

public class CylinderRotation : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 0.2f;

    void Update()
    {
        // Verifică dacă mouse-ul este disponibil și butonul stânga este apăsat
        if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            // Citim delta-ul pe AXA X direct din noul Input System
            float mouseX = Mouse.current.delta.x.ReadValue();

            // Rotim cilindrul
            transform.Rotate(0, -mouseX * rotationSpeed, 0, Space.World);
        }
    }
}