using UnityEngine;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    [Header("Sprites")]
    [SerializeField] private Sprite soundOn;
    [SerializeField] private Sprite soundOff;
    [SerializeField] private Sprite vibrationOn;
    [SerializeField] private Sprite vibrationOff;

    [Space(30)]
    [SerializeField] private Image sound;
    [SerializeField] private Image vibration;

    [Space(30)]
    [SerializeField] private GameObject settingPanel;

    private void Start()
    {
        Init();
        GameC.Instance.OnLevelWin += CloseSettings;
        GameC.Instance.OnLevelLose += CloseSettings;
    }

    public void Init()
    {
        sound.sprite = SLS.Data.Settings.SoundEnabled.Value ? soundOn : soundOff;
        vibration.sprite = SLS.Data.Settings.VibrationEnabled.Value ? vibrationOn : vibrationOff;
        AudioManager.Instance.audioSource.enabled = SLS.Data.Settings.SoundEnabled.Value;
        Taptic.tapticOn = SLS.Data.Settings.VibrationEnabled.Value;
    }

    public void OnSoundClick()
    {
        var soundEnable = !SLS.Data.Settings.SoundEnabled.Value;
        SLS.Data.Settings.SoundEnabled.Value = soundEnable;

        sound.sprite = soundEnable ? soundOn : soundOff;
        AudioManager.Instance.audioSource.enabled = soundEnable;
    }

    public void OnVibrationClick()
    {
        var vibrationEnable = !SLS.Data.Settings.VibrationEnabled.Value;
        SLS.Data.Settings.VibrationEnabled.Value = vibrationEnable;

        vibration.sprite = vibrationEnable ? vibrationOn : vibrationOff;
        Taptic.tapticOn = vibrationEnable;
    }

    public void PrivacyPolicy()
    {
        Application.OpenURL("https://devgame.me/policy#h.hn0lb3lfd0ij");
    }

    private void CloseSettings()
    {
        settingPanel.SetInactive();
    }
}