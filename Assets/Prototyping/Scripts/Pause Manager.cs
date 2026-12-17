using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance;


    [Header("Pausable Objects")]
    public CameraLook cameraLook;
    public MenuControl pauseMenu;
    public MenuControl continueMenu;
    public MenuControl levelEnd;
    

    [field: SerializeField]
    public bool GamePaused { get; private set; }
    public bool PlayerDead { get; private set; }
    public MenuControl CurrentMenu { get; private set; }

    private InputAction pauseInput;
    private InputAction cancelInput;
    private InputAction navigateInput;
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

        PauseGame(false);
    }

    private void OnEnable()
    {
        cancelInput = InputSystem.actions.FindAction("Crouch");
        pauseInput = InputSystem.actions.FindAction("Pause Game");
        navigateInput = InputSystem.actions.FindAction("Navigate");
        pauseInput.performed += OnPause;
        cancelInput.performed += OnCancel;
        navigateInput.performed += OnNavigate;
    }
    private void OnDisable()
    {
        pauseInput.performed -= OnPause;
        cancelInput.performed -= OnCancel;
        navigateInput.performed -= OnNavigate;
    }
    private void Update()
    {
        if (GamePaused && eventSystem.currentSelectedGameObject == null && CurrentMenu != null)
            eventSystem.SetSelectedGameObject(CurrentMenu.firstSelectedOnOpen.gameObject);
    }
    public static void SetCurrentMenu(MenuControl menu)
    {
        Instance.CurrentMenu = menu;
    }
    public static void SelectObject(Selectable obj)
    {
        Instance.eventSystem.SetSelectedGameObject(obj.gameObject);
    }
    private void PauseGame(bool setPause)
    {
        GamePaused = setPause;
        Time.timeScale = setPause ? 0.0f : 1.0f;

        pauseMenu.OpenCloseMenu(setPause);

        if (cameraLook != null)
            cameraLook.PauseGame(setPause);

        Debug.Log("Pause State set to: " + GamePaused);
    }
    private void DeathPause(bool isDead)
    {
        PlayerDead = isDead;
        GamePaused = isDead;
        continueMenu.OpenCloseMenu(isDead);
        Time.timeScale = isDead ? 0f : 1f;
    }
    private void EndPause()
    {
        
        levelEnd.OpenCloseMenu(true);
        Time.timeScale = 0f;
    }
    public void OnPause(InputAction.CallbackContext context)
    {
        // If not paused, pause the game
        if (!GamePaused)
            PauseGame(true);
        // If we can't return to a previous menu, unpause the game
        else if (CurrentMenu.parentMenu == null)
            PauseGame(false);
        // Otherwise, just close the current menu and return to the previous one
        else
            CurrentMenu.OpenCloseMenu(false);
    }
    public void OnCancel(InputAction.CallbackContext context)
    {
        // If the game is paused and there is no prior menu, use the UI Cancel input to unpause
        if (GamePaused && CurrentMenu.parentMenu == null)
        {
            PauseGame(false);
        }
        // Otherwise, if paused, return to prior menu
        else if (GamePaused)
        {
            CurrentMenu.OpenCloseMenu(false);
        }
    }
    public void OnNavigate(InputAction.CallbackContext context)
    {
        if (GamePaused)
            if (eventSystem.currentSelectedGameObject == null)
                SelectObject(CurrentMenu.firstSelectedOnOpen);
    }
    public void OnDie(bool isDead) => DeathPause(isDead);
    public void OnEnd() => EndPause();
    public static void OnResume() => Instance.PauseGame(false);
}
