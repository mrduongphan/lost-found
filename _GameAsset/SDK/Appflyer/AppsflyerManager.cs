using System.Collections;
using System.Collections.Generic;
#if USE_APPFLYER
using AppsFlyerSDK;
#endif
using UnityEngine;

public class AppsflyerManager : Singleton<AppsflyerManager>
{
#if USE_APPFLYER
    private void Awake()
    {
        AppsFlyer.setHost("", "appsflyersdk.com");
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        AppsFlyer.initSDK("hrJ4Yp6tkMkUhFSQrDcikV", "id6744018657");
        AppsFlyer.startSDK();
        AppsFlyerAdRevenue.start();
        AppsFlyerAdRevenue.setIsDebug(true);
        Debug.Log("AppsFlyerAdRevenue Started");
    }


    public static void PushAFEvent(string eventName)
    {
        Dictionary<string, string> eventValue = new Dictionary<string, string>();
        AppsFlyer.sendEvent(eventName, eventValue);
        Debug.Log($"af_sendEvent {eventName}");
    }
    public static void PushAFEvent(string eventName, Dictionary<string, string> eventValue)
    {
        AppsFlyer.sendEvent(eventName, eventValue);
    }
    #endif
}
