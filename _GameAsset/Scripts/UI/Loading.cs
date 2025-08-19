using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;
using GoogleMobileAds.Api;

public class Loading : MonoBehaviour
{
    public string sceneToLoad = "Home"; // Tên scene cần load
    public Image progressBar;
    //public Button startButton; // Thêm button từ Inspector
    //private AsyncOperation operation;
    public Image image;
    public float minimumLoadTime = 5f; // Thời gian tối thiểu để load scene
    //private float timer = 0f;

    void Start()
    {
        StartCoroutine(LoadSceneAsync());
    }

    IEnumerator LoadSceneAsync()
    {
        yield return new WaitForSeconds(0.1f);
        yield return SDKCaller.I.IECheckInternet();
        //UMPManager.I.InitUMP(null, () => GameLauncher.Instance.PauseGame(), () => GameLauncher.Instance.ResumeGame());
        //yield return new WaitUntil(() => UMPManager.I.IsCMPComplete == true);
        SDKCaller.I.InitAdsSDK();

        bool isLoadingComplete = false;
#if !UNITY_EDITOR
        if (GameLauncher.Instance.PlayerDataManager.TutorialCompleted)
            SDKCaller.I.ShowAppOpenFirstStart();
#endif
        DOVirtual.Float(0, 1, minimumLoadTime, loading =>
            {
                progressBar.fillAmount = loading;
            }
        ).SetEase(Ease.OutQuad)
        .SetDelay(0.5f)
        .OnComplete(() => isLoadingComplete = true);
#if !UNITY_EDITOR
        while (!SDKCaller.I.IsFirebaseInit || !isLoadingComplete)
        {
            yield return null;
        }
#endif
        LoadingComplete();
    }
    private void LoadingComplete()
    {
        SDKCaller.I.LoadRewardAndInter();
        SDKCaller.I.LoadBanner();
        SceneManager.LoadSceneAsync(sceneToLoad);
    }

    void OnDestroy()
    {
        DOTween.KillAll();
    }
}
