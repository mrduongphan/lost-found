using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Asset.Scripts.Controller;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum GameMode
{
    Easy,
    Normal
}
public class GameManager : MonoBehaviour
{
    [SerializeField] GameObject CameraPhone;
    [SerializeField] GameObject CameraTablet;
    [Header("----------MONEY PREFAB-----------")]
    public GameObject MoneyPrefab;
    [Header("----------MODE GAME--------------")]
    public GameMode gameMode = GameMode.Easy;
    [Header("----------TIME SETTING-----------")]
    [SerializeField] private float TimeSetting = 180;
    public bool isGameActive = true; // new 
    [SerializeField] private GameObject x2MoneyButton;
    [SerializeField] private GameObject endDayButton;
    public RectTransform buttonStatic;
    [SerializeField] private Image note;
    [SerializeField] private GameObject handStatic;
    [SerializeField] private GameObject handEndDay;
    public float timeRemaning { get; set; }
    public static GameManager Instance;
    [Header("---------SCRIPTABEL ITEMDATA-----------")]
    public ItemDatabase itemDatabase;
    public Dictionary<int, Vector3> InactiveItem = new Dictionary<int, Vector3>();
    public Dictionary<int, Vector3> ActiveItem = new Dictionary<int, Vector3>();
    public Dictionary<int, Vector3> ItemWaitDict = new Dictionary<int, Vector3>();
    [Header("----------BOARD TRANSFORM--------------")]
    public Transform board;
    [Header("----------AUDIO MANAGER----------------")]
    [SerializeField] private AudioManager audioManager;

    public int thermometerValue { get; set; }
    [Header("-----------UI--------------------------")]
    [SerializeField] private int maxThermometerValue;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private Image thermometerBar;
    [Header("Clock")]
    [SerializeField] RectTransform Clock;
    [SerializeField] RectTransform ClockTarget;
    [HideInInspector]
    public int MoneyEarned { get; set; } = 0;
    [Header("-----------TIME BREAK POPUP----------------")]
    [SerializeField] private GameObject timeBreakPopup;
    [SerializeField] private PopupAnimator popupAnimator;
    [SerializeField] private TMP_Text tearTimeTXT;
    [SerializeField] private GameObject SetFixBoxBelt;
    void Awake()
    {
        Instance = this;
        SetModeGame();
        PlayerPrefs.SetInt("newgame", 1);
        PlayerData.Money = PlayerPrefs.GetInt("Money", 0);
        PlayerData.Day = PlayerPrefs.GetInt("Day", 1);

        // Detect phone/tablet in landscape: phone thường có tỉ lệ >= 1.6, tablet nhỏ hơn
        float aspect = Screen.width / (float)Screen.height;
        bool isPhone = aspect >= 1.6f;
        CameraPhone.SetActive(isPhone);
        CameraTablet.SetActive(!isPhone);
        if (!isPhone)
            SetFixBoxBelt.transform.position = new Vector3(0, 0, -0.494f);
    }
    void Start()
    {
        //spawn đồ hôm trước
        GameLauncher.Instance.PlayerDataManager.isFirstOpenGame = true;
        SaveManager.Instance.LoadAndInstantiateItems();
        RemoveItemFromDict(ActiveItem, 0);
        for (int i = 0; i < itemDatabase.items.Count; i += 1)
        {
            if (!ActiveItem.ContainsKey(itemDatabase.items[i].id))
            {
                InactiveItem.Add(itemDatabase.items[i].id, Vector3.zero);
            }
        }
        GameLauncher.Instance.PlayerDataManager.itemBlack.Clear();
        //set tỉ lệ
        RandomData.SetItemRate();
        //UI
        UIManager.Instance.UpdateMoneyText();
        endDayButton.SetActive(false);
        x2MoneyButton.SetActive(false);
        note.gameObject.SetActive(false);
        handStatic.SetActive(false);
        //routine
        UpdateTimerPlay();
        UpdateBoard();
        StartCoroutine(UpdateTimer());
        if (PlayerData.Money <0)
            UIManager.Instance.GameOver();
        //bonus đầu ngày
        if (PlayerData.Day == 1)
            SpawnMoney(20);
        else
            SpawnMoney(PlayerData.Day * 20 * 5 / 4);
        GameLauncher.Instance.PlayerDataManager.SceneToLoad = "GamePlay";
        GameLauncher.Instance.PlayerDataManager.IsRewardADS = false;
        ShowAdsIn();
    }
    #region Spawn Money Object
    private List<Vector3> moneyPositions = new List<Vector3>();
    private const float SPAWN_X = -64f;
    private const float SPAWN_Y = 5f;
    private const float START_Z = 5f;
    private const float MONEY_SPACING_Z = 5f;
    private const float MONEY_SPACING_X = 10f;
    private const int MONEY_PER_COLUMN = 7;
    private const int MAX_COLUMNS = 3;

