using System;
using UnityEngine;
using GoogleMobileAds.Api;
using LSCore.SDK;
using Cysharp.Threading.Tasks;
using System.Collections.Generic;
#if USE_APPLYER
using AppsFlyerSDK;
#endif
#if UNITY_IOS
using UnityEngine.iOS;
#endif
public class GMAdsManager : MonoBehaviour
{
    [SerializeField] bool _isTestAds;
    [SerializeField] bool _isTestDevice;
    [SerializeField] List<string> testDevicesId;

    bool isShowInterstitial;
    Action OnBannerLoad;
    Action OnRewardRecive;
    Action OnAppOpenLoad;
    bool _isForeground;
    #region BANNER

#if UNITY_ANDROID
    [SerializeField] string _bannerUnitIdAND = "";
#elif UNITY_IPHONE
    string _bannerUnitIdIOS = "ca-app-pub-2606265644880781/9006094579";
#endif

    // string _bannerTestIdAnd = "ca-app-pub-3940256099942544/9214589741";
    // string _bannerTestIdIos = "ca-app-pub-3940256099942544/2435281174";
    
    public bool InitComplete { get; private set; }
    
    BannerView _bannerView;
    AdRequest _bannerAdRequest;
    
    bool _bannerLoaded;
    
    public void SetTestAdsOn()
    {
        _isTestAds = true;
    }
    public void SetTestAdsOff()
    {
        _isTestAds = false;
    }

    private void PauseGame()
    {
        /*if (AudioManager.I)
        {
            AudioManager.I.Mute();
            Debug.Log("PauseGame  - Mute"  );
        }*/
        Time.timeScale = 0;

    }

    private void ResumeGame()
    {
        /*if (AudioManager.I)
        {
            AudioManager.I.PlayAgain();
            Debug.Log("ResumeGame  - PlayAgain"  );
        }*/
        Time.timeScale = 1;
        AudioListener.pause = false;
    }
    public void InitAds()
    {
        if (_isTestDevice && !_isTestAds)
        {
            RequestConfiguration requestConfiguration = new RequestConfiguration();
            testDevicesId.ForEach(x => requestConfiguration.TestDeviceIds.Add(x));
            //requestConfiguration.TestDeviceIds.AddRange(testDevicesId);
            MobileAds.SetRequestConfiguration(requestConfiguration);
        }
        
        // Initialize the Google Mobile Ads SDK.
        MobileAds.Initialize((InitializationStatus initStatus) =>
        {
            InitComplete = true;
        });
    }

    public void ShowBanner()
    {
        if (_bannerView != null)
            _bannerView.Show();
    }
    public void HideBanner()
    {
        if (_bannerView != null)
            _bannerView.Hide();
    }
    public void DestroyBanner()
    {
        if (_bannerView != null)
            DestroyBannerView();
    }
    /// <summary>
    /// Creates the banner view and loads a banner ad.
    /// </summary>
    public void CreateBannerAd()
    {
        // If we already have a banner, destroy the old one.
        if (_bannerView != null)
            DestroyBannerView();
        string _bannerID;
    #if UNITY_ANDROID
        _bannerID = _bannerUnitIdAND;
        #elif UNITY_IPHONE
        _bannerID = _bannerUnitIdIOS;
#endif

        _bannerView = new BannerView(_bannerID, AdSize.Banner, AdPosition.Bottom);
        _bannerAdRequest = new AdRequest();
        _bannerView.LoadAd(_bannerAdRequest);
        ListenToBannerEvents();
    }
    private void ListenToBannerEvents()
    {
        // Raised when an ad is loaded into the banner view.
        _bannerView.OnBannerAdLoaded += () =>
        {
            if (!_bannerLoaded)
            {
                _bannerLoaded = true;
            }
        };
        // Raised when an ad fails to load into the banner view.
        _bannerView.OnBannerAdLoadFailed += (LoadAdError error) =>
        {
            if (error != null)
                Debug.LogError(error);

        };
        // Raised when the ad is estimated to have earned money.
        _bannerView.OnAdPaid += (AdValue adValue) =>
        {
            var revenue = adValue.Value / 1000000f;
            var impressionParameters = new[] {
                new Firebase.Analytics.Parameter("ad_platform", "AdMob"),
                new Firebase.Analytics.Parameter("ad_source", "admob"),
                new Firebase.Analytics.Parameter("ad_format","Banner"),
                new Firebase.Analytics.Parameter("value", revenue),
                new Firebase.Analytics.Parameter("currency", "USD"),
            };
            SDKCaller.I.LogEvent("ad_impression", impressionParameters);


            Dictionary<string, string> additionalParams = new Dictionary<string, string>();

        };

        // Raised when an ad opened full screen content.
        _bannerView.OnAdFullScreenContentOpened += () =>
        {

        };
        // Raised when the ad closed full screen content.
        _bannerView.OnAdFullScreenContentClosed += () =>
        {
        };
    }
    /// <summary>
    /// Destroys the banner view.
    /// </summary>
    public void DestroyBannerView()
    {
        if (_bannerView != null)
        {
            _bannerView.Destroy();
            _bannerView = null;
        }
    }
    #endregion

