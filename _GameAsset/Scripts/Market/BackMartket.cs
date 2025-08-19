using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BackMartket : MonoBehaviour
{
    [Header("UI hiển thị khi không đủ tiền")]
    public TMP_Text NotMoney;

    [Header("Magnifying Glass")]
    public GameObject magnifyingGlassObject;
    public TMP_Text magnifyingGlassPriceText;
    public string magnifyingGlassKey = "MagnifyingGlass";
    public int magnifyingGlassPrice = 800;

    [Header("QR Code Reader")]
    public GameObject qrObject;
    public TMP_Text qrPriceText;
    public string qrKey = "QRCodeReader";
    public int qrPrice = 1000;

    void Start()
    {
        SetupItem(magnifyingGlassObject, magnifyingGlassKey, magnifyingGlassPrice);
        SetupItem(qrObject, qrKey, qrPrice);

        UpdatePriceUI();
        //HideBoughtItems();
    }

    void SetupItem(GameObject itemObj, string key, int price)
    {
        if (itemObj != null)
        {
            Button btn = itemObj.GetComponent<Button>() ?? itemObj.AddComponent<Button>();
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => BuyItem(key, price, itemObj));
        }
    }

    public void BuyItem(string key, int price, GameObject itemObj)
    {
        int bought = PlayerPrefs.GetInt(key, 0);
        if (bought >= 1)
        {
            Debug.Log($"Đã mua {key} rồi.");
            itemObj.SetActive(false);
            return;
        }

        if (PlayerData.Money >= price)
        {
            PlayerData.Money -= price;
            PlayerPrefs.SetInt("playerMoney", PlayerData.Money);
            PlayerPrefs.SetInt(key, 1);
            PlayerPrefs.Save();
            Debug.Log($"Mua {key} thành công!");
            itemObj.SetActive(false);
        }
        else
        {
            Debug.Log("Không đủ tiền.");
            //NotMoney.gameObject.SetActive(true);
            //NotMoney.text = "Không đủ tiền!";
            //StartCoroutine(HideAfterSeconds(2f));
        }
    }

    void HideBoughtItems()
    {
        if (PlayerPrefs.GetInt(magnifyingGlassKey, 0) >= 1 && magnifyingGlassObject != null)
            magnifyingGlassObject.SetActive(false);

        if (PlayerPrefs.GetInt(qrKey, 0) >= 1 && qrObject != null)
            qrObject.SetActive(false);
    }

    void UpdatePriceUI()
    {
        if (magnifyingGlassPriceText != null)
            magnifyingGlassPriceText.text = magnifyingGlassPrice.ToString();

        if (qrPriceText != null)
            qrPriceText.text = qrPrice.ToString();
    }

    //IEnumerator HideAfterSeconds(float delay)
    //{
    //    yield return new WaitForSeconds(delay);
    //    NotMoney.gameObject.SetActive(false);
    //}
}
