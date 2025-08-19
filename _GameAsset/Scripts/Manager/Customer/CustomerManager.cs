using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
public class CustomerInformation
{
    public int IndexCustomer;
    public int ItemId { get; set; }
    public bool IsProcessed { get; set; } = false;

}
public enum CustomerType
{
    Normal,
    Beggar,       // Ăn xin      // Xã hội đen
    Security,
    Robber,
    Mafia        // Cướp
}
public class CustomerManager : MonoBehaviour
{
    public static CustomerManager Instance;
    [SerializeField] List<Customer> customers;
    [SerializeField] GameObject PhoneNumberPrefab;
    [SerializeField] GameObject PhoneNumberQRPrefab;
    public Dictionary<int, CustomerInformation> CustomerWaitDict = new Dictionary<int, CustomerInformation>();
    public Dictionary<int, GameObject> PhoneNumbers = new Dictionary<int, GameObject>();
    private int orderAmount;
    public int totalOrdersToday = 0;
    public int phoneNumberGeneratedCount = 0;
    [HideInInspector]
    public bool _isBlockRob { get; set; } = false;
    void Start()
    {
        Instance = this;
        StartCoroutine(ControlCustomer());
        totalOrdersToday = 0;
    }
    public void BlockRob()
    {
        _isBlockRob = true;
        UIManager.Instance._canSpawn = false;
    }


    IEnumerator ControlCustomer()
    {
        yield return new WaitForSeconds(GetOrderTime());
        while (GameManager.Instance.timeRemaning > 0)
        {
            ManageCustomer();
            int time = GetOrderTime();
            yield return new WaitForSeconds(time);
        }
    }
    void ManageCustomer()
    {
        GetOrderAmount();
        int indexCustomer = 0;
        Debug.Log(orderAmount);
        totalOrdersToday += orderAmount;
        int _robberAmout = 0;
        while (orderAmount > 0 && GameManager.Instance.ActiveItem.Count > 0)
        {
            if (customers[indexCustomer].CustomerType == CustomerType.Robber)
                    _robberAmout++;
            if (!customers[indexCustomer].IsOrdering)
            {
                CustomerType type = GetRandomCustomerType(PlayerData.Day);
                while (type != CustomerType.Normal)
                {
                    bool _isExist = false;
                    foreach (Customer customer in customers)
                    {
                        if (type == customer.CustomerType)
                        {
                            _isExist = true;
                            break;
                        }
                    }
                    if (_isExist)
                    {
                        type = GetRandomCustomerType(PlayerData.Day);
                    }
                    else break;
                }
                /*if (type == CustomerType.Robber && (PlayerPrefs.GetInt("CashRegister") == 1 || _isBlockRob))
                        type = CustomerType.Normal;
                if (type == CustomerType.Robber && _robberAmout > 1)
                    type = CustomerType.Security;*/
                customers[indexCustomer].CustomerType = type;
                HandleCustomer(indexCustomer);
                orderAmount--;
            }
            indexCustomer++;
            if (indexCustomer > customers.Count - 1) break;

        }

    }

