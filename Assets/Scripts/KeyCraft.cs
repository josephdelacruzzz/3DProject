using UnityEngine;
using UnityEngine.InputSystem;

public class KeyCraft : MonoBehaviour {
    [SerializeField] private GameObject craftedKeyObject;
    [SerializeField] private ItemId handleItem = ItemId.KeyHandle;
    [SerializeField] private ItemId bladeItem = ItemId.KeyBlade;
    [SerializeField] private ItemId teethItem =ItemId.KeyTeeth;

    private bool playerInRange;
    private bool keyCrafted;

    private void Start() {
        if (craftedKeyObject != null)
            craftedKeyObject.SetActive(false);
    }

    private void Update() {
        if (!playerInRange || keyCrafted)
            return;

        InventoryManager inventory = InventoryManager.Instance;
        bool hasAllPieces = inventory != null && inventory.HasItem(handleItem) && inventory.HasItem(bladeItem) && inventory.HasItem(teethItem);

        if (UIManager.Instance != null) {
            if (hasAllPieces) {
                UIManager.Instance.SetInteractionPrompt("Press E to craft the Gate Key");
            } else {
                UIManager.Instance.SetInteractionPrompt("You need all three key pieces");
            }
        }

        if (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame)
            return;

        CraftKey();
    }

    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player"))
            playerInRange = true;
    }

    private void OnTriggerExit(Collider other) {
        if (!other.CompareTag("Player"))
            return;

        playerInRange = false;
        UIManager.Instance?.ClearInteractionPrompt();
    }

    private void CraftKey() {
        InventoryManager inventory = InventoryManager.Instance;

        if (inventory == null) {
            Debug.LogError("InventoryManager could not be found.");
            return;
        }

        bool hasHandle = inventory.HasItem(handleItem);
        bool hasBlade = inventory.HasItem(bladeItem);
        bool hasTeeth = inventory.HasItem(teethItem);

        if (!hasHandle || !hasBlade || !hasTeeth) {
            Debug.Log("You need the handle, blade, and teeth.");
            return;
        }

        if (craftedKeyObject != null) {
            Vector3 spawnPosition = transform.position + transform.up * 0.6f + transform.right * -0.5f + transform.forward * -0.1f;
            GameObject spawnedKey = Instantiate(craftedKeyObject,spawnPosition, Quaternion.Euler(270f, 90f, 0f));

            spawnedKey.name = "GateKey";
            spawnedKey.transform.localScale = Vector3.one * 0.8f;
            spawnedKey.SetActive(true);
        }

        keyCrafted = true;
        UIManager.Instance?.ClearInteractionPrompt();

        Debug.Log("The Gate Key has spawned on the crafting table.");
    }
}