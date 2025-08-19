using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;

public class PanelSell : MonoBehaviour
{
    [SerializeField] GameObject noticeFail;
    [SerializeField] GameObject noticSuccess;
    public TMP_Text itemName;
    public TMP_Text itemPrice;
    public TMP_Text itemDescription;
    public Image itemIcon;
    public Button buyItem;
    // public TMP_Text notificationText; // Thông báo mua thành công hoặc không đủ tiền
    public Button closeButton; // Nút đóng panel (tùy chọn)

    private GameObject objTarget;
    private ShopItemData currentItemData; // Lưu trữ dữ liệu vật phẩm hiện tại
    private Coroutine hideNotificationCoroutine;

    private void Awake()
    {
        // Gán sự kiện trong Awake để đảm bảo listener tồn tại
        if (buyItem != null)
        {
            buyItem.onClick.RemoveAllListeners();
            buyItem.onClick.AddListener(BuyItem);
        }
        else
        {
            Debug.LogWarning("Buy Item button is not assigned in PanelSell.");
        }

        // Gán sự kiện cho nút đóng (nếu có)
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(() => gameObject.SetActive(false));
        }
    }

    private void Start()
    {
        // Ẩn panel khi khởi tạo
        gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        // Cập nhật trạng thái nút khi panel được bật
        UpdateBuyButtonState();
    }

    public void SetInfo(ShopItemData shopItemData, GameObject objBuy)
    {
        if (shopItemData == null)
        {
            Debug.LogWarning("ShopItemData is null in SetInfo.");
            return;
        }

        currentItemData = shopItemData;
        itemName.text = shopItemData.name;
        itemPrice.text = shopItemData.price.ToString();
        itemDescription.text = shopItemData.description;
        itemIcon.sprite = shopItemData.icon;

        itemIcon.SetNativeSize();
        this.gameObject.SetActive(true);
        this.objTarget = objBuy;
        // Cập nhật trạng thái nút cho vật phẩm mới
        UpdateBuyButtonState();
    }

    public void BuyItem()
    {
        Debug.Log("BuyItem called"); // Debug để kiểm tra

        if (currentItemData == null)
        {
            Debug.LogWarning("No item data set for purchase.");
            // ShowNotification("Không có vật phẩm để mua!");
            return;
        }

        int boughtCount = PlayerPrefs.GetInt(currentItemData.key, 0);
        if (boughtCount >= currentItemData.maxCount)
        {
            // ShowNotification($"Đã mua tối đa {currentItemData.name}");
            buyItem.interactable = false;
            return;
        }

        if (PlayerData.Money >= currentItemData.price && PlayerData.Money >= 0)
        {
            PlayerData.Money -= currentItemData.price;
            PlayerPrefs.SetInt("playerMoney", PlayerData.Money);
            PlayerPrefs.SetInt(currentItemData.key, boughtCount + 1);
            PlayerPrefs.Save();
            Debug.Log(Equals(currentItemData.key, boughtCount + 1));

            if (currentItemData.key == "HasTableExpansion")
            {
                if (PlayerPrefs.GetInt("HasTableExpansion", 0) < 3)
                {
                    objTarget.SetActive(true);
                }
                else if (PlayerPrefs.GetInt("HasTableExpansion", 0) == 3)
                {
                    objTarget.SetActive(false);
                }
            }
            else
            {
                objTarget.SetActive(false);
            }
            ShowNotice(noticSuccess);
            //if (PlayerPrefs.GetInt(currentItemData.key, 0) >= currentItemData.maxCount)
            //{
            this.gameObject.SetActive(false);
            //}

            // Cập nhật trạng thái nút
            UpdateBuyButtonState();
        }
        else
        {
            ShowNotice(noticeFail);
        }
    }

    private void UpdateBuyButtonState()
    {
        if (currentItemData == null || buyItem == null) return;
        int boughtCount = PlayerPrefs.GetInt(currentItemData.key, 0);
        buyItem.interactable = boughtCount < currentItemData.maxCount;

    }

    public void ShowNotice(GameObject notice)
    {
        notice.GetComponent<CanvasGroup>().alpha = 1f;
        notice.SetActive(true);
        notice.GetComponent<CanvasGroup>().DOFade(0f, 4f)
            .OnComplete(()=> notice.SetActive(false));
    }
    void OnDisable()
    {
        DOTween.KillAll();
    }
}