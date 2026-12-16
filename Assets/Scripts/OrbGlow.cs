using UnityEngine;

// Makes an item spin, bob and pulse with light
public class OrbGlow : MonoBehaviour {
    public float spinSpeed = 45f;
    public float bobHeight = 0.15f;
    public float bobSpeed = 1.5f;
    public float pulseSpeed = 2f;

    private Light orbLight;
    private Material orbMaterial;
    private Color emissionColor;
    private float baseIntensity;
    private Vector3 startPos;

    // Remember the starting position and brightness
    private void Start() {
        startPos = transform.localPosition;

        orbLight = GetComponentInChildren<Light>();
        if (orbLight != null) {
            baseIntensity = orbLight.intensity;
        }

        Renderer orbRenderer = GetComponentInChildren<Renderer>();
        if (orbRenderer != null) {
            // .material and not .sharedMaterial, otherwise all six pulse as one
            orbMaterial = orbRenderer.material;
            emissionColor = orbMaterial.GetColor("_EmissionColor");
        }
    }

    // Animate the spin, bob and glow
    private void Update() {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f);
        // localPosition, the key pieces are parented inside the rooms and world position fights that
        transform.localPosition = startPos + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);

        // the 0.65 keeps them from ever going fully dark, you have to be able to spot one down a corridor
        float pulse = 0.65f + 0.35f * Mathf.Sin(Time.time * pulseSpeed);
        if (orbLight != null) {
            orbLight.intensity = baseIntensity * pulse;
        }
        if (orbMaterial != null) {
            orbMaterial.SetColor("_EmissionColor", emissionColor * pulse);
        }
    }
}
