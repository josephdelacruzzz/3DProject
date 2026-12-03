using UnityEngine;

public class Audio : MonoBehaviour {
    public static Audio Instance { get; private set; }

    [Header("UI")]
    [SerializeField] private AudioClip uiClickClip;
    [SerializeField] private AudioClip startGameClip;

    [Header("Hound")]
    [SerializeField] private AudioClip houndChaseClip;
    [SerializeField] private AudioClip houndAttackClip;
    [SerializeField] private AudioClip[] houndFootstepClips;

    [Header("Player")]
    [SerializeField] private AudioClip[] playerFootstepClips;

    [Header("Pickups")]
    [SerializeField] private AudioClip collectOrbClip;
    [SerializeField] private AudioClip collectPieceClip;
    [SerializeField] private AudioClip collectKeyClip;
    

    [Header("Doors")]
    [SerializeField] private AudioClip doorOpenClip;
    [SerializeField] private AudioClip gateOpenClip;

    [Header("Ambient")]
    [SerializeField] private AudioClip[] ambientClips;
    [SerializeField] [Range(0f, 1f)] private float ambientVolume = 0.15f;
    [SerializeField] private float ambientMinDelay = 12f;
    [SerializeField] private float ambientMaxDelay = 25f;

    [Header("3D Audio Distances")]
    [SerializeField] private float houndFootstepMaxDistance = 22f;
    // [SerializeField] private float houndChaseMaxDistance = 28f;
    [SerializeField] private float houndAttackMaxDistance = 20f;
    [SerializeField] private float playerFootstepMaxDistance = 12f;
    [SerializeField] private float doorMaxDistance = 22f;
    [SerializeField] private float gateMaxDistance = 35f;
    [SerializeField] private float pickupMaxDistance = 12f;

    [Header("Hound Audio")]
[SerializeField, Range(0f, 1f)]
private float houndChaseVolume = 1f;

[SerializeField]
private float houndChaseMinDistance = 8f;

[SerializeField]
private float houndChaseMaxDistance = 45f;

    private AudioSource uiSource;
    private AudioSource ambientSource;

    private bool ambientEnabled;
    private float ambientTimer;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        uiSource = Create2DAudioSource("UIAudioSource");
        ambientSource = Create2DAudioSource("AmbientAudioSource");
    }

    private void Start() {
        SetNextAmbientTimer();
    }

    private void Update() {
        if (!ambientEnabled ||
            ambientClips == null ||
            ambientClips.Length == 0 ||
            Time.timeScale <= 0f) {
            return;
        }

        ambientTimer -= Time.deltaTime;

        if (ambientTimer > 0f) {
            return;
        }

        if (ambientSource.isPlaying) {
            ambientTimer = 1f;
            return;
        }

        PlayRandomAmbient();
        SetNextAmbientTimer();
    }

    private AudioSource Create2DAudioSource(string sourceName) {
        GameObject sourceObject = new GameObject(sourceName);
        sourceObject.transform.SetParent(transform);

        AudioSource source = sourceObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f;
        source.volume = 1f;

        return source;
    }

    private void SetNextAmbientTimer() {
        ambientTimer = Random.Range(
            ambientMinDelay,
            ambientMaxDelay
        );
    }

    public void SetAmbientEnabled(bool enabled) {
        ambientEnabled = enabled;

        if (!enabled) {
            ambientSource.Stop();
            return;
        }

        SetNextAmbientTimer();
    }

    public void PlayUIClick() {
        Play2D(uiClickClip, 0.8f);
    }

    public void PlayStartGame() {
        Play2D(startGameClip, 0.9f);
    }

    public void PlayRandomAmbient() {
        AudioClip clip = GetRandomClip(ambientClips);

        if (clip == null) {
            return;
        }

        ambientSource.PlayOneShot(
            clip,
            ambientVolume
        );
    }

public void PlayHoundChase(Transform soundLocation) {
    Play3D(
        houndChaseClip,
        soundLocation,
        houndChaseVolume,
        houndChaseMinDistance,
        houndChaseMaxDistance
    );
}

    // public void PlayHoundAttack(Transform soundLocation) {
    //     Play3D(
    //         houndAttackClip,
    //         soundLocation,
    //         1f,
    //         3f,
    //         houndAttackMaxDistance
    //     );
    // }

    [SerializeField, Range(0f, 1f)]
    private float biteVolume = 0.85f;

    public void PlayBite() {
        Play2D(
            houndAttackClip,
            biteVolume
        );
    }

    public void PlayHoundFootstep(Transform soundLocation) {
        AudioClip clip = GetRandomClip(houndFootstepClips);

        Play3D(
            clip,
            soundLocation,
            0.9f,
            2f,
            houndFootstepMaxDistance
        );
    }

    public void PlayPlayerFootstep(Transform soundLocation) {
        AudioClip clip = GetRandomClip(playerFootstepClips);

        Play3D(
            clip,
            soundLocation,
            0.65f,
            2f,
            playerFootstepMaxDistance
        );
    }

    public void PlayPickup(
        ItemId itemId,
        Transform soundLocation
    ) {
        AudioClip clip = null;

        switch (itemId) {
            case ItemId.RedRoomKey:
            case ItemId.BlueRoomKey:
            case ItemId.GreenRoomKey:
                clip = collectOrbClip;
                break;

            case ItemId.KeyHandle:
            case ItemId.KeyBlade:
            case ItemId.KeyTeeth:
                clip = collectPieceClip;
                break;

            case ItemId.GateKey:
                clip = collectKeyClip;
                break;
        }

        Play3D(
            clip,
            soundLocation,
            0.9f,
            2f,
            pickupMaxDistance
        );
    }

    public void PlayDoorOpen(Transform soundLocation) {
        Play3D(
            doorOpenClip,
            soundLocation,
            1f,
            3f,
            doorMaxDistance
        );
    }

    public void PlayGateOpen(Transform soundLocation) {
        Play3D(
            gateOpenClip,
            soundLocation,
            1f,
            4f,
            gateMaxDistance
        );
    }

    private void Play2D(
        AudioClip clip,
        float volume
    ) {
        if (clip == null || uiSource == null) {
            return;
        }

        uiSource.PlayOneShot(
            clip,
            volume
        );
    }

    private void Play3D(
        AudioClip clip,
        Transform soundLocation,
        float volume,
        float minDistance,
        float maxDistance
    ) {
        if (clip == null || soundLocation == null) {
            return;
        }

        GameObject audioObject =
            new GameObject("Temporary3DAudio");

        audioObject.transform.position =
            soundLocation.position;

        AudioSource source =
            audioObject.AddComponent<AudioSource>();

        source.clip = clip;
        source.volume = volume;
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 1f;
        source.rolloffMode =
            AudioRolloffMode.Logarithmic;
        source.minDistance = minDistance;
        source.maxDistance = maxDistance;
        source.dopplerLevel = 0f;

        source.Play();

        Destroy(
            audioObject,
            clip.length + 0.1f
        );
    }

    private AudioClip GetRandomClip(AudioClip[] clips) {
        if (clips == null || clips.Length == 0) {
            return null;
        }

        for (int i = 0; i < clips.Length; i++) {
            AudioClip clip =
                clips[Random.Range(0, clips.Length)];

            if (clip != null) {
                return clip;
            }
        }

        return null;
    }
}