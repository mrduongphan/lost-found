using DG.Tweening;
using SRF;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Tutorial : MonoBehaviour
{
    [SerializeField] GameObject CameraPhone;
    [SerializeField] GameObject CameraTablet;
    [SerializeField] GameObject MafiaModel;
    [SerializeField] GameObject SecurityModel;
    [SerializeField] GameObject PhoneObj;
    [SerializeField] GameObject BlackBox;
    [SerializeField] GameObject[] Money;
    [SerializeField] GameObject HandTutSpray;
    // [SerializeField] GameObject HandTutBox;
    // [SerializeField] GameObject MoneyBox;
    public GameObject HandDontHave;
    public GameObject MoneyHand;
    public GameObject HandPhone;
    [SerializeField] GameObject spray;
    [SerializeField] TutorialCustomer tutorialCustomer;
    [SerializeField] ItemDatabase itemDatabase;
    [SerializeField] private Transform[] itemLocation;
    [SerializeField] private GameObject[] belts;
    private Vector3 _loopPosition1;
    private Vector3 _loopPosition2;
    private int _belt1;
    private int _belt2;

    [SerializeField] GameObject[] customers;
    [SerializeField] TMP_Text[] customerTextTutorial;
    [SerializeField] GameObject buttonObject;
    [SerializeField] Button buttonFunction;
    [SerializeField] Button buttonFunction2;
    public bool _isDone { get; set; }

    public int CountItemOnBelt = 0;
    public TMP_Text uiText;
    public string fullText;
    public TMP_Text uiText2;
    public string fullText2;
    public string fullText3;
    public string fullText4;
    public string fullText5;
    public string fullText6;
    public string fullText66;
    public string fullText7;
    public string fullText77;
    public string fullText8;
    public string fullText88;
    public GameObject item;
    private float delay = 0.01f;
    public Image fillImage;
    public float fillDuration = 1f;
    public GameObject uiPanelWelcome;
    public GameObject uiPanelTutorio4;

    public GameObject handMove;
    public GameObject tableTarget;

    public GameObject box;
    public GameObject phone;
    private Tween currentTween;
    public Image imgPanelTus;

    private List<GameObject> itemsSpawn = new List<GameObject>();


    #region Tus DUong
    void Awake()
    {
        float aspect = Screen.width / (float)Screen.height;
        bool isPhone = aspect >= 1.6f;
        CameraPhone.SetActive(isPhone);
        CameraTablet.SetActive(!isPhone);
    }
    void Start()
    {
        Time.timeScale = 1;
        _belt1 = 0;
        _belt2 = 1;
        _loopPosition1 = belts[0].transform.position;
        _loopPosition2 = belts[1].transform.position;
        Invoke("Tutorial1", 1);


        //// Lấy RectTransform của Image
        //imageRect = GetComponent<Image>().GetComponent<RectTransform>();

        //// Đặt vị trí ban đầu tại objectA
        //if (objectA != null)
        //{
        //    imageRect.anchoredPosition = objectA.GetComponent<RectTransform>().anchoredPosition;
        //}

    }

    void OnEnable()
    {
        GameEvents.onMoveItem += OnKillHande;
    }
    void OnDisable()
    {
        GameEvents.onMoveItem -= OnKillHande;
        DOTween.Kill(this);
        DOTween.KillAll();
    }

    private void OnKillHande()
    {
        if (currentTween != null)
        {
            currentTween.Kill();
            DOTween.Kill(handMove);
            DOTween.Kill(currentTween);
            handMove.gameObject.SetActive(false);
        }
    }

    public void Tutorial1()
    {
        uiPanelWelcome.SetActive(true);
        //customers[0].GetComponent<CustomerMovement>().MoveIn(0);
        StartCoroutine(ShowTextOneByOne());
        buttonFunction.interactable = false;
        // buttonFunction.onClick.AddListener(Tutorial2);
    }
    IEnumerator ShowTextOneByOne()
    {
        uiText.text = "";

        foreach (char c in fullText)
        {
            uiText.text += c;
            yield return new WaitForSeconds(delay);
        }

        // Sau khi text chạy xong, mới cho bấm nút
        buttonFunction.interactable = true;
        buttonFunction.onClick.RemoveAllListeners(); // Xóa listener cũ (nếu cần)
        buttonFunction.onClick.AddListener(Tutorial2);
    }
    IEnumerator FillLoop()
    {
        while (true)
        {
            yield return StartCoroutine(FillImage());
        }
    }

    IEnumerator FillImage()
    {
        float timer = 0f;
        fillImage.fillAmount = 0f;

        while (timer < fillDuration)
        {
            timer += Time.deltaTime;
            fillImage.fillAmount = timer / fillDuration;
            yield return null;
        }

        fillImage.fillAmount = 1f;

        // Optional: Delay trước khi reset hoặc tiếp tục
        yield return new WaitForSeconds(1f);
    }
    public void Tutorial2()
    {
        uiPanelWelcome.SetActive(false);
        uiPanelTutorio4.SetActive(true);


        buttonObject.SetActive(false);
        imgPanelTus.DOFade(0f, 0.1f).SetEase(Ease.Linear);
        StartCoroutine(ShowText2());
        //customerTextTutorial[0].text = "Three items will arrive on the conveyor belt. Place them on the table quickly, or face penalties.";
        StartCoroutine(FillLoop());
        MoveBelt(35, 44, 51);
        StartCoroutine(Tutorial2Routine());
        buttonFunction2.onClick.RemoveAllListeners();
        // StartCoroutine(MoveBackAndForth());
    }

    IEnumerator ShowText2()
    {
        uiText2.text = "";
        foreach (char c in fullText2)
        {
            uiText2.text += c;
            yield return new WaitForSeconds(delay);
        }
    }
    #endregion
    IEnumerator Tutorial2Routine()
    {
        yield return new WaitForSeconds(0.8f);
        StartCoroutine(TutorialHandMove(
            belts[0].transform.GetChild(0).gameObject,
            tableTarget.transform.position,
            -400f));
        yield return new WaitUntil(() => CountItemOnBelt == 0);
        yield return new WaitForSeconds(2f);
        currentTween.Kill();
        imgPanelTus.DOFade(1f, 0.1f).SetEase(Ease.Linear);
        Tutorial4();
    }


    private IEnumerator TutorialHandMove(GameObject startPos, Vector3 endPos, float height)
    {
        currentTween.Kill();
        handMove.SetActive(true);

        GameObject firstItem = startPos;
        Vector3 worldPos = firstItem.transform.position;

        Debug.Log("worldPos + " + worldPos);

        Vector3 screenPos = Camera.main.WorldToScreenPoint(worldPos);

        RectTransform canvasRect = handMove.transform.parent as RectTransform;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            screenPos,
            null,
            out Vector2 localPoint
        );

        handMove.GetComponent<RectTransform>().anchoredPosition = localPoint;
        Debug.Log("localPoint-->" + localPoint);
        Vector3 posItem = Camera.main.WorldToViewportPoint(endPos);
        //Vector3 posTarget = endPos;
        yield return new WaitForSeconds(0.5f);
        float flyDuration = 1.5f;
        Vector3 start = handMove.transform.localPosition;
        Debug.Log("posItem-->" + posItem);
        MoveAlongBezierL(handMove.transform, start, posItem, height, flyDuration, Vector3.left);

    }
    public void MoveAlongBezierL(
        Transform transform,
        Vector3 start,
        Vector3 end,
        float height,
        float duration,
        Vector3 direction,
        Ease ease = Ease.InOutQuad
        )
    {
        Vector3 control = (start + end) / 2 + direction.normalized * height;
        DOTween.Kill(currentTween);

        int currentLoop = 0;
        currentTween = DOTween.To(() => 0f, t =>
            {
                Vector3 a = Vector3.Lerp(start, control, t);
                Vector3 b = Vector3.Lerp(control, end, t);
                transform.localPosition = Vector3.Lerp(a, b, t);
            }, 1f, duration)
            .SetEase(ease).SetLoops(-1, LoopType.Yoyo);
    }

    #region Tus Duong

    public void Tutorial3()
    {
        uiPanelTutorio4.SetActive(true);
        // customerTextTutorial[0].text = "Handle the items quickly, or you'll end up with a 'lost-and-found flood' like last time";
        StartCoroutine(ShowText3());
        buttonObject.SetActive(true);
        buttonFunction2.onClick.RemoveAllListeners();
        buttonFunction2.onClick.AddListener(Tutorial5);
    }
    IEnumerator ShowText3()
    {
        uiText2.text = "";
        foreach (char c in fullText3)
        {
            uiText2.text += c;
            yield return new WaitForSeconds(delay);
        }
    }

    public void Tutorial4()
    {
        Debug.Log("Tutorial4");
        buttonFunction2.onClick.RemoveAllListeners();
        uiPanelTutorio4.SetActive(true);
        StartCoroutine(ShowText4());
        // customerTextTutorial[0].text = "Customers are here! Serve them quickly and correctly to advoid penalties. Holding an item too long heats up the stress-o-meter";
        buttonObject.SetActive(false);
        StartCoroutine(Tutorial4Rountine());
    }
    IEnumerator ShowText4()
    {
        uiText2.text = "";
        foreach (char c in fullText4)
        {
            uiText2.text += c;
            yield return new WaitForSeconds(delay);
        }
    }

    IEnumerator Tutorial4Rountine()
    {
        yield return new WaitForSeconds(3f);
        customers[1].GetComponent<CustomerMovement>().MoveIn(1);
        customers[1].GetComponent<TutorialCustomer>().HandleNormalOrder(1, 44);
        customerTextTutorial[1].text = "I lost my Beach Hat";
        GameObject item = GetItem("Beach Hat");
        Debug.Log("item - " + item.gameObject.name);
        Debug.Log("customers - " + customers[1].gameObject.name);
       // yield return new WaitForSeconds(2f);


        //handMove.gameObject.SetActive(true);
        
        StartCoroutine(MoveHandFromTo(
            item,
            customers[1],
            -300f,
            2f));

        yield return new WaitUntil(() => _isDone);
        Money[0].SetActive(true);
        RectTransform canvasRect = handMove.transform.parent as RectTransform;

        // Convert start world pos to UI local position
        Vector3 screenStart = Camera.main.WorldToScreenPoint(Money[0].transform.position);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            screenStart,
            null,
            out Vector2 localStart
        );
        MoneyHand.GetComponent<RectTransform>().anchoredPosition = localStart;

        _isDone = false;
        customers[1].GetComponent<CustomerMovement>().MoveOut();
        handMove.gameObject.SetActive(false);

        Tutorial3();
    }

    public IEnumerator MoveHandFromTo(GameObject fromObj, GameObject toObj, float height, float duration)
    {
        yield return new WaitForSeconds(1f);
        currentTween.Kill();
        handMove.gameObject.SetActive(true);

        RectTransform canvasRect = handMove.transform.parent as RectTransform;

        // Convert start world pos to UI local position
        Vector3 screenStart = Camera.main.WorldToScreenPoint(fromObj.transform.position);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            screenStart,
            null,
            out Vector2 localStart
        );
        handMove.GetComponent<RectTransform>().anchoredPosition = localStart;

        // Convert end world pos to UI local position
        Vector3 screenEnd = Camera.main.WorldToScreenPoint(toObj.transform.position);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            screenEnd,
            null,
            out Vector2 localEnd
        );

        // Run animation Bezier
        Vector3 start = handMove.transform.localPosition;
        Vector3 end = new Vector3(localEnd.x, localEnd.y, 0);
        MoveAlongBezierL(handMove.transform, start, end, height, duration, Vector3.left);

        yield return new WaitForSeconds(duration);
    }
    public GameObject GetItem(string itemName)
    {
        for (int i = 0; i < itemsSpawn.Count; i++)
        {
            if (itemsSpawn[i] != null && itemsSpawn[i].GetComponent<ItemID>().ItemName == itemName)
            {
                return itemsSpawn[i];
            }
        }
        return null;
    }
    public void Tutorial5()
    {
        uiPanelTutorio4.SetActive(true);
        StartCoroutine(ShowText5());
        MoneyHand.SetActive(true);
        // customerTextTutorial[0].text = "These customers really love their stuff. They’ll do anything to get it back—seriously!";
        buttonObject.SetActive(true);
        buttonFunction2.onClick.RemoveAllListeners();
        //buttonFunction2.onClick.AddListener(Tutorial6);
    }
    IEnumerator ShowText5()
    {
        uiText2.text = "";
        foreach (char c in fullText5)
        {
            uiText2.text += c;
            yield return new WaitForSeconds(delay);
        }
    }
    public void Tutorial6()
    {
        uiPanelTutorio4.SetActive(true);
        StartCoroutine(ShowText6());
        buttonFunction2.onClick.RemoveAllListeners();
        // customerTextTutorial[0].text = "If the item isn't on your table, send the customer back. You'll get their phone number, so remember to call when it turns up.";
        buttonObject.SetActive(false);
        PhoneObj.SetActive(true);
        StartCoroutine(Tutorial6Routine());
    }
    IEnumerator ShowText6()
    {
        uiText2.text = "";
        foreach (char c in fullText6)
        {
            uiText2.text += c;
            yield return new WaitForSeconds(delay);
        }
    }
    public void Tutorrial66()
    {
        uiPanelTutorio4.SetActive(true);
        StartCoroutine(ShowText66());

        buttonFunction2.onClick.RemoveAllListeners();
    }
    IEnumerator ShowText66()
    {
        uiText2.text = "";
        foreach (char c in fullText66)
        {
            uiText2.text += c;
            yield return new WaitForSeconds(delay);
        }
    }
    IEnumerator Tutorial6Routine()
    {
        yield return new WaitForSeconds(3f);
        customers[1].GetComponent<CustomerMovement>().MoveIn(1);
        customers[1].GetComponent<TutorialCustomer>().HandleNormalOrder(1, 47);
        customerTextTutorial[1].text = "I lost my Potion.";
        yield return new WaitForSeconds(1f);
        HandDontHave.SetActive(true);
        //StartCoroutine(MoveHandFromTo(
        //   item,
        //   customers[1],
        //   -300f,
        //   2f));
        RectTransform canvasRect = handMove.transform.parent as RectTransform;

        // Convert start world pos to UI local position
        Vector3 screenStart = Camera.main.WorldToScreenPoint(phone.transform.position);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            screenStart,
            null,
            out Vector2 localStart
        );
        HandPhone.GetComponent<RectTransform>().anchoredPosition = localStart;
        tutorialCustomer.ActiveButton(true);
        yield return new WaitUntil(() => _isDone);
        Money[1].SetActive(true);
        _isDone = false;
        customers[1].GetComponent<CustomerMovement>().MoveOut();
        //MoveBelt(47, 33, 39);
        customerTextTutorial[0].text = "How sweet, you're their lost-and-found lifeline ...Whether they remember you or not.";
        yield return new WaitForSeconds(4f);
        StartCoroutine(Tutorial7Robber());
    }


    IEnumerator Tutorial7Robber()
    {
        uiPanelTutorio4.SetActive(true);
        StartCoroutine(ShowText7());
        customers[1].GetComponent<TutorialCustomer>().ActiveRobber();
        customerTextTutorial[1].text = "Give me that money";

        // customerTextTutorial[0].text = "Use the pepper spray on troublemakers by dragging it over them, that will stop them from stealing or scattering items around.";
        yield return new WaitForSeconds(1);
        customers[1].GetComponent<CustomerMovement>().MoveIn(1);
        HandTutSpray.SetActive(true);
        float timeElapsed = 0f;
        int robCount = 1;
        float interval = 5f / 3f;
        spray.AddComponent<TutorialSpray>();
        while (!_isDone)
        {
            if (timeElapsed >= (interval * robCount - 0.1f) && robCount < 4)
            {
                customers[1].GetComponent<TutorialCustomer>().PlayRobber();
                robCount++;
            }
            timeElapsed += Time.deltaTime;
            yield return null;
        }
        HandTutSpray.SetActive(false);
        _isDone = false;
        customers[1].GetComponent<CustomerMovement>().MoveOut();
        yield return new WaitForSeconds(1f);
        uiPanelTutorio4.SetActive(true);
        StartCoroutine(ShowText77());
        //customerTextTutorial[0].text = "Rookie tip: spray first, ask later. No paycheck is worth old junk!";
        // buttonObject.SetActive(true);
        buttonFunction2.onClick.RemoveAllListeners();
        buttonFunction2.onClick.AddListener(EndTut);
    }
    IEnumerator ShowText7()
    {
        uiText2.text = "";
        foreach (char c in fullText7)
        {
            uiText2.text += c;
            yield return new WaitForSeconds(delay);
        }
    }
    IEnumerator ShowText77()
    {
        uiText2.text = "";
        foreach (char c in fullText77)
        {
            uiText2.text += c;
            yield return new WaitForSeconds(delay);
        }
    }

    public void Tutorial8Box()
    {
        // item.SetActive(true);
        //customers[0].GetComponent<CustomerMovement>().MoveOut();
        uiPanelWelcome.SetActive(false);

        StartCoroutine(Tut8Routine());
    }
    IEnumerator Tut8Routine()
    {
        yield return new WaitForSeconds(1f);
        buttonFunction2.onClick.RemoveAllListeners();
        uiPanelTutorio4.SetActive(true);
        StartCoroutine(ShowText8());
        MoveBelt(8, 12, 20);
        //HandTutBox.SetActive(true);
        BlackBox.AddComponent<TutorialBox>();
       // yield return new WaitForSeconds(1.5f);

        StartCoroutine(MoveHandFromTo(
            itemsSpawn[0],
            box,
            -300f,
            2f));
        yield return new WaitUntil(() => _isDone);

        uiPanelTutorio4.SetActive(true);

        StartCoroutine(ShowText88());
        buttonFunction2.onClick.RemoveAllListeners();

        buttonFunction2.onClick.AddListener(EndTut);
    }
    IEnumerator ShowText8()
    {
        uiText2.text = "";
        foreach (char c in fullText8)
        {
            uiText2.text += c;
            yield return new WaitForSeconds(delay);
        }
    }
    IEnumerator ShowText88()
    {
        uiText2.text = "";
        foreach (char c in fullText88)
        {
            uiText2.text += c;
            yield return new WaitForSeconds(delay);
        }
    }
    public void loadscene()
    {
        SceneManager.LoadScene("GamePlay");
    }
    public void EndTut()
    {
        GameLauncher.Instance.PlayerDataManager.TutorialCompleted = true;
        SceneManager.LoadScene("GamePlay");
    }
    // gọi khi lần đầu bấm dont have_________________________________________________
    public void BeltTutorial6()
    {
        MoveBelt(47, 33, 39);
       
        
    }

    public void callBlackCustomer()
    {
        tutorialCustomer.CallBack();
        
       
        
        StartCoroutine(MoveHandFromTo(
            itemsSpawn[3],
            customers[1],
            -300f,
            2f));
    }
    // Belt scripts__________________________________________________________________
    public void MoveBelt(int id1, int id2, int id3)
    {
        SpawnItemsAndMoveDrone(id1, id2, id3);
        DG.Tweening.Sequence _sequence = DOTween.Sequence();
        _sequence.Join(belts[_belt1].transform.DOMove(_loopPosition2, 1f));
        _sequence.Join(belts[_belt2].transform.DOMove(belts[2].transform.position, 1f));
        _sequence.SetId(this);
        _sequence.OnComplete(LoopBelt);
    }



    private void LoopBelt()
    {
        belts[_belt2].transform.position = _loopPosition1;
        int tmp = _belt2;
        _belt2 = _belt1;
        _belt1 = tmp;
    }
    private void SpawnItemsAndMoveDrone(int id1, int id2, int id3)
    {
        SpawnItem(itemLocation[0], id1);
        SpawnItem(itemLocation[1], id2);
        SpawnItem(itemLocation[2], id3);
        CountItemOnBelt = 3;

    }
    private void SpawnItem(Transform itemLocation, int id)
    {
        GameObject item = Instantiate(itemDatabase.items[id - 1].prefab, itemLocation.position, itemDatabase.items[id - 1].prefab.transform.rotation);
        item.transform.SetParent(belts[_belt1].transform);
        itemsSpawn.Add(item);
        item.GetComponent<ItemID>().ID = id;
        item.GetComponent<ItemID>().ItemName = itemDatabase.items[id - 1].itemName;
        item.GetComponent<ItemID>().value = itemDatabase.items[id - 1].value;
    }

    public void OffMoney(int index)
    {
        Money[index].SetActive(false);
    }
    #endregion
}
