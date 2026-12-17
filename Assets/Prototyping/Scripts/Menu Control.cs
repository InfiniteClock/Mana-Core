using UnityEngine;
using UnityEngine.UI;

public class MenuControl : MonoBehaviour
{
    public Selectable firstSelectedOnOpen;
    public Selectable closeMenuButton;
    public MenuControl parentMenu;
    public bool isFrontAndActive;

    public void OpenCloseMenu(bool active)
    {
        isFrontAndActive = active;

        // When opening this menu, set the selected object and update this to be the current menu
        if (active)
        {
            if (PauseManager.Instance != null)
            {
                PauseManager.SelectObject(firstSelectedOnOpen);
                PauseManager.SetCurrentMenu(this);
            }
        }
        // When closing this menu, if there is a parent menu, open that up 
        else if (parentMenu != null)
            parentMenu.OpenCloseMenu(true);


        gameObject.SetActive(active);
    }
}
