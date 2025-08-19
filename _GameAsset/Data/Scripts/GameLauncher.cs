using System;
using System.Collections.Generic;
using Asset.Scripts.Controller;
using JunAkin.UI;
using UnityEngine;

public class GameLauncher : MonoBehaviour
{
    [SerializeField] PlayerDataManager playerDataManager;
    public ItemDatabase itemDatabase;
    public bool LogEnabled;
    public bool IsCurrentVersion { get { return playerDataManager.DataPlayer.AppVersion.Equals(Application.version); } }
    public PlayerDataManager PlayerDataManager
    {
        get { return playerDataManager; }
        set { playerDataManager = value; }
    }
    public static GameLauncher Instance;

    int IsFirstPlay;
    private void Awake()
    {
        //English	Vietnamese	Portuguese	Russian	Turkish	Spanish	German	French
        if (Instance != null)
            return;
        Instance = this;
        Debug.unityLogger.logEnabled = LogEnabled;
        Application.targetFrameRate = 60;
        DontDestroyOnLoad(this);
        ResetUI();
        LoadDataPlayer();
        IsFirstPlay = PlayerPrefs.GetInt("firstplay", 0);
        Debug.Log($"Updated Camera Size: {Camera.main.orthographicSize}");
        Debug.LogError("Load - complete");
    }
    
    
    #region UI-Manager
    private void ResetUI()
    {
        
    }
    #endregion
    #region Data
    private void OnApplicationPause(bool pause)
    {
        if (pause)
        {
            SaveData();
        }
        
    }
    private void OnApplicationQuit()
    {
        if (IsFirstPlay == 0)
            PlayerPrefs.SetInt("firstplay", 1);
        SaveData();
    }
    private void LoadDataPlayer()
    {
        PlayerDataManager.OnStart();
        Debug.LogError("LoadDataPlayer");
    }
    public void SaveData()
    {
        if (playerDataManager != null)
            playerDataManager.SaveData();
    }
    #endregion
    private void OnEnable()
    {
        
    }
    private void OnDisable()
    {
    }
    public void PauseGame()
    {
        Time.timeScale = 0;
    }
    public void ResumeGame()
    {
        Time.timeScale = 1;
        
    }
    public void OnStartGame()
    {
        if (PlayerPrefs.GetInt("firstplay") == 0)
            PlayerPrefs.SetInt("firstplay", 1);
    }
    private float _lastOpen =0;
    private void OnApplicationFocus(bool focus)
    {
        if (focus)
        {
#if UNITY_IOS && !UNITY_EDITOR
            if (PlayerPrefs.GetInt("firstplay", 0) == 0 || !PlayerDataManager.isFirstOpenGame)
                return;
            Debug.Log("resume Game");
            ResumeGame();
            if (Time.time - _lastOpen >30)
            {
                SDKCaller.I.ShowAppOpenFirstStart();
                _lastOpen = Time.time;
            }
#endif
           
            
        }
    }
    
    
}
