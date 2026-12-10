using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    
    public Selectable defaultSelection;
    private EventSystem eventSystem;

    private void Awake()
    {
        eventSystem = FindAnyObjectByType<EventSystem>();
    }
    public void StartGame(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }
    private void Update()
    {
        if (eventSystem.currentSelectedGameObject == null)
            eventSystem.SetSelectedGameObject(defaultSelection.gameObject);
    }
}
