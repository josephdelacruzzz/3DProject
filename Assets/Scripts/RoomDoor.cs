using UnityEngine;
using UnityEngine.InputSystem;

// A locked door that opens with the matching item
public class RoomDoor : MonoBehaviour {
    [SerializeField] private ItemId requiredKey;
    [SerializeField] private GameObject animatedDoor;
    [SerializeField] private string missingItemMessage = "You need the orb to open this door.";

    private bool playerInside;
    private bool opened;

    // Show a prompt and open the door when E is pressed
    private void Update() {
        if (!playerInside || opened) {
            return;
        }

        InventoryManager inventory = InventoryManager.Instance;

        bool hasRequiredItem = inventory != null && inventory.HasItem(requiredKey);

        if (UIManager.Instance != null) {
            if (hasRequiredItem) {
                UIManager.Instance.SetInteractionPrompt("Press E to open door");
            } else {
                UIManager.Instance.SetInteractionPrompt(missingItemMessage);
            }
        }

        if (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame)
            return;

        if (inventory == null) {
            Debug.LogError("InventoryManager could not be found.");
            return;
        }

        if (!hasRequiredItem)
            return;

        if (animatedDoor == null) {
            Debug.LogError("Animated Door has not been assigned.");
            return;
        }

        if (Audio.Instance != null) 
            Audio.Instance.PlayDoorOpen(animatedDoor.transform);
        

        animatedDoor.SendMessage("Activate",SendMessageOptions.RequireReceiver);
        opened = true;
        UIManager.Instance?.ClearInteractionPrompt();
        Debug.Log("Room unlocked.");
    }

    // Player walked up to the door
    private void OnTriggerEnter(Collider other){
        if (other.CompareTag("Player"))
            playerInside = true;
    }

    // Player walked away from the door
    private void OnTriggerExit(Collider other) {
        if (!other.CompareTag("Player"))
            return;

        playerInside = false;
        UIManager.Instance?.ClearInteractionPrompt();
    }
}