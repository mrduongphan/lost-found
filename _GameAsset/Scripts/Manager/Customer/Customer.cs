using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI; // Added for Image
public class Customer : MonoBehaviour
{
    [Header("-------Text money")]
    [SerializeField] AnimMoney animMoney;
    [Header("-------Model customer")]
    [SerializeField] GameObject normalModel;
    [SerializeField] GameObject beggarModel;
    [SerializeField] GameObject robberModel;
    [SerializeField] GameObject securityModel;
    [SerializeField] GameObject mafiaModel;
    [Header("-------Canvas")]
    [SerializeField] GameObject _canvas;
    public GameObject UIButtonDontHave;
    public Image TextOrder;  // Changed from GameObject to Image
    public GameObject TimeBar;
    private CustomerAnimation customerAnimation;
    private CustomerMovement customerMovement;
    private CustomerOrder customerOrder;
    private float timeWaitService;
    private int indexCustomer;
    private int _IDOrder;
    public static int moneylosttothief;
    public static int SecurityReturnCount = 0;
    public CustomerType CustomerType;
    public bool IsReceived { get; set; }
    public bool IsSprayed { get; set; }
    public bool IsOrdering { get; set; }
    void Start()
    {
        customerAnimation = GetComponent<CustomerAnimation>();
        customerMovement = GetComponent<CustomerMovement>();
        customerOrder = GetComponent<CustomerOrder>();
    }
    public void DisableTimeBarByMode()
    {
        if (GameManager.Instance.gameMode == GameMode.Easy)
            TimeBar.SetActive(false);
    }
    public void HandleMafiaBehaviour(float timeWaitService, int indexCustomer)
    {
        TextOrder.color = new Color32(130,123,132,255);
        this.timeWaitService = timeWaitService;
        this.indexCustomer = indexCustomer;
        robberModel.SetActive(false);
        normalModel.SetActive(false);
        securityModel.SetActive(false);
        beggarModel.SetActive(false);
        mafiaModel.SetActive(true);
        TimeBar.SetActive(false);
        UIButtonDontHave.SetActive(false);
        StartCoroutine(MafiaRoutine());
    }
    public void HandleSecurityBehaviour(float timeWaitService, int indexCustomer, int _IDOrder)
    {
        TextOrder.color = new Color32(64, 178, 225, 255);
        this.timeWaitService = timeWaitService;
        this.indexCustomer = indexCustomer;
        robberModel.SetActive(false);
        normalModel.SetActive(false);
        securityModel.SetActive(true);
        beggarModel.SetActive(false);
        mafiaModel.SetActive(false);
        this._IDOrder = _IDOrder;
        TimeBar.SetActive(true);
        UIButtonDontHave.SetActive(false);
        if (GameManager.Instance.ItemWaitDict.ContainsKey(_IDOrder) && !IsOrdering)
            StartCoroutine(SecurityRoutine());
        DisableTimeBarByMode();
    }
    public void HandleRobberBehaviour(float timeWaitService, int indexCustomer)
    {
        TextOrder.color = new Color32(239,72,84,255);
        this.timeWaitService = timeWaitService;
        this.indexCustomer = indexCustomer;
        robberModel.SetActive(true);
        normalModel.SetActive(false);
        securityModel.SetActive(false);
        beggarModel.SetActive(false);
        mafiaModel.SetActive(false);
        TimeBar.SetActive(false);
        UIButtonDontHave.SetActive(false);
        StartCoroutine(RobberRoutine());
    }
    public void HandleNormalBehaviour(float timeWaitService, int indexCustomer, int _IDOrder, bool isActive)
    {
        TextOrder.color = Color.white;
        this.timeWaitService = timeWaitService;
        this.indexCustomer = indexCustomer;
        robberModel.SetActive(false);
        normalModel.SetActive(true);
        securityModel.SetActive(false);
        beggarModel.SetActive(false);
        mafiaModel.SetActive(false);
        this._IDOrder = _IDOrder;
        TimeBar.SetActive(true);
        UIButtonDontHave.SetActive(isActive);
        if (GameManager.Instance.ItemWaitDict.ContainsKey(_IDOrder) && !IsOrdering)
            StartCoroutine(NormalRoutine());
        DisableTimeBarByMode();
    }

