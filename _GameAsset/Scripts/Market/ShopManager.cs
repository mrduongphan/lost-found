using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI; // Thêm để sử dụng Button

public class ShopManager : MonoBehaviour
{
    public TMP_Text NotMoney;

    [System.Serializable]
    public class ShopItem
    {
        public string key;             // Key lưu trong PlayerPrefs
        public int price;              // Giá mua
        public GameObject itemObject;  // Object cần ẩn khi mua
        public TMP_Text moneyItem;     // Giá trị tiền của vật phẩm 
        public int maxCount = 1;       // Số lượng mua tối đa
        public GameObject confirmationUI; // UI xác nhận riêng cho vật phẩm
        public Button yesButton;       // Nút Yes trong UI xác nhận
        public Button noButton;        // Nút No trong UI xác nhận
    }

    public List<ShopItem> shopItems = new List<ShopItem>();
    private string currentItemKey; // Lưu key của vật phẩm đang được xác nhận

    void Start()
    {
       // UpdateMoneyUI();
        UpdateItemPrices();
        HideBoughtItems();
        SetupItemButtons();
        SetupConfirmationUIs();
    }

    // Thiết lập sự kiện click cho itemObject
    void SetupItemButtons()
    {
        foreach (var item in shopItems)
        {
            if (item.itemObject != null)
            {
                Button button = item.itemObject.GetComponent<Button>();
                if (button == null)
                {
                    button = item.itemObject.AddComponent<Button>();
                }
                // Xóa các listener cũ để tránh trùng lặp
                button.onClick.RemoveAllListeners();
                // Thêm sự kiện click để hiển thị UI xác nhận của vật phẩm
                button.onClick.AddListener(() => ShowConfirmationUI(item));
            }
        }
    }

    // Thiết lập sự kiện cho các nút Yes/No trong UI xác nhận của mỗi vật phẩm
    void SetupConfirmationUIs()
    {
        foreach (var item in shopItems)
        {
            if (item.confirmationUI != null)
            {
                item.confirmationUI.SetActive(false); // Ẩn UI xác nhận khi khởi tạo
            }
            else
            {
                Debug.LogWarning($"Confirmation UI for item '{item.key}' is not assigned.");
            }

            if (item.yesButton != null)
            {
                item.yesButton.onClick.RemoveAllListeners();
                item.yesButton.onClick.AddListener(() => ConfirmPurchase(item));
            }
            else
            {
                Debug.LogWarning($"Yes Button for item '{item.key}' is not assigned.");
            }

            if (item.noButton != null)
            {
                item.noButton.onClick.RemoveAllListeners();
                item.noButton.onClick.AddListener(() => HideConfirmationUI(item));
            }
            else
            {
                Debug.LogWarning($"No Button for item '{item.key}' is not assigned.");
            }
        }
    }

    // Hiển thị UI xác nhận của vật phẩm
    void ShowConfirmationUI(ShopItem item)
    {
        currentItemKey = item.key;
        if (item.confirmationUI != null)
        {
            item.confirmationUI.SetActive(true);
        }
    }

    // Ẩn UI xác nhận của vật phẩm
    void HideConfirmationUI(ShopItem item)
    {
        if (item.confirmationUI != null)
        {
            item.confirmationUI.SetActive(false);
        }
        currentItemKey = null; // Xóa key sau khi hủy
    }

    // Xử lý khi nhấn nút Yes
    void ConfirmPurchase(ShopItem item)
    {
        if (string.IsNullOrEmpty(item.key))
        {
            Debug.LogWarning("No item selected for purchase.");
            return;
        }

        Buy(item.key);
        HideConfirmationUI(item);
    }

    public void Buy(string itemKey)
    {
        ShopItem item = shopItems.Find(i => i.key == itemKey);
        if (item == null)
        {
            Debug.LogWarning($"Item key '{itemKey}' không tồn tại.");
            return;
        }

        int bought = PlayerPrefs.GetInt(item.key, 0);
        if (bought >= item.maxCount)
        {
            Debug.Log($"Đã mua tối đa {item.key}");
            if (item.itemObject != null)
            {
                item.itemObject.SetActive(false);
            }
            return;
        }

        if (PlayerData.Money >= item.price)
        {
            PlayerData.Money -= item.price;
            PlayerPrefs.SetInt("playerMoney", PlayerData.Money);
            PlayerPrefs.SetInt(item.key, bought + 1);
            PlayerPrefs.Save();
            //UpdateMoneyUI();

            Debug.Log($"Mua {item.key} thành công!");

            if (PlayerPrefs.GetInt(item.key, 0) >= item.maxCount && item.itemObject != null)
            {
                item.itemObject.SetActive(false);
            }
        }
        else 
        {
            Debug.Log("Không đủ tiền.");
            NotMoney.gameObject.SetActive(true);
            NotMoney.text = "Not enough money to buy this item!";
            StartCoroutine(HideAfterSeconds(3f)); // Ẩn thông báo sau 3 giây
        }
    }

    void HideBoughtItems()
    {
        foreach (var item in shopItems)
        {
            int bought = PlayerPrefs.GetInt(item.key, 0);
            if (bought >= item.maxCount && item.itemObject != null)
            {
                item.itemObject.SetActive(false);
            }
        }
    }
    IEnumerator HideAfterSeconds(float delay)
    {
        yield return new WaitForSeconds(delay);
        NotMoney.gameObject.SetActive(false);
    }
    //void UpdateMoneyUI()
    //{
    //    if (moneyText != null)
    //    {
    //        moneyText.text = PlayerData.Money.ToString();
    //    }
    //    else
    //    {
    //        Debug.LogWarning("moneyText is not assigned.");
    //    }
    //}

    void UpdateItemPrices()
    {
        foreach (var item in shopItems)
        {
            if (item.moneyItem != null)
            {
                item.moneyItem.text = item.price.ToString();
            }
        }
    }
}