using UnityEngine;
using UnityEngine.InputSystem;

// The final gate: open it with the Gate Key to win
public class ExitGate : MonoBehaviour {
    [SerializeField] private Animator gateAnimator;
    [SerializeField] private Collider gateBlocker;
    [SerializeField] private string openStateName = "double_gate_V3";

    private bool playerInside;
    private bool opened;
    private bool winShown;

    // Hold the gate closed on its first animation frame
    private void Start() {
        if (gateAnimator == null)
            return;
        gateAnimator.Play(openStateName, 0, 0f );
        gateAnimator.speed = 0f;
    }

    // Show a prompt and open the gate when E is pressed
    private void Update() {
        if (!playerInside)
            return;

        if (opened) {
            UIManager.Instance?.SetInteractionPrompt("Walk out through the gate");
            return;
        }

        InventoryManager inventory = InventoryManager.Instance;

        bool hasGateKey = inventory != null && inventory.HasItem(ItemId.GateKey);

        if (UIManager.Instance != null) {
            if (hasGateKey) {
                UIManager.Instance.SetInteractionPrompt("Press E to open the gate");
            } else {
                UIManager.Instance.SetInteractionPrompt("You need the completed Gate Key");
            }
        }

        if (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame) 
            return;

        if (inventory == null) {
            Debug.LogError("InventoryManager could not be found.");
            return;
        }

        if (!hasGateKey)
            return;

        OpenGate();
    }

    // Unblock the path, play the sound and animate the gate
    private void OpenGate() {
        if (opened)
            return;

        opened = true;

        if (gateBlocker != null)
            gateBlocker.enabled = false;

        if (Audio.Instance != null)
            Audio.Instance.PlayGateOpen(transform);

        if (gateAnimator != null) {
            gateAnimator.speed = 1f;
            gateAnimator.Play(openStateName, 0, 0f );
        }

        UIManager.Instance?.SetInteractionPrompt("Walk out through the gate");

        Debug.Log("Exit gate opened. Walk through the gate.");
    }

    // Player is at the gate
    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player"))
            playerInside = true;
    }

    // Leaving after it opened counts as escaping
    private void OnTriggerExit(Collider other) {
        if (!other.CompareTag("Player"))
            return;

        playerInside = false;
        UIManager.Instance?.ClearInteractionPrompt();

        if (opened && !winShown) {
            winShown = true;
            Debug.Log("Player walked through the exit gate.");
            UIManager.Instance?.ShowWinScreen();
        }
    }
}