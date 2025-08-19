using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;
using DG.Tweening;


public class UI_Map : MonoBehaviour
{

    #region TUanCode

    [Header("TUanCode")]
    public CanvasGroup canvasGroup;
    
    public PanelBackMarket _backMarket;
    
   
    public void BlackMarketOpen()
    {
        if (GameLauncher.Instance.PlayerDataManager.CheckInMarket)
        {
            _backMarket.SetUpBlackMarket();
        }
        else
        {
            if (canvasGroup.alpha != 1f)
            {

                canvasGroup.DOFade(1f, 1f).OnKill(() =>
                {

                    canvasGroup.DOFade(0f, 1f).SetDelay(2f);
                });
            }
        }
    }
   

    // public void CheckObjet(string id)
    // {
    //     GameObject clickedObject = EventSystem.current.currentSelectedGameObject;
    //     if (clickedObject != null)
    //     {
    //         Debug.Log("Object clicked: " + clickedObject.name);
    //     }
    // }
    #endregion
    [Space]
    [Header("duong")]

    [FormerlySerializedAs("uiBank")]
    [Header("UI Elements")]    // Bank- Home- Shop-Black Market - Security Office - Game Over
    public GameObject ui_Bank;
    [FormerlySerializedAs("uiHome")] public GameObject ui_Home;
    [FormerlySerializedAs("UI_Backmarket")] public GameObject ui_Backmarket;
    [FormerlySerializedAs("UI_shop")] public GameObject ui_shop;
    [FormerlySerializedAs("UI_Security")] public GameObject ui_Security;
    [FormerlySerializedAs("gameoverPanel")] public GameObject ui_gameOverPanel;
    public GameObject handHome;

    [SerializeField] private ChangeScene changeScene;

    public TMP_Text bankmoney;
    public TMP_Text playerMoney;
    public TMP_Text homeMoney;
    // public int subtractAmount;
    
    public Button bank;
    public GameObject UI_TravelAlone;
    public GameObject UI_TackYourFamily;


    public GameObject tick;
    public GameObject tick2;
    public GameObject tick3;



    void Start()
    {
        PlayerData.Money = PlayerPrefs.GetInt("Money");
        canvasGroup.alpha = 0f;
        int currentDay = PlayerPrefs.GetInt("Day", 1);

        if (PlayerData.Money < 30000)
        {
            bank.interactable = false;
        }
        if (PlayerData.Money > 30000)
        {
            bank.interactable = true;
        }
        if (currentDay ==2)
        {
            handHome.SetActive(true);
        }
       

    }
   
    private void Update()
    {
        playerMoney.text = "$"+PlayerData.Money.ToString();
        bankmoney.text = "$"+PlayerData.Money.ToString();
    }
    public void OpenHome()
    {
        PlayerPrefs.SetInt("hand", 1);
        //uiHand.SetActive(false);
        UpdateTickNoMoney();
        ui_Home.SetActive(true);
        int currentDay = PlayerPrefs.GetInt("Day", 1);
        int baseCost = 60;
        int increasePerDay = 10;
        int maxDayForIncrease = 10;

        // Tính số tiền bị trừ
        int effectiveDay = Mathf.Min(currentDay, maxDayForIncrease);
        int subtractAmount = baseCost + (effectiveDay - 1) * increasePerDay;
        Debug.Log("Subtract Amount: " + subtractAmount);
        homeMoney.text = subtractAmount.ToString() + "$";
    }
    private void UpdateTickNoMoney()
    {
        int noHomeMoney = PlayerPrefs.GetInt("noHomeMoney", 0);
        if (noHomeMoney == 1)
        {
            tick.SetActive(true);
        }
        else if (noHomeMoney == 2)
        {
            tick.SetActive(true);
            tick2.SetActive(true);
        }
        else if (noHomeMoney == 3)
        {
            tick.SetActive(true);
            tick2.SetActive(true);
            tick3.SetActive(true);
            ui_gameOverPanel.SetActive(true);

        }
    }
    public void OpenBank()
    {
        ui_Bank.SetActive(true);
        Debug.Log("Bank Money: " + PlayerData.Money);

    }
    public void TravelAlone()
    {

        UI_TravelAlone.SetActive(true);


    }

    public void TackYourFamily()
    {
        UI_TackYourFamily.SetActive(true);

    }
    public void OpenShop()
    {
        
        if (GameLauncher.Instance.PlayerDataManager.CheckInShop)
        {
            int DayNow = PlayerPrefs.GetInt("Day");
            Debug.Log("Day Now " + DayNow);
            ui_shop.SetActive(true);
            GameLauncher.Instance.PlayerDataManager.CheckInShop = false; // Reset the shop check for next time

        }
        else
        {
            if (canvasGroup.alpha != 1f)
            {
                canvasGroup.DOFade(1f, 1f).OnKill(() =>
                {
                    canvasGroup.DOFade(0f, 1f).SetDelay(2f);
                });
            }
        }

    }
    public void OpenSecurity()
    {
        
        if (GameLauncher.Instance.PlayerDataManager.CheckInSecurity)
        {
           ui_Security.SetActive(true);
            //GameLauncher.Instance.SecurityManager.SetUpSecurity();
            int DayNow = PlayerPrefs.GetInt("Day");
            Debug.Log("Day Now " + DayNow);
            GameLauncher.Instance.PlayerDataManager.CheckInSecurity = false; // Reset the security check for next time


        }
        else
        {
            if (canvasGroup.alpha != 1f)
            {
                canvasGroup.DOFade(1f, 1f).OnKill(() =>
                {
                    canvasGroup.DOFade(0f, 1f).SetDelay(2f);
                });
            }
        }
    }
}
