using UnityEngine;
#if USE_FIREBASEREMOTE
using Firebase.RemoteConfig;
#endif
using System.Threading.Tasks;
using System;
using System.Threading;
using Firebase.Extensions;

namespace LSCore.SDK
{
    public class FireBaseRemoteManager : MonoBehaviour
    {
        #if USE_FIREBASEREMOTE
        [SerializeField] RemoteData _remoteData;
        [SerializeField] bool _isFetchRemoteData;
        public bool IsFetchRemoteData => _isFetchRemoteData;
        public RemoteData _RemoteData => _remoteData;

        public bool IsFetchCompleted { get; private set; }
        [SerializeField] bool _isApplyLevelData;
        public bool IsApplyLevelData => _isApplyLevelData;
        public bool IsTestVersionMatch { get; private set; }
        public CancellationToken _CancellationToken;
        public CancellationTokenSource _CancellationTokenSource;
        // Begins the firebase initialization process and afterwards, opens the main menu.
        public int Variant { get; private set; }

        Task _fetchTask;
        public Task FetchRemoteData()
        {
            if (!_isFetchRemoteData)
                return Task.CompletedTask;

            var remote = FirebaseRemoteConfig.DefaultInstance;

            // These are the values that are used if we haven't fetched data from the
            // server
            // yet, or if we ask for values that the server doesn't have:
            //Dictionary<string, object> defaultsRemotedata = new();
            //defaultsRemotedata.Add(RemoteConfigKey.AdsInterInterval, 180);
            //defaultsRemotedata.Add(RemoteConfigKey.AdsEndGame, false);
            //defaultsRemotedata.Add(RemoteConfigKey.AdsMerge, false);
            //defaultsRemotedata.Add(RemoteConfigKey.FirstMerge, true);

            //remote.SetDefaultsAsync(defaultsRemotedata);
            //Debug.Log("Fetching data...");
            _CancellationTokenSource = new();
            _CancellationToken = _CancellationTokenSource.Token;
            //Debug.Log("running");

            //var fetchTask = remote.FetchAndActivateAsync();
            _fetchTask = remote.FetchAsync(TimeSpan.Zero).ContinueWithOnMainThread(FetchComplete, _CancellationToken);
            return _fetchTask;
        }
        public bool CheckAndCancleFetchData()
        {
            if (!_fetchTask.IsCompleted)
                _CancellationTokenSource.Cancel();

            return _fetchTask.IsCompleted;
        }
        public void ApplyData(FirebaseRemoteConfig remote)
        {
            IsFetchCompleted = true;
            ApplyRemoteData(remote);
        }
        private void FetchComplete(Task fetchTask)
        {
            if (!fetchTask.IsCompleted)
            {
                //Debug.LogError("Fetch data hasn't finished.");
                return;
            }

            var remoteConfig = FirebaseRemoteConfig.DefaultInstance;
            var info = remoteConfig.Info;
            if (info.LastFetchStatus != LastFetchStatus.Success)
            {
                //Debug.LogError($"{nameof(FetchComplete)} was unsuccessful\n{nameof(info.LastFetchStatus)}: {info.LastFetchStatus}");
                return;
            }
            
            // Fetch successful. Parameter values must be activated to use.
            remoteConfig.ActivateAsync()
              .ContinueWithOnMainThread(
                task => {
                    //Debug.LogWarning($"Remote data loaded and ready for use. Last fetch time {info.FetchTime}.");
                    ApplyData(remoteConfig);
                });

            foreach (var item in remoteConfig.AllValues)
            {
                Debug.Log(item.Key + "-" + item.Value.StringValue);
            }
        }

        void ApplyRemoteData(FirebaseRemoteConfig remoteConfig)
        {
            _remoteData.ABTestVariant = (int)remoteConfig.GetValue(RemoteConfigKey.ABTestVariant).LongValue;
            //SDKCaller.I.DisableAds = !_remoteData.IsEnableAds;
            SDKCaller.I.AdsInterInterval = _remoteData.IntervalAdsInter;
            SDKCaller.I.AdsInterIntervalButton = _remoteData. IntervalAdsInter;
            SDKCaller.I.IsForceInternet = _remoteData.ForceInternet;

            GameEvents.FetchDataComplete?.Invoke();
            SDKCaller.I.ShowAppOpenFirstStart();

            GameLauncher.Instance.PlayerDataManager.AbTestVersion = _remoteData.ABTestVariant;
            GameLauncher.Instance.SaveData();
        }

        public void CheckVersion()
        {
            if (_remoteData != null)
            {
                Debug.Log("remote data check");
            }
            else
            {
                Debug.Log("remote data null");
                _remoteData = new();
            }

            if (_remoteData.VersionCheck == GameLauncher.Instance.PlayerDataManager.firstAppVersion)
            {
                IsTestVersionMatch = true;
            }
            else
            {
                IsTestVersionMatch = false;
            }

            //if (GameDataManager.I.GameData.PlayerData.ABTest.AbTestVersion != _remoteData.ABTestVariant)
            //{
            //    GameDataManager.I.GameData.PlayerData.ABTest.AbTestVersion = _remoteData.ABTestVariant;
            //    GameDataManager.I.SaveData();
            //}
        }
        #endif
    }

    [Serializable]
    public class RemoteData
    {
        //public bool IsEnableAds = false;
        public bool ForceInternet;
        public int ABTestVariant = 0;
        public float IntervalAdsInter = 180;
        public string VersionCheck = "0.0.0";
    }

    public static class RemoteConfigKey
    {
        //public static string VersionCheck = "version_check";
        public static string ABTestVariant = "abtest_variant";
        //public static string AdsInterInterval = "inter_interval";
        //public static string LevelParam = "levelparam";
        //public static string ForceInternet = "force_internet";
        //public static string LevelShowInter = "level_show_inter";
        //public static string ResumeAds = "resume_ads";
        //public static string ShowOpenAds = "show_open_ads";
        //public static string ShowOpenAdsFirstOpen = "show_open_ads_first_open";
        //public static string RatingPopup = "rating_popup";
        //public static string ShowOpenAdsResume = "show_open_ads_resume";
        //public static string ShowMRECAdmob = "show_mrec_admob";
        //public static string IsEnableAds = "enable_ads";
    }
}