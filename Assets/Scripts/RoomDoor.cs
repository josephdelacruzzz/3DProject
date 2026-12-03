using UnityEngine;
using UnityEngine.InputSystem;

public class RoomDoor : MonoBehaviour
{
    [SerializeField] private ItemId requiredKey;
    [SerializeField] private GameObject animatedDoor;

    private bool playerInside;
    private bool opened;

    private void Update()
    {
        if (!playerInside || opened)
            return;

        if (Keyboard.current == null ||
            !Keyboard.current.eKey.wasPressedThisFrame)
            return;

        InventoryManager inventory = InventoryManager.Instance;

        if (inventory == null)
        {
            Debug.LogError("InventoryManager could not be found.");
            return;
        }

        if (!inventory.HasItem(requiredKey))
        {
            Debug.Log("This room is locked.");
            return;
        }

        if (animatedDoor == null)
        {
            Debug.LogError("Animated Door has not been assigned.");
            return;
        }

        if (Audio.Instance != null) {
            Audio.Instance.PlayDoorOpen(
                animatedDoor.transform
            );
        }

        animatedDoor.SendMessage(
            "Activate",
            SendMessageOptions.RequireReceiver
        );

        opened = true;
        Debug.Log("Room unlocked.");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInside = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInside = false;
    }
}