    #region AppOpen
#if UNITY_ANDROID
    [SerializeField] string _appOpenIdAnd = "";
    string _appOpenTestIdAnd = "ca-app-pub-3940256099942544/9257395921";

#elif UNITY_IPHONE
    string _appOpenIdIos = "ca-app-pub-2606265644880781/4368829654";
    //string _appOpenTestIdIos = "ca-app-pub-3940256099942544/5575463023";
#endif
    
    AppOpenAd _appOpenAds;

    public bool CheckAppOpen()
    {
        if (_appOpenAds != null)
            return _appOpenAds.CanShowAd();
        else
            return false;
    }
    public void ShowAppOpenAds()
    {
        if (_appOpenAds != null && !isShowInterstitial)
        {
            _appOpenAds.Show();
            SDKCaller.I.LogEvent("ad_op_shown");
        }
        else
        {
            LoadAppOpenAds();
        }
        SDKCaller.I.LogEvent("ad_op_request");

    }

    public void LoadAppOpenAds()
    {
        // Clean up the old ad before loading a new one.
        if (_appOpenAds != null)
        {
            _appOpenAds.Destroy();
            _appOpenAds = null;
        }

        //Debug.Log("Loading the app open ad.");

        // Create our request used to load the ad.
        var adRequest = new AdRequest();

        // send the request to load the ad.
        string adId = "";
        if (_isTestAds)
        {
        }
        else
        {
#if UNITY_IOS
            adId = _appOpenIdIos;
#elif UNITY_ANDROID
            adId = _appOpenIdAnd;
#endif
        }

        AppOpenAd.Load(adId, adRequest,
            (AppOpenAd ad, LoadAdError error) =>
            {
              // if error is not null, the load request failed.
              if (error != null || ad == null)
              {
                    Debug.LogError("app open ad failed to load an ad " +
                                   "with error : " + error);
                    //LoadAppOpenAds();
                    return;
              }

                //Debug.Log("App open ad loaded with response : "
                //          + ad.GetResponseInfo());

                _appOpenAds = ad;
                RegisterAOAEvent();
            });
    }
    public async UniTask AwaitOpenAds()
    {
        await UniTask.WaitUntil(() => _appOpenAds != null);
        await UniTask.WaitUntil(() => _appOpenAds.CanShowAd() == true);
    }
    public void RegisterAOAEvent()
    {
        if (_appOpenAds == null)
            return;

        // Raised when the ad is estimated to have earned money.
        _appOpenAds.OnAdPaid += (AdValue adValue) =>
        {
            var revenue = adValue.Value / 1000000f;
            var impressionParameters = new[]
            {
                new Firebase.Analytics.Parameter("ad_platform", "AdMob"),
                new Firebase.Analytics.Parameter("ad_source", "admob"),
                new Firebase.Analytics.Parameter("ad_format", "AppOpen"),
                new Firebase.Analytics.Parameter("value", revenue),
                new Firebase.Analytics.Parameter("currency", "USD"),
                //new Firebase.Analytics.Parameter("ad_unit_name","A" )//SDKCaller.I._fBaseRemote._RemoteData.ABTestVariant
            };
            SDKCaller.I.LogEvent("ad_impression", impressionParameters);

            Dictionary<string, string> additionalParams = new Dictionary<string, string>();
           
        };
        // Raised when an ad opened full screen content.
        _appOpenAds.OnAdFullScreenContentOpened += () =>
        {
            SDKCaller.I.LogEvent("ad_op_show");
            PauseGame();
        };
        // Raised when the ad closed full screen content.
        _appOpenAds.OnAdFullScreenContentClosed += () =>
        {
            ResumeGame();
            if (_appOpenAds != null)
                _appOpenAds.Destroy();
            LoadAppOpenAds();
            if (SDKCaller.I)
                SDKCaller.I.adsOpenIntervalCount = 0;
            
        };
        // Raised when the ad failed to open full screen content.
        _appOpenAds.OnAdFullScreenContentFailed += (AdError error) =>
        {
            LoadAppOpenAds();
            Debug.LogError(error);
        };
    }
#endregion

