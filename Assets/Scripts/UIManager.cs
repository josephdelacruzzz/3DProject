using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour {
    public static UIManager Instance { get; private set; }

    [Header("Main Menu")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject controlsPanel;

    [Header("HUD")]
    [SerializeField] private GameObject hudPanel;
    [SerializeField] private Image[] lifeHearts;
    [SerializeField] private Sprite fullHeartSprite;
    [SerializeField] private Sprite emptyHeartSprite;
    [SerializeField] private GameObject handleIcon;
    [SerializeField] private GameObject bladeIcon;
    [SerializeField] private GameObject teethIcon;

    [Header("Game Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject bitePanel;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Player Input")]
    [SerializeField] private PlayerLook playerLook;
    [SerializeField] private PlayerMovement playerMovement;

    [Header("Bite Screen")]
    [SerializeField] private float biteScreenDuration = 0.45f;

    [Header("Interaction Prompt")]
    [SerializeField] private GameObject interactionPromptPanel;
    [SerializeField] private TextMeshProUGUI interactionPromptText;

    [SerializeField] private float promptFadeTime = 0.15f;

    private CanvasGroup promptGroup;
    private bool promptVisible;
    private string currentPrompt;
    private static bool startAfterReload;
    private Coroutine biteRoutine;
    private bool gameStarted;
    private bool paused;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 0f;

        // A CanvasGroup lets the whole prompt panel fade together
        if (interactionPromptPanel != null) {
            promptGroup = interactionPromptPanel.GetComponent<CanvasGroup>();

            if (promptGroup == null)
                promptGroup = interactionPromptPanel.AddComponent<CanvasGroup>();

            promptGroup.alpha = 0f;
        }

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null) {
            if (playerLook == null)
                playerLook = playerObject.GetComponent<PlayerLook>();
            if (playerMovement == null)
                playerMovement = playerObject.GetComponent<PlayerMovement>();
        }
    }

    private void Start() {
        SetPanel(mainMenuPanel, true);
        SetPanel(controlsPanel, false);
        SetPanel(hudPanel, false);
        SetPanel(pausePanel, false);
        SetPanel(bitePanel, false);
        SetPanel(winPanel, false);
        SetPanel(gameOverPanel, false);
        SetPanel(handleIcon, false);
        SetPanel(bladeIcon, false);
        SetPanel(teethIcon, false);
        ClearInteractionPrompt();

        if (GameManager.Instance != null) {
            GameManager.Instance.LivesChanged += UpdateLives;
            UpdateLives(GameManager.Instance.Lives);
        }
        SetUIInput();
        if (startAfterReload) {
            startAfterReload = false;
            StartGame();
        }
    }

    private void Update() {
        FadePrompt();

        if (!gameStarted || Keyboard.current == null)
            return;
        if (controlsPanel != null && controlsPanel.activeSelf)
            return;
        if (Keyboard.current.escapeKey.wasPressedThisFrame && !IsPanelActive(winPanel) && !IsPanelActive(gameOverPanel))
            TogglePause();
    }

    private void SetPanel(GameObject panel, bool active) {
        if (panel != null)
            panel.SetActive(active);
    }

    private bool IsPanelActive(GameObject panel) {
        return panel != null && panel.activeSelf;
    }

    private void SetUIInput() {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (playerLook != null)
            playerLook.enabled = false;
        if (playerMovement != null)
            playerMovement.enabled = false;
    }

    private void SetGameplayInput() {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        if (playerLook != null)
            playerLook.enabled = true;
        if (playerMovement != null)
            playerMovement.enabled = true;
    }

    public void StartGame() {
        gameStarted = true;
        paused = false;

        SetPanel(mainMenuPanel, false);
        SetPanel(controlsPanel, false);
        SetPanel(pausePanel, false);
        SetPanel(hudPanel, true);
        if (Audio.Instance != null) {
            Audio.Instance.PlayStartGame();
            Audio.Instance.SetAmbientEnabled(true);
        }

        Time.timeScale = 1f;
        SetGameplayInput();
    }

    public void OpenControls() {
        if (gameStarted) {
            SetPanel(pausePanel, false);
        } else {
            SetPanel(mainMenuPanel, false);
        }
        SetPanel(controlsPanel, true);
        SetUIInput();
    }

    public void CloseControls() {
        SetPanel(controlsPanel, false);
        if (gameStarted) {
            SetPanel(pausePanel, true);
        } else {
            SetPanel(mainMenuPanel, true);
        }
        SetUIInput();
    }

    public void TogglePause() {
        paused = !paused;
        if (Audio.Instance != null) {
            Audio.Instance.SetAmbientEnabled(!paused);
        }

        SetPanel(pausePanel, paused);
        Time.timeScale = paused ? 0f : 1f;

        if (paused) {
            SetUIInput();
        } else {
            SetGameplayInput();
        }
    }

    public void ResumeGame() {
        paused = false;
        if (Audio.Instance != null)
            Audio.Instance.SetAmbientEnabled(true);

        SetPanel(pausePanel, false);
        Time.timeScale = 1f;
        SetGameplayInput();
    }

    private void UpdateLives(int lives) {
        if (lifeHearts != null) {
            for (int i = 0; i < lifeHearts.Length; i++) {
                if (lifeHearts[i] == null)
                    continue;

                if (i < lives) {
                    lifeHearts[i].sprite = fullHeartSprite;
                    lifeHearts[i].color = Color.white;
                } else if (emptyHeartSprite != null) {
                    lifeHearts[i].sprite = emptyHeartSprite;
                    lifeHearts[i].color = Color.white;
                } else {
                    lifeHearts[i].sprite = fullHeartSprite;
                    lifeHearts[i].color = Color.gray;
                }
            }
        }
        if (lives <= 0)
            ShowGameOverScreen();
    }

    public void MarkItemCollected(ItemId itemId) {
        if (itemId == ItemId.KeyHandle) {
            SetPanel(handleIcon, true);
        } else if (itemId == ItemId.KeyBlade) {
            SetPanel(bladeIcon, true);
        } else if (itemId == ItemId.KeyTeeth) {
            SetPanel(teethIcon, true);
        }
    }

    public void ShowBiteScreen() {
        ClearInteractionPrompt();
        
        if (biteRoutine != null)
            StopCoroutine(biteRoutine);

        biteRoutine = StartCoroutine(BiteScreenRoutine());
    }

    private IEnumerator BiteScreenRoutine() {
        SetPanel(bitePanel, true);
        yield return new WaitForSecondsRealtime(biteScreenDuration);
        SetPanel(bitePanel, false);
        biteRoutine = null;
    }

    public void ShowWinScreen() {
        gameStarted = false;
        paused = false;
        Time.timeScale = 0f;
        if (Audio.Instance != null)
            Audio.Instance.SetAmbientEnabled(false);

        SetPanel(mainMenuPanel, false);
        SetPanel(controlsPanel, false);
        SetPanel(hudPanel, false);
        SetPanel(pausePanel, false);
        SetPanel(bitePanel, false);
        SetPanel(gameOverPanel, false);
        ClearInteractionPrompt();
        if (!IsPanelActive(winPanel) && Audio.Instance != null)
            Audio.Instance.PlayWin();
        SetPanel(winPanel, true);

        if (Audio.Instance != null)
            Audio.Instance.SetAmbientEnabled(false);

        SetUIInput();
    }

    public void ShowGameOverScreen() {
        gameStarted = false;
        Time.timeScale = 0f;
        if (Audio.Instance != null)
            Audio.Instance.SetAmbientEnabled(false);
        if (!IsPanelActive(gameOverPanel) && Audio.Instance != null)
            Audio.Instance.PlayLose();

        SetPanel(gameOverPanel, true);
        SetPanel(pausePanel, false);
        SetUIInput();
    }

    public void RestartGame() {
        startAfterReload = true;
        Time.timeScale = 1f;

        SceneManager.LoadScene( SceneManager.GetActiveScene().name);
    }

    public void ReturnToMainMenu() {
        startAfterReload = false;
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame() {
        Application.Quit();
    }

    private void OnDestroy() {
        if (GameManager.Instance != null)
            GameManager.Instance.LivesChanged -= UpdateLives;
    }

    public void SetInteractionPrompt(string message) {
        if (interactionPromptPanel == null || interactionPromptText == null) {
            return;
        }

        promptVisible = !string.IsNullOrWhiteSpace(message);

        // Keep the old text while fading out
        if (promptVisible) {
            interactionPromptText.text = message;
            interactionPromptPanel.SetActive(true);
        }
    }

    // Fades the prompt in or out, and hides the panel once fully faded
    private void FadePrompt() {
        if (promptGroup == null)
            return;

        float targetAlpha = promptVisible ? 1f : 0f;
        promptGroup.alpha = Mathf.MoveTowards(promptGroup.alpha, targetAlpha, Time.unscaledDeltaTime / promptFadeTime);

        if (!promptVisible && promptGroup.alpha <= 0f)
            interactionPromptPanel.SetActive(false);
    }

    public void ClearInteractionPrompt() {
        SetInteractionPrompt(string.Empty);
    }
}