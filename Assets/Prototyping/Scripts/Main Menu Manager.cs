using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    
    public Selectable defaultSelection;
    public Slider masterVol;
    public Slider sfxVol;
    public Slider musicVol;
    public Slider camSensitivity;
    private EventSystem eventSystem;

    private void Awake()
    {
        eventSystem = FindAnyObjectByType<EventSystem>();
    }
    private void Start()
    {
        if (PlayerSettings.MasterVolume > 0f) masterVol.value = PlayerSettings.MasterVolume;
        if (PlayerSettings.SFXVolume > 0f) sfxVol.value = PlayerSettings.SFXVolume;
        if (PlayerSettings.MusicVolume > 0f) musicVol.value = PlayerSettings.MusicVolume;
        if (PlayerSettings.CameraSensitivity > 0f) camSensitivity.value = PlayerSettings.CameraSensitivity;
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
    public void MasterVolumeSetting() => PlayerSettings.SetMasterVolumeSetting(masterVol.value);
    public void SFXVolumeSetting() => PlayerSettings.SetSFXVolumeSetting(sfxVol.value);
    public void MusicVolumeSetting() => PlayerSettings.SetMusicVolumeSetting(musicVol.value);
    public void CameraSensitivitySetting() => PlayerSettings.SetCameraSensitivitySetting(camSensitivity.value);

}
