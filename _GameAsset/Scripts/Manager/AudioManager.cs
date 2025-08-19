using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    [SerializeField] private AudioSource musicSource;
    private bool isMusicOn = true;

    void Awake()
    {
        Instance = this;
        LoadMusicSettings();
    }

    void Start()
    {
        UpdateMusicState();
    }

    public void ToggleMusic()
    {
        isMusicOn = !isMusicOn;
        GameLauncher.Instance.PlayerDataManager.isPlayMusic = isMusicOn;
        UpdateMusicState();
        UIManager.Instance.ToggleUIMusic();
    }

    public void ToggleSound()
    {
        UIManager.Instance.ToggleUISound();
    }
    private void LoadMusicSettings()
    {
        isMusicOn = GameLauncher.Instance.PlayerDataManager.isPlayMusic;
    }

    private void UpdateMusicState()
    {
        if (musicSource != null)
        {
            musicSource.mute = !isMusicOn;
        }
    }

    public bool IsMusicOn()
    {
        return isMusicOn;
    }
}
