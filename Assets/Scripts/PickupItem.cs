using UnityEngine;
using UnityEngine.InputSystem;

// An item the player can collect
public class PickupItem : MonoBehaviour {
    [SerializeField] private ItemId itemId;
    [SerializeField] private bool requirePressE = true;

    private static Material sparkleMaterial;

    private bool playerInRange;
    private bool collected;

    // Wait for E when the item needs a button press
    private void Update() {
        if (!requirePressE || !playerInRange || collected)
            return;

        if (UIManager.Instance != null)
            UIManager.Instance.SetInteractionPrompt( "Press E to pick up the Gate Key");

        if (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame)
            return;

        CollectItem();
    }

    // Player is in range: collect now if no button is needed
    private void OnTriggerEnter(Collider other) {
        if (!other.CompareTag("Player"))
            return;

        playerInRange = true;
        if (!requirePressE)
            CollectItem();
    }

    // Player left: hide the prompt
    private void OnTriggerExit(Collider other) {
        if (!other.CompareTag("Player")) 
            return;

        playerInRange = false;
        UIManager.Instance?.ClearInteractionPrompt();
    }


    // Play the sound, save the item and update the HUD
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

        SpawnSparkle();
        gameObject.SetActive(false);
    }

    // Short particle burst where the item was picked up (visual only)
    private void SpawnSparkle() {
        GameObject sparkle = new GameObject("PickupSparkle");
        sparkle.transform.position = transform.position;

        ParticleSystem particles = sparkle.AddComponent<ParticleSystem>();
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        // Match the item's glow colour if it has a light
        Light itemLight = GetComponentInChildren<Light>();

        ParticleSystem.MainModule main = particles.main;
        main.duration = 0.5f;
        main.loop = false;
        main.startLifetime = 0.6f;
        main.startSpeed = 1.5f;
        main.startSize = 0.05f;
        main.startColor = itemLight != null ? itemLight.color : new Color(1f, 0.85f, 0.4f);
        main.stopAction = ParticleSystemStopAction.Destroy;

        ParticleSystem.EmissionModule emission = particles.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 30) });

        ParticleSystem.ShapeModule shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.15f;

        if (sparkleMaterial == null)
            sparkleMaterial = new Material(Shader.Find("Sprites/Default"));

        sparkle.GetComponent<ParticleSystemRenderer>().sharedMaterial = sparkleMaterial;
        particles.Play();
    }
}