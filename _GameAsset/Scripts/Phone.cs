using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.UI;

public class Phone : MonoBehaviour
{
    public TMP_Text phoneNumberText; // Text UI để hiển thị số điện thoại
    private string phoneNumber = "";
    public GameObject UI_Phone; // UI của điện thoại
    [SerializeField] CustomerManager customerManager;
    public Button EscPhone;
    private void Start()
    {
        EscPhone.onClick.AddListener(ClosePhoneUI);
        customerManager = FindObjectOfType<CustomerManager>();
    }
    void OnDisable()
    {
        DOTween.Kill(UI_Phone);
    }
    public void OpenPhone()
    {
        UI_Phone.SetActive(true);
        UI_Phone.GetComponent<RectTransform>().DOAnchorPos(Vector2.zero, 0.7f).OnComplete(()=> DOTween.Kill(UI_Phone));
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
        DOTween.Kill(UI_Phone);
        UI_Phone.SetActive(false);
        UI_Phone.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -993);
        phoneNumber = "";
        phoneNumberText.text = "";
    }
    public void CallNumber()
    {
        if (GameManager.Instance.timeRemaning <= 0)
            return;
        if (customerManager != null)
        {
            if (phoneNumber == "")
            {
                phoneNumberText.text = "Calling";
                StartCoroutine(CallDelayRoutine());
            }
            else
            {
                Debug.Log("Calling number: " + phoneNumber);
                customerManager.CallBack(int.Parse(phoneNumber));
                phoneNumber = "";
                phoneNumberText.text = "Calling";
                StartCoroutine(CallDelayRoutine());

            }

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
