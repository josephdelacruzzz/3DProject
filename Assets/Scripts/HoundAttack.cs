using System.Collections;
using UnityEngine;

// Camera reaction when the hound attacks from behind
public class HoundAttack : MonoBehaviour {
    [Header("Camera Reaction")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private PlayerLook lookController;
    [SerializeField] private float turnDuration = 0.35f;
    [SerializeField] private float lookDownDuration = 0.2f;
    [SerializeField] private float holdDuration = 0.35f;
    [SerializeField] private float houndLookHeight = 0.7f;

    private bool reacting;

    // Find the camera and look script if not assigned
    private void Awake() {
        if (playerCamera == null)
            playerCamera = GetComponentInChildren<Camera>();

        if (lookController == null)
            lookController = GetComponent<PlayerLook>();
    }

    // Start the reaction only if the attacker is behind the player
    public void ReactToAttack(Transform attacker) {
        if (reacting || attacker == null || playerCamera == null)
            return;

        Vector3 directionToAttacker = attacker.position - transform.position;
        directionToAttacker.y = 0f;

        if (directionToAttacker.sqrMagnitude < 0.001f)
            return;

        directionToAttacker.Normalize();

        if (Vector3.Dot(transform.forward, directionToAttacker) >= 0f)
            return;

        StartCoroutine( AttackReactionRoutine(attacker,directionToAttacker));
    }

    // Turn to the hound, look down at it, then give control back
    private IEnumerator AttackReactionRoutine(Transform attacker, Vector3 directionToAttacker){
        reacting = true;

        Quaternion savedPlayerRotation = transform.rotation;
        Quaternion savedCameraRotation = playerCamera.transform.localRotation;
        Quaternion desiredPlayerRotation = Quaternion.LookRotation(directionToAttacker, Vector3.up);
        bool wasLookEnabled = lookController != null && lookController.enabled;

        if (lookController != null)
            lookController.enabled = false;

        // turn  player toward the hound.
        float elapsed = 0f;

        while (elapsed < turnDuration) {
            elapsed += Time.deltaTime;
            float amount = Mathf.Clamp01(elapsed / turnDuration);

            amount = Mathf.SmoothStep(0f, 1f, amount);

            transform.rotation = Quaternion.Slerp( savedPlayerRotation, desiredPlayerRotation, amount);
            yield return null;
        }

        transform.rotation = desiredPlayerRotation;

        // aim  camera toward the hound.
        Vector3 lookTarget = attacker.position + Vector3.up * houndLookHeight;
        Vector3 directionToTarget = lookTarget - playerCamera.transform.position;
        Quaternion desiredCameraWorldRotation = Quaternion.LookRotation(directionToTarget, Vector3.up);
        Quaternion desiredCameraLocalRotation = Quaternion.Inverse(transform.rotation) * desiredCameraWorldRotation;

        elapsed = 0f;

        while (elapsed < lookDownDuration){
            elapsed += Time.deltaTime;

            float amount = Mathf.Clamp01(elapsed / lookDownDuration);
            amount = Mathf.SmoothStep(0f, 1f, amount);
            playerCamera.transform.localRotation =Quaternion.Slerp(savedCameraRotation, desiredCameraLocalRotation, amount );
            yield return null;
        }

        playerCamera.transform.localRotation = desiredCameraLocalRotation;
        yield return new WaitForSeconds(holdDuration);
        playerCamera.transform.localRotation = savedCameraRotation;
        // transform.rotation = savedPlayerRotation;

        if (lookController != null)
            lookController.enabled = wasLookEnabled;

        reacting = false;
    }
}