using UnityEngine;

// Plays all of the game's sounds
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
    [SerializeField] private float houndChaseMinDistance = 8f;
    [SerializeField] private float houndChaseMaxDistance = 45f;
    [SerializeField] private float playerFootstepMaxDistance = 12f;
    [SerializeField] private float doorMaxDistance = 22f;
    [SerializeField] private float gateMaxDistance = 35f;
    [SerializeField] private float pickupMaxDistance = 12f;

    [Header("Hound Audio")]
    [SerializeField, Range(0f, 1f)] private float houndChaseVolume = 1f;
    [SerializeField, Range(0f, 1f)] private float biteVolume = 0.85f;

    [Header("Pickup Volumes")]
    [SerializeField, Range(0f, 1f)] private float collectOrbVolume = 0.6f;
    [SerializeField, Range(0f, 1f)] private float collectPieceVolume = 0.3f;
    [SerializeField, Range(0f, 1f)] private float collectKeyVolume = 0.5f;

    [Header("Door Volumes")]
    [SerializeField, Range(0f, 1f)] private float doorOpenVolume = 0.4f;
    [SerializeField, Range(0f, 1f)] private float gateOpenVolume = 0.6f;

    [SerializeField] private AudioClip winClip;
    [SerializeField] private AudioClip loseClip;

    private AudioSource uiSource;
    private AudioSource ambientSource;
    private bool ambientEnabled;
    private float ambientTimer;

    // Create the audio sources for UI and ambience
    private void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        uiSource = Create2DAudioSource("UIAudioSource");
        ambientSource = Create2DAudioSource("AmbientAudioSource");
    }

    // Schedule the first ambient sound
    private void Start() {
        SetNextAmbientTimer();
    }

    // Play ambient sounds at random intervals
    private void Update() {
        if (!ambientEnabled || ambientClips == null || ambientClips.Length == 0 ||Time.timeScale <= 0f) 
            return;
        

        ambientTimer -= Time.deltaTime;
        if (ambientTimer > 0f) 
            return;
        
        if (ambientSource.isPlaying) {
            ambientTimer = 1f;
            return;
        }

        PlayRandomAmbient();
        SetNextAmbientTimer();
    }

    // Create a non-positional audio source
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

    // Pick a random delay for the next ambient sound
    private void SetNextAmbientTimer() {
        ambientTimer = Random.Range(ambientMinDelay,ambientMaxDelay);
    }

    // Turn ambient sounds on or off
    public void SetAmbientEnabled(bool enabled) {
        ambientEnabled = enabled;

        if (!enabled) {
            ambientSource.Stop();
            return;
        }
        SetNextAmbientTimer();
    }

    // Menu button sound
    public void PlayUIClick() {
        Play2D(uiClickClip, 0.8f);
    }

    // Game start sound
    public void PlayStartGame() {
        Play2D(startGameClip, 0.9f);
    }

    // One random ambient sound
    public void PlayRandomAmbient() {
        AudioClip clip = GetRandomClip(ambientClips);

        if (clip == null)
            return;

        ambientSource.PlayOneShot(clip,ambientVolume);
    }

    // Sound when the hound starts chasing
    public void PlayHoundChase(Transform soundLocation) {
        Play3D(houndChaseClip,soundLocation,houndChaseVolume, houndChaseMinDistance,houndChaseMaxDistance);
    }

    // Hound bite sound
    public void PlayBite() {
        Play2D(houndAttackClip,biteVolume);
    }

    // Hound footstep at its position
    public void PlayHoundFootstep(Transform soundLocation) {
        AudioClip clip = GetRandomClip(houndFootstepClips);
        Play3D(clip,soundLocation, 0.05f, 5f, 30f);
    }

    // Player footstep
    public void PlayPlayerFootstep(Transform soundLocation) {
        AudioClip clip = GetRandomClip(playerFootstepClips);

        Play3D(clip, soundLocation,0.05f,1f, 8f);
    }

    // Pickup sound, chosen by item type
    public void PlayPickup(ItemId itemId, Transform soundLocation ) {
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

        Play3D(clip, soundLocation, 0.2f, 2f,pickupMaxDistance);
    }

    // Door opening sound
    public void PlayDoorOpen(Transform soundLocation) {
        Play3D(doorOpenClip, soundLocation, 0.3f, 3f, doorMaxDistance);
    }

    // Gate opening sound
    public void PlayGateOpen(Transform soundLocation) {
        Play3D(gateOpenClip,soundLocation,1f, 4f,gateMaxDistance);
    }

    // Play a sound that is the same volume everywhere
    private void Play2D(AudioClip clip,float volume) {
        if (clip == null || uiSource == null)
            return;
        uiSource.PlayOneShot(clip,volume);
    }

    // Play a sound at a position in the world
    private void Play3D(AudioClip clip,Transform soundLocation,float volume, float minDistance, float maxDistance) {
        if (clip == null || soundLocation == null)
            return;

        GameObject audioObject = new GameObject("3DAudio");
        audioObject.transform.position =soundLocation.position;
        AudioSource source = audioObject.AddComponent<AudioSource>();

        source.clip = clip;
        source.volume = volume;
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 1f;
        source.rolloffMode = AudioRolloffMode.Logarithmic;
        source.minDistance = minDistance;
        source.maxDistance = maxDistance;
        source.dopplerLevel = 0f;

        source.Play();
        Destroy(audioObject,clip.length + 0.1f);
    }

    // Pick a random clip from a list
    private AudioClip GetRandomClip(AudioClip[] clips) {
        if (clips == null || clips.Length == 0)
            return null;

        for (int i = 0; i < clips.Length; i++) {
            AudioClip clip = clips[Random.Range(0, clips.Length)];
            if (clip != null)
                return clip;
        }
        return null;
    }

    // Win sound
    public void PlayWin() {
        Play2D(winClip, 0.85f);
    }

    // Game over sound
    public void PlayLose() {
        Play2D(loseClip, 0.95f);
    }
}