    private void HandleCustomer(int indexCustomer)
    {
        Debug.Log(customers[indexCustomer].CustomerType);
        int id = GameManager.Instance.GetRandomKeyDict(GameManager.Instance.ActiveItem);
        int randomTime = 8;

        if (GameManager.Instance.gameMode == GameMode.Easy)
            randomTime = 180;
        switch (customers[indexCustomer].CustomerType)
        {
            case CustomerType.Normal:

                GameManager.Instance.RemoveItemFromDict(GameManager.Instance.ActiveItem, id);
                GameManager.Instance.AddItemToDict(GameManager.Instance.ItemWaitDict, id);
                customers[indexCustomer].HandleNormalBehaviour(randomTime, indexCustomer, id, true);
                break;
            case CustomerType.Beggar:

                customers[indexCustomer].HandleBeggarBehaviour(randomTime, indexCustomer);
                break;
            case CustomerType.Robber:
                customers[indexCustomer].HandleRobberBehaviour(5f, indexCustomer);
                break;
            case CustomerType.Mafia:
                customers[indexCustomer].HandleMafiaBehaviour(5f, indexCustomer);
                break;
            case CustomerType.Security:
                id = new int[] { 20, 107, 108, 109 }[Random.Range(0, 4)];
                if (GameManager.Instance.ActiveItem.ContainsKey(id))
                {
                    if (GameManager.Instance.gameMode == GameMode.Easy)
                        randomTime = 180;
                    else randomTime = 5;
                    //if (GameManager.Instance.ActiveItem.ContainsKey(id))
                    {
                        GameManager.Instance.RemoveItemFromDict(GameManager.Instance.ActiveItem, id);
                        GameManager.Instance.AddItemToDict(GameManager.Instance.ItemWaitDict, id);
                        customers[indexCustomer].HandleSecurityBehaviour(randomTime, indexCustomer, id);
                    }
                }
                else
                {
                    customers[indexCustomer].CustomerType = CustomerType.Robber;
                    customers[indexCustomer].HandleNormalBehaviour(randomTime, indexCustomer, id, true);
                }

                break;

        }
    }
    private CustomerType GetRandomCustomerType(int currentDay)
    {
        int rand = Random.Range(1, 101);
        if (GameManager.Instance.gameMode == GameMode.Easy)
        {
            if (currentDay == 1)
                return CustomerType.Normal;
            else if (currentDay == 2 || currentDay == 3 || currentDay == 4 || currentDay == 5)
            {
                if (rand <= 90) return CustomerType.Normal;
                else return (CustomerType)Random.Range(1, 5); // chọn ngẫu nhiên giữa Beggar, Mafia, Security, Robber
            }
            else
            {
                if (rand <= 70) return CustomerType.Normal;
                else return (CustomerType)Random.Range(1, 5);
            }
        }
        else
        {
            if (currentDay == 1)
            {
                if (rand <= 90) return CustomerType.Normal;
                else return (CustomerType)Random.Range(1, 5);
            }
            else if (currentDay == 2)
            {
                if (rand <= 80) return CustomerType.Normal;
                else return (CustomerType)Random.Range(1, 5);
            }
            else if (currentDay == 3)
            {
                if (rand <= 70) return CustomerType.Normal;
                else return (CustomerType)Random.Range(1, 5);
            }
            else if (currentDay == 4)
            {
                if (rand <= 70) return CustomerType.Normal;
                else return (CustomerType)Random.Range(1, 5);
            }
            else if (currentDay == 5)
            {
                if (rand <= 60) return CustomerType.Normal;
                else return (CustomerType)Random.Range(1, 5);
            }
            else
            {
                if (rand <= 50) return CustomerType.Normal;
                else return (CustomerType)Random.Range(1, 5);
            }
        }
    }
    public void AddCustomerWaitDict(int indexCustomer)
    {
        int phoneNumber = SpawnPhoneNumber();

        if (PlayerPrefs.GetInt("QRCodeReader") == 1)
        {
            GameObject newPhoneNumber = Instantiate(PhoneNumberQRPrefab, new Vector3(-2f, 0.07f, 0.25f), PhoneNumberQRPrefab.transform.rotation);
            newPhoneNumber.GetComponentInChildren<TMP_Text>().text = phoneNumber.ToString("D5").Insert(2, "-");
            PhoneNumbers.Add(phoneNumber, newPhoneNumber);
            CustomerWaitDict.Add(phoneNumber, new CustomerInformation { IndexCustomer = indexCustomer, ItemId = customers[indexCustomer].GetComponent<CustomerOrder>().id, IsProcessed = false });
            customers[CustomerWaitDict[phoneNumber].IndexCustomer].IsReceived = true;
        }
        else
        {
            GameObject newPhoneNumber = Instantiate(PhoneNumberPrefab, new Vector3(-2f, 0.07f, 0.25f), PhoneNumberPrefab.transform.rotation);
            newPhoneNumber.GetComponentInChildren<TMP_Text>().text = phoneNumber.ToString("D5").Insert(2, "-");
            PhoneNumbers.Add(phoneNumber, newPhoneNumber);
            CustomerWaitDict.Add(phoneNumber, new CustomerInformation { IndexCustomer = indexCustomer, ItemId = customers[indexCustomer].GetComponent<CustomerOrder>().id, IsProcessed = false });
            customers[CustomerWaitDict[phoneNumber].IndexCustomer].IsReceived = true;
        }

    }
    public void CallBack(int phoneNumber)
    {
        if (CustomerWaitDict.ContainsKey(phoneNumber))
        {
            for (int i = 0; i < customers.Count; i++)
            {
                if (!customers[i].IsOrdering)
                {
                    StartCoroutine(DelayRoutine());
                    customers[i].HandleNormalBehaviour(8, i, CustomerWaitDict[phoneNumber].ItemId, false);
                    break;
                }
            }
            if (PlayerPrefs.GetInt("QRCodeReader") == 1)
                Destroy(PhoneNumbers[phoneNumber]);
            phoneNumberGeneratedCount--; // Giảm khi gọi lại thành công
        }
    }
    IEnumerator DelayRoutine()
    {
        yield return new WaitForSeconds(2f);
    }
    public int SpawnPhoneNumber()
    {

        int phoneNumber = Random.Range(10000, 99999);
        while (CustomerWaitDict.ContainsKey(phoneNumber))
        {
            phoneNumber = Random.Range(10000, 99999);
        }
        // Tăng số lần đã sinh
        phoneNumberGeneratedCount++;
        return phoneNumber;
    }

    #region GetRandom
    private void GetOrderAmount()
    {
        int randomRate = Random.Range(1, 100);
        Debug.Log("Random " + randomRate + " " + " rate " + RandomData.OrderNumber1Rate + " " + RandomData.OrderNumber2Rate);
        if (randomRate <= RandomData.OrderNumber1Rate)
        {
            orderAmount = 1;
        }
        else if (randomRate <= RandomData.OrderNumber1Rate + RandomData.OrderNumber2Rate)
        {
            orderAmount = 2;
        }
        else orderAmount = 3;
    }

    private int GetOrderTime()
    {

        int waitTime;
        int randomRate = Random.Range(1, 100);
        if (randomRate <= RandomData.OrderUnder5Rate)
        {
            waitTime = Random.Range(2, 5);
        }
        else if (randomRate <= RandomData.OrderUnder5Rate + RandomData.OrderUnder10Rate)
        {
            waitTime = Random.Range(6, 10);
        }
        else
        {
            waitTime = Random.Range(11, 15);
        }
        return waitTime;
    }
    #endregion
}