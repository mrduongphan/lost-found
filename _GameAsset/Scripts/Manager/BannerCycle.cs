using System.Collections;
using System.Collections.Generic;
using GoogleMobileAds.Api;
using UnityEngine;

public class BannerCycle : MonoBehaviour
{
    private Coroutine bannerCycleRoutine;
    public AdPosition adPosition;
    void Start()
    {
        StartBannerCycle();
    }

    void StartBannerCycle()
    {
        bannerCycleRoutine = StartCoroutine(CycleBannerRoutine());
    }

    IEnumerator CycleBannerRoutine()
    {
        while (true)
        {
            SDKCaller.I.LoadBanner();
            yield return new WaitForSeconds(2f);
            SDKCaller.I.ShowBannerAds(); // hoặc .CreateBannerAd()

            yield return new WaitForSeconds(60f); // mỗi 60 giây

        }
    }

    void OnDestroy()
    {
        if (bannerCycleRoutine != null)
            StopCoroutine(bannerCycleRoutine);
    }
}