    public void HandleBeggarBehaviour(float timeWaitService, int indexCustomer)
    {
        TextOrder.color = new Color32(45,131,83,255);
        this.timeWaitService = timeWaitService;
        this.indexCustomer = indexCustomer;
        robberModel.SetActive(false);
        normalModel.SetActive(false);
        securityModel.SetActive(false);
        beggarModel.SetActive(true);
        mafiaModel.SetActive(false);
        TimeBar.SetActive(false);
        UIButtonDontHave.SetActive(false);
        StartCoroutine(BeggarRoutine());
    }
    IEnumerator RobberRoutine()
    {
        IsOrdering = true;
        customerMovement.MoveIn(indexCustomer);
        customerAnimation.PlayRobberAnimWalk();
        customerOrder.HandleRobberOrder(indexCustomer);
        float timeElapsed = 0f;
        int amountToRob = Mathf.RoundToInt(PlayerData.Money * UnityEngine.Random.Range(3f, 5f) / 100f);
        int robCount = 1;
        float interval = timeWaitService / 3f;
        while (timeElapsed <= timeWaitService && !IsSprayed)
        {
            if (timeElapsed >= 1f)
            {
                customerAnimation.PlayRobberAnimIdle();
            }

            if (timeElapsed >= (interval * robCount - 0.1f) && robCount < 4)
            {
                PlayerData.Money -= amountToRob;
                moneylosttothief += amountToRob;
                UIManager.Instance.UpdateMoneyText();
                animMoney.DescreaseMoney($"-{amountToRob.ToString()}$");
                robCount++;
            }

            timeElapsed += Time.deltaTime;
            yield return null;
        }
        customerMovement.MoveOut();
        customerAnimation.PlayRobberAnimWalk();
        IsOrdering = false;
        IsSprayed = false;
    }
    IEnumerator BeggarRoutine()
    {
        IsOrdering = true;
        IsReceived = false;
        customerMovement.MoveIn(indexCustomer);
        customerAnimation.PlayBeggarAnimWalk();
        customerOrder.HandleBeggarOrder(indexCustomer);
        float timeElapsed = 0f;
        while (timeElapsed < timeWaitService && !IsReceived && !IsSprayed)
        {
            if (timeElapsed >= 1f)
                customerAnimation.PlayBeggarAnimIdle();

            timeElapsed += Time.deltaTime;
            yield return null;
        }
        customerMovement.MoveOut();
        customerAnimation.PlayBeggarAnimWalk();
        IsOrdering = false;
        IsSprayed = false;
    }
    IEnumerator NormalRoutine()
    {
        IsOrdering = true;
        IsReceived = false;
        customerMovement.MoveIn(indexCustomer);
        customerAnimation.PlayNormalAnimWalk();
        customerOrder.HandleNormalOrder(indexCustomer, _IDOrder);
        float timeElapsed = 0f;
        switch (GameManager.Instance.gameMode)
        {
            case GameMode.Easy:
                yield return new WaitForSeconds(1f);
                customerAnimation.PlayNormalAnimIdle();
                yield return new WaitUntil(() => IsReceived || IsSprayed);
                break;
            case GameMode.Normal:
                while (timeElapsed < timeWaitService && !IsReceived && !IsSprayed)
                {
                    if (timeElapsed >= 1f)
                        customerAnimation.PlayNormalAnimIdle();
                    timeElapsed += Time.deltaTime;
                    float value = 1 - (timeElapsed / timeWaitService);
                    UIManager.Instance.UpdateCustomerTimeBar(value, indexCustomer);
                    yield return null;
                }
                break;
        }

        if (IsSprayed) customerOrder.ShowSad();
        if (!IsReceived && CustomerType != CustomerType.Security)
        {
            GameManager.Instance.thermometerValue++;
            GameManager.Instance.UpdateThermometer();
            customerOrder.ReturnItemToDict();
        }
        customerMovement.MoveOut();
        customerAnimation.PlayNormalAnimWalk();
        IsSprayed = false;
        IsOrdering = false;
    }
    IEnumerator SecurityRoutine()
    {
        IsOrdering = true;
        IsReceived = false;
        customerMovement.MoveIn(indexCustomer);
        customerAnimation.PlaySecurityAnimWalk();
        customerOrder.HandleNormalOrder(indexCustomer, _IDOrder);
        float timeElapsed = 0f;
        switch (GameManager.Instance.gameMode)
        {
            case GameMode.Easy:
                yield return new WaitForSeconds(1f);
                customerAnimation.PlaySecurityAnimIdle();
                yield return new WaitUntil(() => IsReceived || IsSprayed);
                break;
            case GameMode.Normal:
                while (timeElapsed < timeWaitService && !IsReceived && !IsSprayed)
                {
                    if (timeElapsed >= 1f)
                        customerAnimation.PlaySecurityAnimIdle();
                    timeElapsed += Time.deltaTime;
                    float value = 1 - (timeElapsed / timeWaitService);
                    UIManager.Instance.UpdateCustomerTimeBar(value, indexCustomer);
                    yield return null;
                }
                break;
        }
        if (IsSprayed) customerOrder.ShowSad();
        if (!IsReceived && CustomerType != CustomerType.Security)
        {
            GameManager.Instance.thermometerValue++;
            GameManager.Instance.UpdateThermometer();
            customerOrder.ReturnItemToDict();
        }
        if (IsReceived)
        {
            SecurityReturnCount++;
        }
        customerMovement.MoveOut();
        customerAnimation.PlaySecurityAnimWalk();
        IsSprayed = false;
        IsOrdering = false;
    }
    IEnumerator MafiaRoutine()
    {
        IsOrdering = true;
        IsReceived = false;
        customerMovement.MoveIn(indexCustomer);
        customerAnimation.PlayMafiaAnimWalk();
        customerOrder.HandleMafiaOrder(indexCustomer);
        float timeElapsed = 0f;
        while (timeElapsed < timeWaitService && !IsReceived && !IsSprayed)
        {
            if (timeElapsed >= 1f)
                customerAnimation.PlayMafiaAnimIdle();

            timeElapsed += Time.deltaTime;
            yield return null;
        }
        customerMovement.MoveOut();
        customerAnimation.PlayMafiaAnimWalk();
        IsOrdering = false;
        IsSprayed = false;
    }
}