    #region Interstitial Ads
    // These ad units are configured to always serve test ads.
#if UNITY_ANDROID
    [SerializeField] string _interUnitIdAND = "";
    private string _adUnitId = "ca-app-pub-3940256099942544/1033173712";
#elif UNITY_IPHONE
    string _interUnitIOS = "ca-app-pub-2606265644880781/5681911324";
    //private string _adUnitId = "ca-app-pub-3940256099942544/4411468910";
#else
  private string _adUnitId = "unused";
#endif

    private InterstitialAd _interstitialAd;

    /// <summary>
    /// Loads the interstitial ad.
    /// </summary>
    public void LoadInterstitialAd()
    {
        // Clean up the old ad before loading a new one.
        if (_interstitialAd != null)
        {
            _interstitialAd.Destroy();
            _interstitialAd = null;
        }

        Debug.Log("Loading the interstitial ad.");

        // create our request used to load the ad.
        var adRequest = new AdRequest();
        string _interUnitAll;
#if UNITY_ANDROID
        _interUnitAll = _interUnitIdAND;
#elif UNITY_IPHONE
        _interUnitAll = _interUnitIOS;
#endif
        // send the request to load the ad.
        InterstitialAd.Load(_interUnitAll, adRequest,
            (InterstitialAd ad, LoadAdError error) =>
            {
                // if error is not null, the load request failed.
                if (error != null || ad == null)
                {
                    Debug.LogError("interstitial ad failed to load an ad " +
                                   "with error : " + error);
                    return;
                    
                }

                Debug.Log("Interstitial ad loaded with response : "
                          + ad.GetResponseInfo());

                _interstitialAd = ad;
                RegisterEventHandlers(_interstitialAd);

            });
    }
    /// <summary>
    /// Shows the interstitial ad.
    /// </summary>
    public void ShowInterstitialAd()
    {
        if (_interstitialAd != null && _interstitialAd.CanShowAd())
        {
            Debug.Log("Showing interstitial ad.");
            _interstitialAd.Show();
            isShowInterstitial = true;
            PauseGame();  
            SDKCaller.I.LogEvent("ad_fs_shown");
        }
        else
        {
            Debug.LogError("Interstitial ad is not ready yet.");
        }
        SDKCaller.I.LogEvent("ad_fs_request");
    }
    private void RegisterEventHandlers(InterstitialAd interstitialAd)
    {
        // Raised when the ad is estimated to have earned money.
        interstitialAd.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log(String.Format("Interstitial ad paid {0} {1}.",
                adValue.Value,
                adValue.CurrencyCode));
            var revenue = adValue.Value / 1000000f;

            var impressionParameters = new[]
            {
                new Firebase.Analytics.Parameter("ad_platform", "AdMob"),
                new Firebase.Analytics.Parameter("ad_source", "admob"),
                new Firebase.Analytics.Parameter("ad_format", "Interstitial"),
                new Firebase.Analytics.Parameter("value", revenue),
                new Firebase.Analytics.Parameter("currency", "USD"),
            };
            SDKCaller.I.LogEvent("ad_impression", impressionParameters);

            //Dictionary<string, string> additionalParams = new Dictionary<string, string>();
    
        };
        // Raised when an impression is recorded for an ad.
        interstitialAd.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Interstitial ad recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        interstitialAd.OnAdClicked += () =>
        {
            Debug.Log("Interstitial ad was clicked.");
        };
        // Raised when an ad opened full screen content.
        interstitialAd.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Interstitial ad full screen content opened.");
           
        };
        // Raised when the ad closed full screen content.
        interstitialAd.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Interstitial ad full screen content closed.");
            isShowInterstitial = false;
            
            if (SDKCaller.I)
            {
                SDKCaller.I.adsIntervalCount = 0;
            }

            ResumeGame();
            LoadInterstitialAd();
        };
        // Raised when the ad failed to open full screen content.
        interstitialAd.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("Interstitial ad failed to open full screen content " +
                           "with error : " + error);
            LoadInterstitialAd();
        };
        
    }
    #endregion
    
    #region Rewarded Ads
