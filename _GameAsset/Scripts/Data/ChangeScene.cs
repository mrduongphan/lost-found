using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ChangeScene : MonoBehaviour
{
    [SerializeField] private UIManager uiManager;
    public Image uiLoading;
    public Image loadBar;
    public int noHomeMoney = 0;
    public GameObject gameoverPanel;
    public Button ModeButtonPlay;
    public GameObject MusicCheckbox;
    public GameObject SoundCheckbox;
    public GameObject UINewGame;
    public GameObject UIContinue;
    private void Start()
    {
        if (PlayerPrefs.GetInt("newgame", 0) ==1)
        {
            if(UINewGame != null)
            {
                UINewGame.SetActive(false);
                UIContinue.SetActive(true);
            }
        }
    }
    public void LoadMarket()
    {
        SDKCaller.I.HideBannerAds();
        GameLauncher.Instance.PlayerDataManager.CheckInMarket = true;
        GameLauncher.Instance.PlayerDataManager.CheckInSecurity = true;
        GameLauncher.Instance.PlayerDataManager.CheckInShop = true;
        SDKCaller.I.LogEvent("endday_" + PlayerData.Day);
        Debug.Log("LoadMarket + " + PlayerData.Day + 1);
        PlayerPrefs.SetInt("Day", PlayerData.Day + 1);
        PlayerPrefs.SetInt("Money", PlayerData.Money);
        StopAllCoroutines();
        SaveManager.Instance.SavePositions();
        if (!GameLauncher.Instance.PlayerDataManager.IsRewardADS) // Nếu bạn có hàm riêng cho Inter, hãy thay bằng hàm đó, ví dụ: SDKCaller.Instance._GMAdsManager.IsInterstitialReady()
        {
            SDKCaller.I.ShowInterAds();
        }
        SceneManager.LoadScene("Map");
    }
    public void LoadBackHome()
    {
        SceneManager.LoadScene("Home");
    }
    public void HomeSettingSound()
    {
        GameLauncher.Instance.PlayerDataManager.isPlayMusic = !GameLauncher.Instance.PlayerDataManager.isPlayMusic;
    }
    public void HomeSetMode(int mode)
    {
        PlayerPrefs.SetInt("GameMode", mode);
        Debug.Log(GameLauncher.Instance.PlayerDataManager.TutorialCompleted);
        ModeButtonPlay.onClick.RemoveAllListeners();
        ModeButtonPlay.onClick.AddListener(LoadTutorial);
    }
    public void SetActiveMusicCheckbox()
    {
        MusicCheckbox.SetActive(!MusicCheckbox.activeSelf);
    }
    public void SetActiveSoundCheckbox()
    {
        SoundCheckbox.SetActive(!SoundCheckbox.activeSelf);
    }
    public void LoadMain()
    {
        if (PlayerData.Money < 0)
        {
            gameoverPanel.SetActive(true);
            return;
        }
        Time.timeScale = 1;
        int currentDay = PlayerPrefs.GetInt("Day", 1); 
        int baseCost = 60;
        int increasePerDay = 10;
        int maxDayForIncrease = 10;

        // Tính số tiền bị trừ
        int effectiveDay = Mathf.Min(currentDay, maxDayForIncrease);
        int subtractAmount = baseCost + (effectiveDay - 1) * increasePerDay;
        Debug.Log("Subtract Amount: " + subtractAmount);
        PlayerData.Money -= subtractAmount;
        GameLauncher.Instance.PlayerDataManager.CheckInMarket = true;
        PlayerPrefs.SetInt("Money", PlayerData.Money);
        PlayerPrefs.SetInt("isActiveHome", 1);
       
        SDKCaller.I.LoadBanner();
        SDKCaller.I.ShowBannerAds();
        StartCoroutine(LoadSceneAsync("GamePlay"));

        //retore 
        // if (currentDay == 2)
        // {
        //
        //     LoadTutorial(); 
        //
        // }
        // else if (currentDay > 2)
        // {
        //     StartCoroutine(LoadSceneAsync("GamePlay"));
        // }

    }
    public void LoadTutorial()
    {
        Time.timeScale = 1;
        if (!GameLauncher.Instance.PlayerDataManager.TutorialCompleted)
        {
            StartCoroutine(LoadSceneAsync("Tutorial"));

        }
        else
        {
            StartCoroutine(LoadSceneAsync("GamePlay"));
        }
    }
   private IEnumerator LoadSceneAsync(string sceneName)
{
        
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
    asyncLoad.allowSceneActivation = false;

    if (uiLoading != null)
    {
        uiLoading.gameObject.SetActive(true); // Hiện thanh loading
        loadBar.fillAmount = 0;
    }

    while (asyncLoad.progress < 0.9f)
    {
        float targetProgress = Mathf.Clamp01(asyncLoad.progress / 0.9f);

        if (uiLoading != null)
            loadBar.fillAmount = targetProgress;

        yield return null;
    }

    // Khi load gần xong, đợi một chút cho mượt
    yield return new WaitForSeconds(0.6f);

    // Đảm bảo thanh loading đầy
    if (uiLoading != null)
        loadBar.fillAmount = 1f;

    // Load vào scene
    asyncLoad.allowSceneActivation = true;
}


    public void LoadHome()
    {
        bool bought = PlayerPrefs.GetInt("HasCourtOrder", 0) == 1;
        if (bought)
        {
            PlayerPrefs.SetInt("isActiveHome", 1);
            Debug.Log("HasCourtOrder: " + bought);
            Time.timeScale = 1;
            PlayerPrefs.SetInt("Money", PlayerData.Money);
            StartCoroutine(LoadSceneAsync("GamePlay"));


        }
        else
        {
            int noHomeMoney = PlayerPrefs.GetInt("noHomeMoney", 0);
            PlayerPrefs.SetInt("noHomeMoney", noHomeMoney + 1);
            PlayerPrefs.Save();
            Debug.Log("noHomeMoney: " + noHomeMoney);
            Time.timeScale = 1;
            PlayerPrefs.SetInt("Money", PlayerData.Money);
            StartCoroutine(LoadSceneAsync("GamePlay"));
        }

        GameLauncher.Instance.PlayerDataManager.CheckInMarket = true;

    }
    public void LoadGameOver() {
        Time.timeScale = 1;
        PlayerPrefs.DeleteKey("Money");
        PlayerPrefs.DeleteKey("Day");
        PlayerPrefs.DeleteKey("item");
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene("Home");
        PlayerPrefs.Save();
    }
    public void LoadScene()
    {
        Time.timeScale = 1;
        //SceneManager.LoadScene("new_map");
        if (GameLauncher.Instance.PlayerDataManager.SceneToLoad != null)
            StartCoroutine(LoadSceneAsync(GameLauncher.Instance.PlayerDataManager.SceneToLoad));
        else StartCoroutine(LoadSceneAsync("GamePlay"));
        //PlayerPrefs.SetInt("isActiveHome", 1);
        // PlayerPrefs.Save();
    }
}
