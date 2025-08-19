using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
//using AppsFlyerSDK;
using Firebase.Analytics;
using Firebase.Extensions;
using GoogleMobileAds.Api;
using LSCore.SDK;
using UnityEngine;

public class SDKCaller : Singleton<SDKCaller>
{
    [Space]
    [Header("--------EDITOR--------")]
    //[SerializeField] bool disableAds;
    public FireBaseAnalyticsManager _fBaseAnalytics;
    //public FireBaseRemoteManager _fBaseRemote;
    public GMAdsManager _GMAdsManager;
    [HideInInspector] public bool IsFirebaseInit;
    [HideInInspector] public bool IsForceInternet;

    #region ADS CONTROL
    [Space]
    [Header("==========ADS CONTROL==========")]
    [Sirenix.OdinInspector.ReadOnly] public float adsOpenIntervalCount;
    [SerializeField] float adsOpenInterInterval;
    public float AdsOpenInterInterval { get { return adsOpenInterInterval; } set { adsOpenInterInterval = value; } }
    public bool GetAdsOpenIntervalRule()
    {
        if (adsOpenIntervalCount >= adsOpenInterInterval)
            return true;
        else
            return false;
    }

    [Sirenix.OdinInspector.ReadOnly] public float adsIntervalCount;
    [SerializeField] float adsInterInterval;
    public float AdsInterInterval { get { return adsInterInterval; } set { adsInterInterval = value; } }
    public void SetAdsInterIntervalCount(float interval) { adsIntervalCount = interval; }
    public bool GetAdsIntervalRule()
    {
        if (adsIntervalCount >= adsInterInterval)
            return true;
        return false;
    }
    [Sirenix.OdinInspector.ReadOnly] public float adsIntervalButtonCount;
    [SerializeField] float adsInterIntervalButton;
    public float AdsInterIntervalButton { get { return adsInterIntervalButton; } set { adsInterIntervalButton = value; } }
    public void SetAdsInterIntervalButtonCount(float interval) { adsIntervalButtonCount = interval; }
    public bool GetAdsIntervalButtonRule()
    {
        if (adsIntervalButtonCount >= adsInterIntervalButton)
            return true;
        else
            return false;
    }
    #endregion
    public bool FirstOpenGame { get; private set; }
    public async void InitAdsSDK()
    {
        _GMAdsManager.InitAds();
        await Firebase.FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            var dependencyStatus = task.Result;
            if (dependencyStatus == Firebase.DependencyStatus.Available)
            {
                FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
                //_fBaseRemote.FetchRemoteData();
                // Set a flag here to indicate whether Firebase is ready to use by your app.
                IsFirebaseInit = true;

            }
            else
            {
                Debug.LogError($"Could not resolve all Firebase dependencies {dependencyStatus}");
                // Firebase Unity SDK is not safe to use here.
            }
        });

    }
    public async void ShowAppOpenFirstStart()
    {
        if (GameLauncher.Instance.PlayerDataManager.NoAds)
            return;
        _GMAdsManager.LoadAppOpenAds();
        await _GMAdsManager.AwaitOpenAds();
        //if (GameLauncher.Instance.PlayerDataManager.isFirstOpenGame)
        _GMAdsManager.ShowAppOpenAds();

        FirstOpenGame = true;
    }
    public void LoadRewardAndInter()
    {
        _GMAdsManager.LoadInterstitialAd();
        _GMAdsManager.LoadRewardedAd();
    }

    public void LoadBanner()
    {
        if (GameLauncher.Instance.PlayerDataManager.NoAds)
            return;
        _GMAdsManager.CreateBannerAd();
    }
    public void ShowBannerAds()
    {
        if (GameLauncher.Instance.PlayerDataManager.NoAds)
            return;
        _GMAdsManager.ShowBanner();

    }

    public void HideBannerAds()
    {
        _GMAdsManager.HideBanner();

    }
    public void ShowOpenAds()// show Open Ads
    {
        if (GameLauncher.Instance.PlayerDataManager.NoAds)
            return;
        _GMAdsManager.ShowAppOpenAds();
        AudioListener.pause = true;
    }

    public void CheckAndShowInterAds()
    {
        if (GameLauncher.Instance.PlayerDataManager.NoAds)
            return;
        if (GetAdsIntervalRule())
        {
            Debug.Log("CheckAndShowInterAds");
            _GMAdsManager.ShowInterstitialAd();
        }
    }
    public void ShowInterAds()
    {
        if (GameLauncher.Instance.PlayerDataManager.NoAds)
            return;
        Debug.Log("ShowInterAds");
        _GMAdsManager.ShowInterstitialAd();
        AudioListener.pause = true;
    }
    
    public void RewardSubscribe(Action callback)
    {
        _GMAdsManager.RewardSubcribe(callback);
    }
    public void ShowRewardedAds()
    {
        _GMAdsManager.ShowRewardedAd();
        AudioListener.pause = true;
    }
    public bool CheckRewardState()
    {
        LogEvent("ad_rw_request");
        if (_GMAdsManager.IsRewardReady())
            return true;
        return false;
    }

    #region EventLog
    public void LogEvent(string name)
    {
        _fBaseAnalytics.LogEvent(name);
    }
    public void LogEvent(string name, Firebase.Analytics.Parameter param)
    {
        _fBaseAnalytics.LogEvent(name, param);
    }
    public void LogEvent(string name, Firebase.Analytics.Parameter[] paramss)
    {
        _fBaseAnalytics.LogEvent(name, paramss);
    }
#if USE_APPFLYER
    public void AppsFlyerEvent(string name, Dictionary<string, string> param)
    {
        if (param == null)
        {
            param = new Dictionary<string, string>();
        }

        AppsFlyer.sendEvent(name, param);

#if UNITY_EDITOR
        string paramStr = string.Join(", ", param.Select(kvp => $"{kvp.Key}:{kvp.Value}"));
        Debug.Log($"[Appsflyer] Event Name: {name} | Params: {paramStr}");
#endif
    }
#endif
    #endregion

    #region CheckInternet

    public IEnumerator IECheckInternet()
    {
        if (!Application.isEditor)
        {
            while (!GetInternetState())
            {
                if (!PopupNoti.I.GetInternetPopupActive())
                    PopupNoti.I.ShowInternetPopup();
                yield return null;
            }
            PopupNoti.I.DisableInternetPopup();
        }
    }
    public bool GetInternetState()
    {
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            Debug.LogWarning("Internet is not reachable");
            return false;
        }
        else
        {
            Debug.LogWarning("Internet is reachable");
            return true;
        }
    }

    #endregion
    void Update()
    {
        //adsIntervalButtonCount += Time.deltaTime;
        adsIntervalCount += Time.deltaTime;
        //adsOpenIntervalCount += Time.deltaTime;
    }
}