    public void SpawnMoney(int amout)
    {
        Vector3 spawnPos = FindEmptyMoneyPosition();

        // Check if grid is full
        if (spawnPos == Vector3.zero)
            return;

        GameObject money = Instantiate(MoneyPrefab, spawnPos * 0.03f, MoneyPrefab.transform.rotation);
        money.GetComponent<MoneyButton>().SetMoney(amout);

        // Track the position
        moneyPositions.Add(spawnPos);

        // Add listener to remove position when money is destroyed
        money.GetComponent<MoneyButton>().OnDestroyed += () =>
        {
            moneyPositions.Remove(spawnPos);
        };
    }

    private Vector3 FindEmptyMoneyPosition()
    {
        int currentColumn = moneyPositions.Count / MONEY_PER_COLUMN;

        // Check if we've exceeded max columns
        if (currentColumn >= MAX_COLUMNS)
        {
            return Vector3.zero; // Or handle full grid case
        }

        float currentX = SPAWN_X + (currentColumn * MONEY_SPACING_X);

        // Find empty position in current column
        for (float z = START_Z; z <= START_Z + (MONEY_PER_COLUMN * MONEY_SPACING_Z); z += MONEY_SPACING_Z)
        {
            Vector3 testPos = new Vector3(currentX, SPAWN_Y, z);
            if (!moneyPositions.Any(pos =>
                Mathf.Approximately(pos.x, testPos.x) &&
                Mathf.Approximately(pos.z, testPos.z)))
            {
                return testPos;
            }
        }

        // If current column is full, start new column
        currentX = SPAWN_X + ((currentColumn + 1) * MONEY_SPACING_X);
        return new Vector3(currentX, SPAWN_Y, START_Z);
    }
    #endregion
    #region GamePlay
    public void UpdateMoney(int amout)
    {
        PlayerData.Money += amout;
        UIManager.Instance.UpdateMoneyText();
        MoneyEarned = PlayerData.Money - PlayerPrefs.GetInt("Money");
        if (PlayerData.Money <= 0)
            UIManager.Instance.GameOver();
    }
    public void SetModeGame()
    {
        if (PlayerPrefs.GetInt("GameMode", 0) == 0)
        {
            gameMode = GameMode.Easy;
        }
        else gameMode = GameMode.Normal;
    }
    private void UpdateTimerPlay()
    {
        bool bought = PlayerPrefs.GetInt("HasWallClock", 0) == 1;
        if (bought)
        {
            timeRemaning = TimeSetting + 20;
        }
        else
        {
            timeRemaning = TimeSetting;
        }
    }
    IEnumerator UpdateTimer()
    {
        while (timeRemaning > 0)
        {
            timeRemaning -= 1;
            if (timeRemaning == 25)
            {
                Vector3 originalPosition = Clock.position;
                Vector3 originalScale = Clock.localScale;

                Sequence clockSequence = DOTween.Sequence();
                clockSequence.Append(Clock.DOScale(Vector3.one * 5f, 0.7f))
                           .Join(Clock.DOMove(ClockTarget.position, 0.7f))
                           .AppendInterval(0.5f) // Wait for 1 second at target
                           .Append(Clock.DOMove(originalPosition, 0.7f))
                           .Join(Clock.DOScale(originalScale, 0.7f));
                UIManager.Instance.BlinkClockText();
            }
            UIManager.Instance.UpdateClockText((int)timeRemaning);
            yield return new WaitForSeconds(1);
        }
        isGameActive = false;
        endDayButton.SetActive(true);
        x2MoneyButton.SetActive(true);
        note.gameObject.SetActive(true);
        int currentDay = PlayerPrefs.GetInt("Day", 1);
        if (currentDay == 1)
        {
            handEndDay.SetActive(true);
            handStatic.SetActive(true);
        }
        buttonStatic.DORotate(new Vector3(0, 0, 10f), 0.05f).SetLoops(20, LoopType.Yoyo).SetEase(Ease.InOutSine);
        UIManager.Instance.ShowPopup();
    }
    private void UpdateBoard()
    {
        int bought = PlayerPrefs.GetInt("HasTableExpansion", 0);
        if (bought == 0)
        {
            board.localScale = new Vector3(board.localScale.x / 1.6f, board.localScale.y, board.localScale.z);
            board.position = new Vector3(-1.2f, board.position.y, board.position.z);
        }
        else
        {
            if (bought == 1)
            {
                board.localScale = new Vector3(board.localScale.x / 1.4f, board.localScale.y, board.localScale.z);
            }
            else if (bought == 2)
            {
                board.localScale = new Vector3(board.localScale.x / 1.2f, board.localScale.y, board.localScale.z);
            }
            else if (bought == 3)
            {
                board.localScale = new Vector3(board.localScale.x / 1f, board.localScale.y, board.localScale.z);
            }
        }
    }
    #endregion
    #region  ADS control
    public void ShowAdsBlockRob()
    {
        SDKCaller.I.RewardSubscribe(CustomerManager.Instance.BlockRob);
        SDKCaller.I.ShowRewardedAds();
    }
    private void ShowAdsIn()
    {
        if (UIManager.Instance._canSpawn && PlayerData.Day>=3)
        {
            StartCoroutine(ShowTimeBreakAndAds());
        }
        else Debug.Log("no ads");
    }

