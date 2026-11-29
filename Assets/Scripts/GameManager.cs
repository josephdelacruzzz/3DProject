using System;
using UnityEngine;

public class GameManager : MonoBehaviour{
    public static GameManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform startSpawn;
    [Header("Lives")]
    [SerializeField] private int maxLives = 3;

    private int lives;
    private bool gameOver;

    public int Lives => lives;
    public bool GameOver => gameOver;

    public event Action<int> LivesChanged;

    private void Awake(){
        if (Instance != null && Instance != this){
            Destroy(gameObject);
            return;
        }

        Instance = this;
        lives = maxLives;
    }

    private void Start(){
        if (player == null) {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }

        LivesChanged?.Invoke(lives);
        Debug.Log($"Game started with {lives} lives.");
    }

    public void PlayerCaught() {
        if (gameOver)
            return;

        lives = Mathf.Max(lives - 1, 0);
        LivesChanged?.Invoke(lives);
        Debug.Log($"Player caught. Lives remaining: {lives}");

        if (lives <= 0){
            gameOver = true;
            Debug.Log("GAME OVER: Player ran out of lives.");
            return;
        }

        RespawnPlayer();
    }

    private void RespawnPlayer() {
        if (player == null || startSpawn == null) {
            Debug.LogError( "GameManager is missing the Player or Start Spawn.");
            return;
        }

        CharacterController controller = player.GetComponent<CharacterController>();

        if (controller != null)
            controller.enabled = false;

        player.SetPositionAndRotation(startSpawn.position,startSpawn.rotation);

        if (controller != null)
            controller.enabled = true;

        Debug.Log("Player respawned at the starting position.");
    }
}