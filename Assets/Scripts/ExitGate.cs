using UnityEngine;
using UnityEngine.InputSystem;

public class ExitGate : MonoBehaviour {
    [SerializeField] private Animator gateAnimator;
    [SerializeField] private Collider gateBlocker;
    [SerializeField] private string openStateName = "double_gate_V3";

    private bool playerInside;
    private bool opened;

    private void Start() {
        if (gateAnimator == null)
            return;

        //holds gate at the start of its closed animation.
        gateAnimator.Play(openStateName, 0, 0f);
        gateAnimator.speed = 0f;
    }

    private void Update(){
        if (!playerInside || opened)
            return;

        if (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame)
            return;

        InventoryManager inventory = InventoryManager.Instance;

        if (inventory == null) {
            Debug.LogError("InventoryManager could not be found.");
            return;
        }

        if (!inventory.HasItem(ItemId.GateKey)) {
            Debug.Log("You need the completed Gate Key.");
            return;
        }

        OpenGate();
    }

    private void OpenGate() {
        opened = true;

        if (gateBlocker != null)
            gateBlocker.enabled = false;

        if (Audio.Instance != null) {
            Audio.Instance.PlayGateOpen(
                transform
            );
        }

        if (gateAnimator != null) {
            gateAnimator.speed = 1f;
            gateAnimator.Play(openStateName, 0, 0f);
        }

        Debug.Log("Exit gate opened. You escaped!");
        if (UIManager.Instance != null) {
            UIManager.Instance.ShowWinScreen();
        }
    }

    private void OnTriggerEnter(Collider other){
        if (other.CompareTag("Player"))
            playerInside = true;
    }

    private void OnTriggerExit(Collider other){
        if (other.CompareTag("Player"))
            playerInside = false;
    }
}