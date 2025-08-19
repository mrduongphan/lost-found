using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class UIManager : MonoBehaviour
{
    [Header("______Customer timebar")]
    [SerializeField] Slider[] _customerTimeBar;
    [Header("______Player money, time")]
    [SerializeField] private TMP_Text moneyText;
    [SerializeField] private TMP_Text timeText;
    [Header("______Customer text order")]
    [SerializeField] private TMP_Text[] orderText;
    [SerializeField] private TMP_Text dayText;
    [SerializeField] private TMP_Text dayStatic;
    [Header("______Customer order")]
    [SerializeField] private CustomerOrder[] customerOrder;
    [Header("______UI setting")]
    [SerializeField] GameObject UISettingMusic;
    [SerializeField] GameObject UISettingSound;
    //[SerializeField] private int thermometerValue = 0;
    //[SerializeField] private int maxThermometerValue = 10;
    //[SerializeField] private Image thermometerBar;
    public GameObject gameOverPanel;
    public static UIManager Instance;


    [Header("______Customer manager")]
    //[SerializeField] private CustomerOrder[] customerOrders;
    [SerializeField] private CustomerManager customerManager;
    [SerializeField] private Trash Trash;
    [SerializeField] private TranmissionBelt tranmissionBelt;
    [Header("______UI Phone")]
    [SerializeField] private Phone phone;
    [Header("______Statistic text")]
    [SerializeField] private TMP_Text day_text;
    [SerializeField] private TMP_Text MoneyEarned;
    [SerializeField] private TMP_Text IncomingCustomer;
    [SerializeField] private TMP_Text NumberOfTakenCustomer;
    [SerializeField] private TMP_Text CorrectItemGiven;
    [SerializeField] private TMP_Text WrongItemGiven;
    [SerializeField] private TMP_Text StolenItem;
    [SerializeField] private TMP_Text ItemNotTaken;
    [SerializeField] private TMP_Text DiscardItems;
    [SerializeField] private TMP_Text SecurityScoreIncrease;
    [SerializeField] private TMP_Text BlackMarketScoreIncreasse;
    [SerializeField] private TMP_Text PenaltyForItemsNotTaken;
    [SerializeField] private TMP_Text PenaltyForItemsInTrash;
    [SerializeField] private TMP_Text PenaltyForFalseItems;
    [SerializeField] private TMP_Text MoneyLostToThief;
    [SerializeField] private TMP_Text TotalScore;
    public GameObject uisetting;
    public GameObject buttonhome;
    public GameObject buttonResums;
    public GameObject buttonApply;
    public int money { get; set; }
    [Header("--------------Text Lost Money----------------")]
    [SerializeField] TMP_Text beltLostText;
    [SerializeField] TMP_Text trashLostText;
    [SerializeField] TMP_Text[] customerLostText;
    [Header("--------------Prefab text add money-----------")]
    [SerializeField] GameObject PrefabTextAddMoney;
    [SerializeField] Canvas mainCanvas; // Thêm reference đến main canvas
    [SerializeField] RectTransform targetScreenPosition; // Position where text will move to
    [Header("--------------Popup end day-------------------")]
    [SerializeField] GameObject PopupEndDay;
    [SerializeField] PopupAnimator PopupReward;
    [SerializeField] TMP_Text x2MoneyText;
    [Header("--------------Clock text effect---------------")]
    [SerializeField] TMP_Text ClockText;
    [Header("--------------Item fly-------------------------")]
    [SerializeField] RectTransform ItemReward;
    Tween rewardTween;
    [Header("--------------Tear break time-------------------")]
    [SerializeField] Image TearImage;
    [SerializeField] TMP_Text TearTime;
    [HideInInspector]

    public bool _canSpawn { get; set; } = true;
    void Awake()
    {
        Instance = this;
        if (mainCanvas == null)
            mainCanvas = GetComponentInParent<Canvas>(); // Tự động tìm canvas cha nếu chưa assigned
    }
    void Start()
    {
        if (GameLauncher.Instance.PlayerDataManager.isPlayMusic)
            UISettingMusic.SetActive(true);
        else UISettingMusic.SetActive(false);
        dayText.text = "Day \n " + PlayerPrefs.GetInt("Day", 1);
        dayStatic.text = "Day" + PlayerPrefs.GetInt("Day", 1);
        dayText.gameObject.SetActive(true);
        StartCoroutine(HideAfterSeconds(3f));
        // 3 giây sau thì ẩn
        InvokeRepeating("SpawnReward", 30, 30);
    }
    void OnDisable()
    {
        DOTween.Kill(this);
    }
    #region  ADS
    public void UpdateTimeTear(float amout, int time)
    {
        TearImage.fillAmount = amout;
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        TearTime.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
    public void SpawnReward()
    {
        // Đặt vị trí ItemReward về góc trên trái màn hình trước
        Vector2 screenTopLeft = new Vector2(0, Screen.height);
        Vector2 screenBottomRight = new Vector2(Screen.width, 0);
        Vector2 canvasTopLeft, canvasBottomRight;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            mainCanvas.transform as RectTransform, screenTopLeft, mainCanvas.worldCamera, out canvasTopLeft);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            mainCanvas.transform as RectTransform, screenBottomRight, mainCanvas.worldCamera, out canvasBottomRight);



        if (_canSpawn && SDKCaller.I.GetInternetState())
        {
            ItemReward.anchoredPosition = canvasTopLeft;
            ItemReward.gameObject.SetActive(true);
            rewardTween = ItemReward.DOAnchorPos(canvasBottomRight, 12f)
                .SetEase(Ease.InOutSine) // Vào ra nhanh, ở giữa chậm
                .SetId(this)
                .OnComplete(() => ItemReward.gameObject.SetActive(false));
        }
    }

    public void CancelTween()
    {
        rewardTween.Kill();
    }
    public void ShowPopupReward(int money)
    {
        PopupReward.Show();
        x2MoneyText.text = $"Congratulation! You earned ${money}.";
    }
    public void ShowPopup()
    {
        PopupEndDay.SetActive(true);
        PopupEndDay.GetComponent<Image>().DOFade(0f, 5f).SetEase(Ease.InExpo);
        PopupEndDay.GetComponentInChildren<TMP_Text>().DOFade(0f, 5f).SetEase(Ease.InExpo);
    }
    #endregion
    public void SpawnTextAddMoney(Vector2 screenPosition, string content, int money)
    {
        // Instantiate text vào canvas
        GameObject textObj = Instantiate(PrefabTextAddMoney, screenPosition, Quaternion.identity, mainCanvas.transform);
        RectTransform rectTransform = textObj.GetComponent<RectTransform>();
        rectTransform.position = screenPosition; // Đặt vị trí chính xác trong canvas
        textObj.GetComponent<TMP_Text>().text = content;

        // Di chuyển text đến vị trí đích và sau đó xóa
        rectTransform.DOMove(targetScreenPosition.position, 0.7f).SetId(this)

            .OnComplete(() =>
            {
                GameManager.Instance.UpdateMoney(money);
                Destroy(textObj);
            });
    }
    public void LostMoneyEffectTextBelt(string content)
    {
        beltLostText.text = content;
        beltLostText.rectTransform.anchoredPosition = new Vector2(-723, 1);
        beltLostText.color = new Color(228, 0, 0, 255);
        beltLostText.rectTransform.DOMoveY(beltLostText.rectTransform.position.y + 100f, 1.5f)
            .SetEase(Ease.OutCubic);

        // Làm mờ dần alpha về 0 trong 1.5 giây
        beltLostText.DOFade(0f, 1.5f).SetEase(Ease.InCubic);
    }
    public void LostMoneyEffectTextTrash(string content)
    {
        trashLostText.text = content;
        trashLostText.rectTransform.anchoredPosition = new Vector2(-435, 397);
        trashLostText.color = new Color(228, 0, 0, 255);
        trashLostText.rectTransform.DOMoveY(trashLostText.rectTransform.position.y + 100f, 1.5f)
            .SetEase(Ease.OutCubic);

        // Làm mờ dần alpha về 0 trong 1.5 giây
        trashLostText.DOFade(0f, 1.5f).SetEase(Ease.InCubic);
    }
    public void LostMoneyEffectTextCustomer(int indexCustomer, string content)
    {
        customerLostText[indexCustomer].text = content;
        if (indexCustomer == 0)
        {
            customerLostText[indexCustomer].rectTransform.anchoredPosition = new Vector2(-103, 279);
        }
        else
            if (indexCustomer == 1)
            customerLostText[indexCustomer].rectTransform.anchoredPosition = new Vector2(257, 279);
        else
            customerLostText[indexCustomer].rectTransform.anchoredPosition = new Vector2(572, 279);
        customerLostText[indexCustomer].color = new Color(228, 0, 0, 255);
        customerLostText[indexCustomer].rectTransform.DOMoveY(customerLostText[indexCustomer].rectTransform.position.y + 100f, 1.5f)
            .SetEase(Ease.OutCubic);

        // Làm mờ dần alpha về 0 trong 1.5 giây
        customerLostText[indexCustomer].DOFade(0f, 1.5f).SetEase(Ease.InCubic);
    }

    public void UpdateStatistics()
    {
        int totalCorrect = 0;
        int totalWrong = 0;
        int totalPenalty = 0; foreach (var order in customerOrder)
        {
            totalCorrect += order.CorrectItemGiven;
            totalWrong += order.wrongItemCount;
            totalPenalty += order.PenaltyFalseItem;
        }
        day_text.text = "Day " + PlayerData.Day.ToString();
        MoneyEarned.text = GameManager.Instance.MoneyEarned.ToString() + "$";
        IncomingCustomer.text = customerManager.totalOrdersToday.ToString();
        CorrectItemGiven.text = totalCorrect.ToString();
        WrongItemGiven.text = totalWrong.ToString();
        DiscardItems.text = Trash.DiscardItems.ToString();
        PenaltyForItemsInTrash.text = Trash.PenaltyItemIntrash.ToString();
        PenaltyForFalseItems.text = totalPenalty.ToString();
        ItemNotTaken.text = tranmissionBelt.removedCount.ToString();
        PenaltyForItemsNotTaken.text = tranmissionBelt.totalValue.ToString();
        NumberOfTakenCustomer.text = customerManager.phoneNumberGeneratedCount.ToString();
        MoneyLostToThief.text = Customer.moneylosttothief.ToString();
        SecurityScoreIncrease.text = Customer.SecurityReturnCount.ToString();
        StolenItem.text = GameLauncher.Instance.PlayerDataManager.itemBlack.Count.ToString();
        int BaseScore = 5000 + (PlayerData.Day - 1) * 500;
        int totalScore = BaseScore + GameManager.Instance.MoneyEarned + (500 * totalCorrect) + (500 * Customer.SecurityReturnCount) + (500 * 0) - tranmissionBelt.totalValue - Trash.PenaltyItemIntrash - totalPenalty - Customer.moneylosttothief;
        TotalScore.text = totalScore.ToString();
    }
    IEnumerator HideAfterSeconds(float delay)
    {
        yield return new WaitForSeconds(delay);
        dayText.gameObject.SetActive(false);
    }
    public void UpdateCustomerTimeBar(float value, int index)
    {
        _customerTimeBar[index].value = value;
    }

    public void UpdateMoneyText()
    {
        moneyText.text = "$" + PlayerData.Money.ToString();
    }
    public void UpdateClockText(int timeRemaning)
    {
        int minute = Mathf.FloorToInt(timeRemaning / 60);
        int second = Mathf.FloorToInt(timeRemaning % 60);
        timeText.text = $"{minute:D1}:{second:D2}";
    }

    public void UpdateOrderText(string content, int index)
    {
        //orderText[index].text = GameManager.Instance.itemDatabase.items[id - 1].itemName.ToString()+" "+id;
        orderText[index].text = content.ToString();
    }

    public void GameOver()
    {
        Debug.Log("Game Over!");
        Time.timeScale = 0;
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    public void ToggleUIMusic()
    {
        UISettingMusic.SetActive(!UISettingMusic.activeSelf);
    }

    public void ToggleUISound()
    {
        UISettingSound.SetActive(!UISettingSound.activeSelf);
    }
    public void ToggleUISetting()
    {
        uisetting.SetActive(true);
        buttonhome.SetActive(false);
        buttonResums.SetActive(false);
        buttonApply.SetActive(true);
    }
    public void CloseUISetting()
    {
        uisetting.SetActive(false);
        buttonhome.SetActive(true);
        buttonResums.SetActive(true);
        buttonApply.SetActive(false);
    }
    public void BlinkClockText()
    {
        Color originalColor = ClockText.color;
        Sequence blinkSequence = DOTween.Sequence();

        blinkSequence.Append(ClockText.DOColor(Color.red, 0.25f))
                    .Append(ClockText.DOColor(originalColor, 0.25f))
                    .SetLoops(4)  // Increased loops to maintain ~2 second duration
                    .SetId(this);
    }
}
