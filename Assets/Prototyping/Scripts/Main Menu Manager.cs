using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    public int SceneIndex;
    public Selectable defaultSelection;
    private EventSystem eventSystem;

    private void Awake()
    {
        eventSystem = FindAnyObjectByType<EventSystem>();
    }
    public void StartGame()
    {
        SceneManager.LoadScene(SceneIndex);
    }
    private void Update()
    {
        if (eventSystem.currentSelectedGameObject == null)
            eventSystem.SetSelectedGameObject(defaultSelection.gameObject);
    }
}
