using UnityEngine;
using UnityEngine.InputSystem;

public class PickupItem : MonoBehaviour {
    [SerializeField] private ItemId itemId;
    [SerializeField] private bool requirePressE = true;

    private bool playerInRange;
    private bool collected;

    private void Update() {
        if (!requirePressE || !playerInRange || collected || Keyboard.current == null) 
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame) 
            CollectItem();
    }

    private void OnTriggerEnter(Collider other) {
        if (!other.CompareTag("Player"))
            return;

        playerInRange = true;

        if (requirePressE) {
            Debug.Log("Press E to pick up " + itemId);
        } else {
            CollectItem();
        }
    }

    private void OnTriggerExit(Collider other) {
        if (!other.CompareTag("Player"))
            return;

        playerInRange = false;
    }

    private void CollectItem() {
        if (collected || InventoryManager.Instance == null)
            return;

        collected = true;
        if (Audio.Instance != null) {
            Audio.Instance.PlayPickup(
                itemId,
                transform
            );
        }
        InventoryManager.Instance.AddItem(itemId);

        Debug.Log("Collected " + itemId);
        if (UIManager.Instance != null)
            UIManager.Instance.MarkItemCollected(itemId);
        gameObject.SetActive(false);
    }
}