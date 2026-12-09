using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance;


    [Header("Pausable Objects")]
    public CameraLook cameraLook;
    public GameObject pauseMenu;
    public GameObject continueScreen;
    public Selectable firstSelectedOnDeath;
    public Selectable firstSelectedOnPause;
    
    

    [field: SerializeField]
    public bool gamePaused { get; private set; }
    public bool playerDead { get; private set; }
    private InputAction pauseInput;
    private InputAction cancelInput;
    private EventSystem eventSystem;

    private void Awake()
    {
        eventSystem = FindAnyObjectByType<EventSystem>();
    }
    private void Start()
    {
        if (Instance != null && Instance != this)
            Destroy(this);
        else 
            Instance = this;
    }

    private void OnEnable()
    {
        cancelInput = InputSystem.actions.FindAction("Crouch");
        pauseInput = InputSystem.actions.FindAction("Pause Game");
        pauseInput.performed += OnPause;
        cancelInput.performed += OnCancel;
    }
    private void OnDisable()
    {
        pauseInput.performed -= OnPause;
    }

    private void PauseGame()
    {
        gamePaused = !gamePaused;
        Time.timeScale = gamePaused ? 0.0f : 1.0f;

        pauseMenu.SetActive(gamePaused);
        eventSystem.SetSelectedGameObject(gamePaused ? firstSelectedOnPause.gameObject : null);

        cameraLook.PauseGame(gamePaused);
    }
    private void DeathPause(bool isDead)
    {
        playerDead = isDead;
        gamePaused = isDead;
        continueScreen.SetActive(isDead);
        eventSystem.SetSelectedGameObject(isDead ? firstSelectedOnDeath.gameObject : null);
        Time.timeScale = isDead ? 0f : 1f;
    }
    public void OnPause(InputAction.CallbackContext context) => PauseGame();
    public void OnCancel(InputAction.CallbackContext context)
    {
        if (gamePaused) PauseGame();
    }
    public void OnPause() => PauseGame();
    public void OnDie(bool isDead) => DeathPause(isDead);
}
