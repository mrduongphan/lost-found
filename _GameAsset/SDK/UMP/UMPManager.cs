using GoogleMobileAds.Ump.Api;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_IOS
using Unity.Advertisement.IosSupport;
#endif

public class UMPManager : Singleton<UMPManager>
{
    [SerializeField]
    private bool _isDebug;

    [SerializeField]
    private List<string> _testDeviceIds;

    private Action _callback;
    private Action _pauseFunc;
    private Action _resumeFunc;

    public bool IsCMPComplete { get; private set; }
    protected override void Awake()
    {
        base.Awake();
#if UNITY_IOS
        // Check the user's consent status.
        // If the status is undetermined, display the request request:
        if (ATTrackingStatusBinding.GetAuthorizationTrackingStatus() == ATTrackingStatusBinding.AuthorizationTrackingStatus.NOT_DETERMINED)
        {
            ATTrackingStatusBinding.RequestAuthorizationTracking();
        }
#endif
    }

    public void InitUMP(Action callback = null, Action pauseFunc = null, Action resumeFunc = null)
    {
#if UNITY_EDITOR
        Init();
        return;
#endif
        _callback = callback;
        _pauseFunc = pauseFunc;
        _resumeFunc = resumeFunc;

#if UNITY_ANDROID
        Init();
#elif UNITY_IOS
        StartCoroutine(WaitForATTDetermined());
#endif

    }

#if UNITY_IOS
    private IEnumerator WaitForATTDetermined()
    {
        yield return new WaitForSeconds(0.1f);
        var status = ATTrackingStatusBinding.GetAuthorizationTrackingStatus();
        while (status == ATTrackingStatusBinding.AuthorizationTrackingStatus.NOT_DETERMINED)
        {
            status = ATTrackingStatusBinding.GetAuthorizationTrackingStatus();
            // Time.timeScale = 0;
            yield return new WaitForEndOfFrame();
        }
        Time.timeScale = 1;
        yield return new WaitForEndOfFrame();
        Init();
    }
#endif

    private void Init()
    {
        ConsentRequestParameters request;

        if (_isDebug)
        {
            var debugSettings = new ConsentDebugSettings
            {
                DebugGeography = DebugGeography.EEA,
                TestDeviceHashedIds = _testDeviceIds
            };

            request = new ConsentRequestParameters
            {
                TagForUnderAgeOfConsent = false,
                ConsentDebugSettings = debugSettings,
            };
        }
        else
        {
            request = new ConsentRequestParameters
            {
                TagForUnderAgeOfConsent = false,
            };
        }

        ConsentInformation.Update(request, OnConsentInfoUpdated);
    }

    private void OnConsentInfoUpdated(FormError consentError)
    {
        if (consentError != null)
        {
            SetCPMComplete();
            _callback?.Invoke();
            Debug.LogWarning(consentError.Message);
            return;
        }

        PauseGame();
        
        ConsentForm.LoadAndShowConsentFormIfRequired((FormError consentError) =>
        {
            Debug.LogWarning("Show CMP");
            Debug.LogWarning(ConsentInformation.IsConsentFormAvailable());

            ResumeGame();
            SetCPMComplete();

            if (consentError != null)
            {
                _callback?.Invoke();
                Debug.LogWarning(consentError.Message);
                return;
            }
            
            if (ConsentInformation.CanRequestAds())
            {
                _callback?.Invoke();
            }
        });
    }

    private void PauseGame()
    {
        _pauseFunc?.Invoke();
    }

    private void ResumeGame()
    {
        _resumeFunc?.Invoke();
    }
    void SetCPMComplete()
    {
        Debug.Log("SetCPMComplete");
        IsCMPComplete = true;
    }
}
