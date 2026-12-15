using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// Crafting table that builds the Gate Key from three pieces
public class KeyCraft : MonoBehaviour {
    [SerializeField] private GameObject craftedKeyObject;
    [SerializeField] private ItemId handleItem = ItemId.KeyHandle;
    [SerializeField] private ItemId bladeItem = ItemId.KeyBlade;
    [SerializeField] private ItemId teethItem =ItemId.KeyTeeth;

    private bool playerInRange;
    private bool keyCrafted;

    // Hide the key until it is crafted
    private void Start() {
        if (craftedKeyObject != null)
            craftedKeyObject.SetActive(false);
    }

    // Show a prompt and craft when E is pressed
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

    // Player is at the table
    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player"))
            playerInRange = true;
    }

    // Player left the table
    private void OnTriggerExit(Collider other) {
        if (!other.CompareTag("Player"))
            return;

        playerInRange = false;
        UIManager.Instance?.ClearInteractionPrompt();
    }

    // Check for all pieces, then spawn the Gate Key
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
            StartCoroutine(RevealKey(spawnedKey.transform));
        }

        keyCrafted = true;
        UIManager.Instance?.ClearInteractionPrompt();

        Debug.Log("The Gate Key has spawned on the crafting table.");
    }

    // Grows the new key into place with a fading glow (visual only)
    private IEnumerator RevealKey(Transform key) {
        Vector3 fullScale = key.localScale;

        Light glow = new GameObject("KeyGlow").AddComponent<Light>();
        glow.transform.position = key.position + Vector3.up * 0.2f;
        glow.type = LightType.Point;
        glow.color = new Color(1f, 0.8f, 0.35f);
        glow.range = 3f;

        const float duration = 1f;
        float elapsed = 0f;

        while (elapsed < duration) {
            elapsed += Time.deltaTime;
            float amount = Mathf.Clamp01(elapsed / duration);

            key.localScale = fullScale * Mathf.SmoothStep(0.1f, 1f, amount);
            glow.intensity = Mathf.Sin(amount * Mathf.PI) * 4f;
            yield return null;
        }

        key.localScale = fullScale;
        Destroy(glow.gameObject);
    }
}