    private IEnumerator ShowTimeBreakAndAds()
    {
        timeBreakPopup.SetActive(true);
        int countdown = 90;
        while (countdown >= 0)
        {
            UIManager.Instance.UpdateTimeTear((90 - (float)countdown) / 90, countdown);
            countdown -= 1;
            if (countdown == 0)
            {
                SDKCaller.I.ShowInterAds();
                popupAnimator.Hide();
                yield return new WaitForSecondsRealtime(15f);
                countdown = 90;
            }
            if (countdown == 3)
            {
                popupAnimator.Show();
            }
            tearTimeTXT.text = countdown.ToString();
            yield return new WaitForSecondsRealtime(1f);

        }
    }

    public void RewardADSX2Money()
    {
        SDKCaller.I.RewardSubscribe(AddReward);
        SDKCaller.I.ShowRewardedAds();

    }
    private void AddReward()
    {
        UIManager.Instance.ShowPopupReward(MoneyEarned);
        x2MoneyButton.SetActive(false);
        UpdateMoney(MoneyEarned);
        GameLauncher.Instance.PlayerDataManager.IsRewardADS = true;
    }
    public void CheckInternet()
    {
        if (SDKCaller.I.GetInternetState())
        {

        }
    }
    #endregion

    #region Dictionary handler
    public void AddItemToDict(Dictionary<int, Vector3> ItemDict, int id)
    {
        if (!ItemDict.ContainsKey(id))
        {
            ItemDict.Add(id, Vector3.zero);
        }
    }

    public void RemoveItemFromDict(Dictionary<int, Vector3> ItemDict, int id)
    {
        ItemDict.Remove(id);
    }

    public int GetRandomKeyDict(Dictionary<int, Vector3> ItemDict)
    {
        float randomChance = UnityEngine.Random.Range(0f, 1f);

        if (PlayerData.Day >= 6)
        {
            if (randomChance <= 0.35f)
            {
                return ItemDict.Keys.Max();
            }
        }
        else if (PlayerData.Day >= 4)
        {
            if (randomChance <= 0.20f)
            {
                return ItemDict.Keys.Max();
            }
        }
        else
        {
            List<int> keysUnder89 = ItemDict.Keys
                .Where(k => k < 89)
                .ToList();
            if (keysUnder89.Count > 0)
            {
                int randomIndex = UnityEngine.Random.Range(0, keysUnder89.Count);
                int randomKey = keysUnder89[randomIndex];
                return randomKey;
            }
        }
        return ItemDict.Keys.ElementAt(UnityEngine.Random.Range(0, ItemDict.Count));
    }
    #endregion
    public void UpdateThermometer()
    {
        if (thermometerValue <= 0)
        {
            thermometerValue = 0;
        }
        bool bought = PlayerPrefs.GetInt("HasFan", 0) == 1;
        if (bought)
        {
            maxThermometerValue = 20;
            PlayerPrefs.SetInt("thermometerValue", thermometerValue);
            thermometerValue = PlayerPrefs.GetInt("thermometerValue");

            float fill = (float)thermometerValue / maxThermometerValue;
            thermometerBar.fillAmount = Mathf.Clamp01(fill);

            if (thermometerValue >= 20)
            {

                uiManager.gameOverPanel.SetActive(true);
                Time.timeScale = 0;

            }
        }
        else
        {
            maxThermometerValue = 10;
            PlayerPrefs.SetInt("thermometerValue", thermometerValue);
            thermometerValue = PlayerPrefs.GetInt("thermometerValue");

            float fill = (float)thermometerValue / maxThermometerValue;
            thermometerBar.fillAmount = Mathf.Clamp01(fill);

            if (thermometerValue >= 10)
            {

                uiManager.gameOverPanel.SetActive(true);
                Time.timeScale = 0;

            }
        }
        //Lưu giá trị vào PlayerPrefs

    }

    public void RemoveItemInActiveItem(int itemID)
    {
        if (ActiveItem.ContainsKey(itemID))
        {
            ActiveItem.Remove(itemID);
            Debug.Log($"Item with ID {itemID} removed from ActiveItem.");
        }
        else
        {
            Debug.LogWarning($"Item with ID {itemID} not found in ActiveItem.");
        }
    }
}
