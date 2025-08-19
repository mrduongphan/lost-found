using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.UI;

public class TutorialPhone : MonoBehaviour
{
    [SerializeField] List<GameObject> HandTuts;
    public TMP_Text phoneNumberText; // Text UI để hiển thị số điện thoại
    private string phoneNumber = "";
    public GameObject UI_Phone; // UI của điện thoại
    [SerializeField] TutorialCustomer tutorialCustomer;
    public Button EscPhone;
    private bool _isCalled;
    public Tutorial tutorial;
    private void Start()
    {
        EscPhone.onClick.AddListener(ClosePhoneUI);
        //HandOFF();
    }
    public void HandON()
    {
        foreach (var hand in HandTuts)
        {
            hand.SetActive(true);
        }
    }
    public void HandOFF()
    {
        foreach (var hand in HandTuts)
        {
            hand.SetActive(false);
        }
    }
    public void AddNumber(string number)
    {
        if (phoneNumber.Length < 5 && int.TryParse(number, out _)) // Giới hạn số ký tự
        {
            phoneNumber += number;
            phoneNumberText.text = phoneNumber;
            if (phoneNumber.Length == 5)
            {
                CallNumber();
            }
        }
    }

    public void DeleteNumber()
    {
        if (phoneNumber.Length > 0)
        {
            phoneNumber = phoneNumber.Substring(0, phoneNumber.Length - 1);
            phoneNumberText.text = phoneNumber;
        }
    }
    public void ClosePhoneUI()
    {
        UI_Phone.SetActive(false);
        phoneNumber = "";
        phoneNumberText.text = "";
        HandOFF();
    }
    public void CallNumber()
    {
        if (phoneNumber == "56789" && !_isCalled)
        {
            phoneNumberText.text = "Calling";
            //tutorialCustomer.CallBack();
            tutorial.callBlackCustomer();
            StartCoroutine(CallDelayRoutine());
            _isCalled = true;
        }
        else
        {
            Debug.Log("Calling number: " + phoneNumber);
            phoneNumber = "";
            phoneNumberText.text = "Calling";
            StartCoroutine(CallDelayRoutine());
        }


    }
    private IEnumerator CallDelayRoutine()
    {
        phoneNumberText.text = "Calling";

        yield return new WaitForSeconds(1f); // chờ 2 giây

        phoneNumber = "";
        phoneNumberText.text = "";
        ClosePhoneUI();
    }
}