#if UNITY_ANDROID
    [SerializeField] private string _RewardAnd = "";
#elif UNITY_IPHONE
    private string _RewardIos = "ca-app-pub-2606265644880781/8475595624";
#else
  private string _adUnitId = "unused";
#endif
    private RewardedAd _rewardedAd;

    
    public bool IsRewardReady()
    {
        return _rewardedAd.CanShowAd();
    }
    /// <summary>
    /// Loads the rewarded ad.
    /// </summary>
    public void LoadRewardedAd()
    {
        // Clean up the old ad before loading a new one.
        if (_rewardedAd != null)
        {
            _rewardedAd.Destroy();
            _rewardedAd = null;
        }

        Debug.Log("Loading the rewarded ad.");

        // create our request used to load the ad.
        var adRequest = new AdRequest();
        string _RewardAll;
#if UNITY_ANDROID
        _RewardAll = _RewardAnd;
#elif UNITY_IPHONE
        _RewardAll = _RewardIos;
#endif
        // send the request to load the ad.
        RewardedAd.Load(_RewardAll, adRequest,
            (RewardedAd ad, LoadAdError error) =>
            {
                if (error != null)
                {
                    Debug.LogError("Rewarded ad failed to load an ad with error : " + error);
                    return;
                }
                // If the operation failed for unknown reasons.
                // This is an unexpected error, please report this bug if it happens.
                if (ad == null)
                {
                    Debug.LogError("Unexpected error: Rewarded load event fired with null ad and null error.");
                    return;
                }

                // The operation completed successfully.
                Debug.Log("Rewarded ad loaded with response : " + ad.GetResponseInfo());
                _rewardedAd = ad;
                RegisterEventHandlers(_rewardedAd);
            });
    }
    public void ShowRewardedAd()
    {
        const string rewardMsg = "Rewarded ad rewarded the user. Type: {0}, amount: {1}.";
        if (_rewardedAd != null && _rewardedAd.CanShowAd())
        {
            _rewardedAd.Show((Reward reward) =>
            {
                SDKCaller.I.LogEvent("ad_rw_shown");
                Debug.Log(String.Format(rewardMsg, reward.Type, reward.Amount));
            });
        }
        else
        {
            Debug.LogError("Rewarded ad is not ready yet.");
            LoadRewardedAd();
        }
    }
    
    public void RewardSubcribe(Action callback)
    {
        OnRewardRecive = null;
        OnRewardRecive = callback;
    }
    public void DestroyAd()
    {
        if (_rewardedAd != null)
        {
            Debug.Log("Destroying rewarded ad.");
            _rewardedAd.Destroy();
            _rewardedAd = null;
        }
    }
    private void RegisterEventHandlers(RewardedAd ad)
    {
        // Raised when the ad is estimated to have earned money.
        ad.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log(String.Format("Rewarded ad paid {0} {1}.",
                adValue.Value,
                adValue.CurrencyCode));
            var revenue = adValue.Value / 1000000f;
            var impressionParameters = new[] {
                new Firebase.Analytics.Parameter("ad_platform", "AdMob"),
                new Firebase.Analytics.Parameter("ad_source", "admob"),
                new Firebase.Analytics.Parameter("ad_format", "Rewarded"),
                new Firebase.Analytics.Parameter("value", revenue),
                new Firebase.Analytics.Parameter("currency", "USD"),
                //new Firebase.Analytics.Parameter("ad_unit_name","A" )
            };
            SDKCaller.I.LogEvent("ad_impression", impressionParameters);
            
           
            Dictionary<string, string> additionalParams = new Dictionary<string, string>();
        };
        // Raised when an impression is recorded for an ad.
        ad.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Rewarded ad recorded an impression.");
            OnRewardRecive?.Invoke();
        };
        // Raised when a click is recorded for an ad.
        ad.OnAdClicked += () =>
        {
            Debug.Log("Rewarded ad was clicked.");
        };
        // Raised when an ad opened full screen content.
        ad.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Rewarded ad full screen content opened.");
            PauseGame();
        };
        // Raised when the ad closed full screen content.
        ad.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Rewarded ad full screen content closed.");
            LoadRewardedAd();
            ResumeGame();
        };
        // Raised when the ad failed to open full screen content.
        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("Rewarded ad failed to open full screen content " +
                           "with error : " + error);
            LoadRewardedAd();
        };
    }
    #endregion
}
