public static class PlayerSettings
{
    public static float MasterVolume { get; private set; }
    public static float SFXVolume { get; private set; }
    public static float MusicVolume { get; private set; }
    public static float CameraSensitivity { get; private set; }

    public static void SetMasterVolumeSetting(float value) => MasterVolume = value;
    public static void SetSFXVolumeSetting(float value) => SFXVolume = value;
    public static void SetMusicVolumeSetting(float value) => MusicVolume = value;
    public static void SetCameraSensitivitySetting(float value) => CameraSensitivity = value;
}
