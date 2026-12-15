using System.Collections.Generic;
using UnityEngine;

// Keeps track of the items the player has
public class InventoryManager : MonoBehaviour {
    public static InventoryManager Instance { get; private set; }

    private readonly HashSet<ItemId> collectedItems = new HashSet<ItemId>();

    // Make sure there is only one inventory
    private void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // Add an item to the inventory
    public void AddItem(ItemId item) {
        collectedItems.Add(item);
    }

    // Check if an item has been collected
    public bool HasItem(ItemId item) {
        return collectedItems.Contains(item);
    }
}