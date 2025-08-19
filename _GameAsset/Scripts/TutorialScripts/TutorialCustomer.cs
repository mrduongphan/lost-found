using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;
public class TutorialCustomer : MonoBehaviour
{
    [SerializeField] GameObject PrefabTextAddMoney;
    [SerializeField] RectTransform targetScreenPosition;
    [SerializeField] Canvas mainCanvas;
    [SerializeField] TMP_Text moneyText;
    [SerializeField] AnimMoney animMoney;
    [SerializeField] GameObject RobberModel;
    [SerializeField] GameObject NormalModel;
    //[SerializeField] private GameObject item;
    [SerializeField] Image RobberColorText;
    [SerializeField] GameObject PhoneNumberPrefab;
    [SerializeField] GameObject ButtonDontHave;
    [SerializeField] Tutorial tutorial;
   // public GameObject handMove;
   // private Tween currentTween;
    [Header("Spine animation component")]
    public GameObject EmojiObject;
    public SkeletonAnimation skeletonAnimation;

    [Header("Animation names in Spine")]
    public string happyAnimation = "happy";
    public string sadAnimation = "sad";

    public int id { get; private set; }
    // [SerializeField] private GameManager GameManager;
    private Customer customer;
    private bool _isWrong;
    private bool _isSprayed;
    public bool IsSprayed
    {
        get {
            return _isSprayed;
        } set
        {
            tutorial._isDone = true;
            _isSprayed = value;
        }
    }
    private int money = 0;
    void Start()
    {
        customer = GetComponent<Customer>();
    }
    
    public void AddMoney(int amount)
    {
        SpawnTextAddMoney(Input.GetTouch(0).position, $"+${amount}", amount);
    }
     public void SpawnTextAddMoney(Vector2 screenPosition, string content, int money)
    {
        // Instantiate text vào canvas
        GameObject textObj = Instantiate(PrefabTextAddMoney, screenPosition, Quaternion.identity, mainCanvas.transform);
        RectTransform rectTransform = textObj.GetComponent<RectTransform>();
        rectTransform.position = screenPosition; // Đặt vị trí chính xác trong canvas
        textObj.GetComponent<TMP_Text>().text = content;

        // Di chuyển text đến vị trí đích và sau đó xóa
        rectTransform.DOMove(targetScreenPosition.position, 0.7f).SetId(this)
            
            .OnComplete(() => {
                this.money += money;
                moneyText.text = $"${this.money}";
                Destroy(textObj);
            });
    }
    public void ActiveButton(bool isActive)
    {
        ButtonDontHave.SetActive(isActive);
    }
    public void CallBack()
    {
        GetComponent<CustomerMovement>().MoveIn(1);
        ButtonDontHave.SetActive(false);
    }
    public void ActiveRobber()
    {
        RobberModel.SetActive(true);
        NormalModel.SetActive(false);
        ButtonDontHave.SetActive(false);
        RobberColorText.color = new Color(228,0,0);
    }
    public void PlayRobber()
    {
        animMoney.DescreaseMoney("-$10");
        money -= 10;
        moneyText.text = $"${money}";
    }
    public void OnDontHaving()
    {
        int phoneNumber = 56789;
        GameObject newPhoneNumber = Instantiate(PhoneNumberPrefab, new Vector3(-2f, 0.07f, 0.25f), PhoneNumberPrefab.transform.rotation);
        newPhoneNumber.GetComponentInChildren<TMP_Text>().text = phoneNumber.ToString("D5").Insert(2, "-");
        GetComponent<CustomerMovement>().MoveOut();
        tutorial.BeltTutorial6();
        tutorial.HandDontHave.SetActive(false);
       // phoneHand.SetActive(true);
    }
    public void HandleNormalOrder(int indexCustomer, int _IDOrder)
    {
        id = _IDOrder;
    }

    //Kiểm tra nhận đồ
    private void OnCollisionEnter(Collision collision)
    {
        ItemID itemID = collision.gameObject.GetComponent<ItemID>();
        if (itemID == null) return;
        HandleNormalReceive(itemID.ID, itemID.value, collision.gameObject);
    }
    private void HandleNormalReceive(int receivedId, int receivedValue, GameObject collision)
    {
        if (receivedId == this.id)
        {
            _isWrong = false;
            tutorial._isDone = true;
            customer.IsReceived = true;
            ShowHappy();
            Destroy(collision);
        }
        else
        {
            _isWrong = true;
            ShowSad();
            Destroy(collision);
            customer.IsReceived = true;
        }
    }

    //Trả id item chưa được trả cho khách về activeitem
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
