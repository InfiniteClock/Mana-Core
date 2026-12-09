using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public int SceneIndex;
 public void StartGame()
    {
        SceneManager.LoadScene(SceneIndex);
    }
}
