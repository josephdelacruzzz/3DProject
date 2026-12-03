using UnityEngine;
using UnityEngine.InputSystem;

public class PickupItem : MonoBehaviour {
    [SerializeField] private ItemId itemId;
    [SerializeField] private bool requirePressE = true;

    private bool playerInRange;
    private bool collected;

    private void Update() {
        if (!requirePressE || !playerInRange || collected)
            return;

        if (UIManager.Instance != null)
            UIManager.Instance.SetInteractionPrompt( "Press E to pick up the Gate Key");

        if (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame)
            return;

        CollectItem();
    }

    private void OnTriggerEnter(Collider other) {
        if (!other.CompareTag("Player"))
            return;

        playerInRange = true;
        if (!requirePressE)
            CollectItem();
    }

    private void OnTriggerExit(Collider other) {
        if (!other.CompareTag("Player")) 
            return;

        playerInRange = false;
        UIManager.Instance?.ClearInteractionPrompt();
    }


    private void CollectItem() {
        if (collected || InventoryManager.Instance == null) 
            return;

        collected = true;
        UIManager.Instance?.ClearInteractionPrompt();

        if (Audio.Instance != null) 
            Audio.Instance.PlayPickup(itemId, transform);
    

        InventoryManager.Instance.AddItem(itemId);
        Debug.Log("Collected " + itemId);

        if (UIManager.Instance != null)
            UIManager.Instance.MarkItemCollected(itemId);

        gameObject.SetActive(false);
    }
}