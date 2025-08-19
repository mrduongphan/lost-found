using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialSetting : MonoBehaviour
{
    [SerializeField] private AudioSource musicSource;
    [SerializeField] GameObject _musicCheck;
    [SerializeField] GameObject _soundCheck;
    [SerializeField] GameObject _vibrateCheck;
    bool _isMusicOn;
    bool _isSoundOn;
    bool _isVibrateOn;
    void Start()
    {
        musicSource.mute = !GameLauncher.Instance.PlayerDataManager.isPlayMusic;
        UpdateUI();

    }

    public void ToggleMusic()
    {
        _isMusicOn = GameLauncher.Instance.PlayerDataManager.isPlayMusic;
        musicSource.mute = _isMusicOn;
        GameLauncher.Instance.PlayerDataManager.isPlayMusic = !_isMusicOn;
        UpdateUI();
    }

    public void ToggleSound()
    {
        _isSoundOn = GameLauncher.Instance.PlayerDataManager.isPlaySound;
        //musicSource.mute = !_isSoundOn;
        GameLauncher.Instance.PlayerDataManager.isPlaySound = !_isSoundOn;
        UpdateUI();
    }
    public void ToggleVibrate()
    {
        _isVibrateOn = GameLauncher.Instance.PlayerDataManager.isVibrator;
        //musicSource.mute = !_isSoundOn;
        GameLauncher.Instance.PlayerDataManager.isVibrator = !_isVibrateOn;
        UpdateUI();
    }

    private void UpdateUI()
    {
        _musicCheck.SetActive(GameLauncher.Instance.PlayerDataManager.isPlayMusic);
        _soundCheck.SetActive(GameLauncher.Instance.PlayerDataManager.isPlaySound);
        _vibrateCheck.SetActive(GameLauncher.Instance.PlayerDataManager.isVibrator);
    }

}
