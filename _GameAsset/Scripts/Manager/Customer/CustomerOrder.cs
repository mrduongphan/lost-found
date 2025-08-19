using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class CustomerOrder : MonoBehaviour
{
    [Header("Spine animation component")]
    public GameObject EmojiObject;
    public SkeletonAnimation skeletonAnimation;

    [Header("Animation names in Spine")]
    public string happyAnimation = "happy";
    public string sadAnimation = "sad";

    public int id { get; private set; }
    [SerializeField] private UIManager uiManager;
    public int CorrectItemGiven = 0;
    public int wrongItemCount = 0;
    public int PenaltyFalseItem = 0;
    // [SerializeField] private GameManager GameManager;
    private Customer customer;
    private bool _isWrong;
    private int indexCustomer;
    void Start()
    {
        customer = GetComponent<Customer>();
    }
    public void HandleNormalOrder(int indexCustomer, int _IDOrder)
    {
        id = _IDOrder;
        this.indexCustomer = indexCustomer;
        if (GameManager.Instance)
            UIManager.Instance.UpdateOrderText("I lost my " + GameManager.Instance.itemDatabase.items[id - 1].itemName.ToString(), indexCustomer);
    }
    public void HandleBeggarOrder(int indexCustomer)
    {
        UIManager.Instance.UpdateOrderText("Give me something", indexCustomer);
    }
    public void HandleMafiaOrder(int indexCustomer)
    {
        UIManager.Instance.UpdateOrderText("Quick it up!", indexCustomer);
    }
    public void HandleRobberOrder(int indexCustomer)
    {
        UIManager.Instance.UpdateOrderText("Give me that money", indexCustomer);
    }

    //Kiểm tra nhận đồ
    private void OnCollisionEnter(Collision collision)
    {
        ItemID itemID = collision.gameObject.GetComponent<ItemID>();
        if (itemID == null) return;
        switch (customer.CustomerType)
        {
            case CustomerType.Normal:
                HandleNormalReceive(itemID.ID, itemID.value, collision.gameObject);
                break;
            case CustomerType.Beggar:
                HandleBeggarReceive(itemID.ID, collision.gameObject);
                break;
            case CustomerType.Security:
                HandleNormalReceive(itemID.ID, itemID.value, collision.gameObject);
                break;
            case CustomerType.Mafia:
                HandleNormalReceive(itemID.ID, 50,collision.gameObject);
                break;

        }

    }
    private void HandleBeggarReceive(int receivedId, GameObject collision)
    {
        customer.IsReceived = true;
        GameManager.Instance.RemoveItemFromDict(GameManager.Instance.ActiveItem, receivedId);

        Destroy(collision);
    }
    private void HandleNormalReceive(int receivedId, int receivedValue, GameObject collision)
    {
        if (receivedId == this.id || customer.CustomerType == CustomerType.Mafia)
        {
            _isWrong = false;
            HandleStatisticEvent(receivedValue);

            customer.IsReceived = true;

            UIManager.Instance.UpdateMoneyText();
            GameManager.Instance.RemoveItemFromDict(GameManager.Instance.ItemWaitDict, receivedId);
            ShowHappy();
            Destroy(collision);
        }
        else
        {
            _isWrong = true;
            HandleStatisticEvent(receivedValue);
            UIManager.Instance.UpdateMoneyText();
            GameManager.Instance.RemoveItemFromDict(GameManager.Instance.ItemWaitDict, receivedId);
            GameManager.Instance.ActiveItem.Remove(receivedId);
            if (GameManager.Instance.ItemWaitDict.ContainsKey(id))
                ReturnItemToDict();
            ShowSad();
            Destroy(collision);
            customer.IsReceived = true;
        }
    }
    private void HandleStatisticEvent(int receivedValue)
    {
        if (!_isWrong)
        {
            CorrectItemGiven++;
            GameManager.Instance.thermometerValue--;
            GameManager.Instance.UpdateThermometer();
            bool Stopwatch = PlayerPrefs.GetInt("HasStopwatch", 0) == 1;
            bool bought = PlayerPrefs.GetInt("SecurityCertificate", 0) == 1;
            bool tipbox = PlayerPrefs.GetInt("HasTipBox", 0) == 1;
            int moneyToAdd = receivedValue + (bought ? receivedValue * 10 / 100 : 0) + (tipbox ? receivedValue * 5 / 100 : 0) + (Stopwatch ? 7 : 0);
            if (customer.CustomerType == CustomerType.Mafia)
                GameManager.Instance.SpawnMoney(50);
            else
            GameManager.Instance.SpawnMoney(moneyToAdd);
        }
        else
        {
            wrongItemCount++;
            GameManager.Instance.thermometerValue++;
            GameManager.Instance.UpdateThermometer();
            GameManager.Instance.UpdateMoney(-receivedValue);
            UIManager.Instance.LostMoneyEffectTextCustomer(indexCustomer, "-$" + receivedValue.ToString());
            PenaltyFalseItem += receivedValue;
        }
    }

    //Trả id item chưa được trả cho khách về activeitem
    public void ReturnItemToDict()
    {
        if (!GameManager.Instance.ActiveItem.ContainsKey(id)&& GameManager.Instance.ItemWaitDict.ContainsKey(id))
        {
            GameManager.Instance.ActiveItem.Add(id, Vector3.zero);
        }
        GameManager.Instance.ItemWaitDict.Remove(id);
    }
    public void ShowHappy()
    {
        skeletonAnimation.AnimationState.SetAnimation(0, happyAnimation, true);
        EmojiObject.SetActive(true); // Hiện emoji nếu đang ẩn
        StartCoroutine(FadeOutEmojiSprite());
    }

    public void ShowSad()
    {
        skeletonAnimation.AnimationState.SetAnimation(0, sadAnimation, true);
        EmojiObject.SetActive(true); // Hiện emoji nếu đang ẩn
        StartCoroutine(FadeOutEmojiSprite());
    }

    public void HideEmoji()
    {
        EmojiObject.SetActive(false);
    }

    private IEnumerator FadeOutEmojiSprite()
    {
        SkeletonAnimation skeleton = EmojiObject.GetComponent<SkeletonAnimation>();
        if (skeleton == null) yield break;

        // Lưu vị trí ban đầu
        Vector3 startPos = EmojiObject.transform.position;
        Vector3 endPos = startPos + Vector3.back * 0.5f; // Di chuyển theo -z (ra xa camera)

        // Reset alpha về 1
        skeleton.Skeleton.A = 1f;
        skeleton.Skeleton.SetColor(new Color(1, 1, 1, 1));

        yield return new WaitForSeconds(0.5f);

        float fadeDuration = 1.5f;
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            float t = elapsed / fadeDuration;
            
            // Cập nhật alpha và vị trí
            skeleton.Skeleton.A = alpha;
            skeleton.Skeleton.SetColor(new Color(1, 1, 1, alpha));
            EmojiObject.transform.position = Vector3.Lerp(startPos, endPos, t);
            
            yield return null;
        }

        // Reset
        skeleton.Skeleton.A = 0f;
        skeleton.Skeleton.SetColor(new Color(1, 1, 1, 0));
        EmojiObject.transform.position = startPos;
        EmojiObject.SetActive(false);
    }
}
