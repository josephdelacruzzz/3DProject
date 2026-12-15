using UnityEngine;
using UnityEngine.InputSystem;

// Turns the flashlight on and off
public class Flashlight : MonoBehaviour {
    [SerializeField] private Light flashlight;

    // Press F to toggle the light
    private void Update() {
        if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame) {
            flashlight.enabled = !flashlight.enabled;
        }
    }
}