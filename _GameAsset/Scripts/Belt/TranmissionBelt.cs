using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class TranmissionBelt : MonoBehaviour
{
    public int MoneyOnBelt { get; set; }
    public int ItemOnBeltAmount { get; set; }
    public List<GameObject> itemsOnBelt = new List<GameObject>();
    [SerializeField] private Transform[] itemLocation;
    [SerializeField] private GameObject[] belts;
    [SerializeField] private GameObject fly;
    private Vector3 _loopPosition1;
    private Vector3 _loopPosition2;
    private int _belt1;
    private int _belt2;
    public int removedCount = 0;
    public int totalValue = 0;
    private void Start()
    {
        _belt1 = 0;
        _belt2 = 1;
        _loopPosition1 = belts[0].transform.position;
        _loopPosition2 = belts[1].transform.position;
        if (GameManager.Instance.gameMode == GameMode.Easy)
            InvokeRepeating("Control", 0f, 24f);
        else InvokeRepeating("Control", 0f, 24f);
        Invoke("Cancel", GameManager.Instance.timeRemaning);
        Debug.Log(GameManager.Instance.timeRemaning);
    }

    private void Cancel()
    {
        CancelInvoke("Control");
        if (GameManager.Instance.gameMode == GameMode.Normal)
            if (ItemOnBeltAmount > 0 && MoneyOnBelt > 0)
            {
                RemoveAllItemsFromBelt();
                UIManager.Instance.LostMoneyEffectTextBelt("-$" + MoneyOnBelt);
                GameManager.Instance.UpdateMoney(-MoneyOnBelt);
                MoneyOnBelt = 0;
            }
    }
    private void Control()
    {
        switch (GameManager.Instance.gameMode)
        {
            case GameMode.Easy:
                if (ItemOnBeltAmount == 0)
                    Move();
                break;
            case GameMode.Normal:
                if (ItemOnBeltAmount > 0 && MoneyOnBelt > 0)
                {
                    RemoveAllItemsFromBelt();
                    UIManager.Instance.LostMoneyEffectTextBelt("-$" + MoneyOnBelt);
                    GameManager.Instance.UpdateMoney(-MoneyOnBelt);
                    MoneyOnBelt = 0;
                }
                Move();
                break;
        }
    }

    public void Move()
    {
        SpawnItemsAndMoveDrone();
        RotateFly();
        Invoke("MoveBelt", 0.2f);
        Invoke("RotateFly", 2f);
    }

    public void MoveBelt()
    {
        Sequence _sequence = DOTween.Sequence();
        _sequence.Join(belts[_belt1].transform.DOMove(_loopPosition2, 1f));
        _sequence.Join(belts[_belt2].transform.DOMove(belts[2].transform.position, 1f));
        _sequence.SetId(this);
        _sequence.OnComplete(LoopBelt);
    }
    private void OnDisable()
    {
        DOTween.Kill(this);
    }

    private void LoopBelt()
    {
        belts[_belt2].transform.position = _loopPosition1;
        int tmp = _belt2;
        _belt2 = _belt1;
        _belt1 = tmp;
    }
    private void SpawnItemsAndMoveDrone()
    {
        int itemAmount = 3;
        while (itemAmount > 0)
        {
            int id = GameManager.Instance.GetRandomKeyDict(GameManager.Instance.InactiveItem);
            GameManager.Instance.RemoveItemFromDict(GameManager.Instance.InactiveItem, id);
            SpawnItem(itemLocation[itemAmount - 1], id);
            itemAmount--;
        }
    }
    private void SpawnItem(Transform itemLocation, int id)
    {
        GameObject item = Instantiate(GameManager.Instance.itemDatabase.items[id - 1].prefab, itemLocation.position, GameManager.Instance.itemDatabase.items[id - 1].prefab.transform.rotation);
        item.transform.SetParent(belts[_belt1].transform);
        item.GetComponent<ItemID>().ID = id;
        item.GetComponent<ItemID>().ItemName = GameManager.Instance.itemDatabase.items[id - 1].itemName;
        item.GetComponent<ItemID>().value = GameManager.Instance.itemDatabase.items[id - 1].value;

    }

    private void RotateFly()
    {
        if (fly != null)
        {
            Vector3 currentRotation = fly.transform.localRotation.eulerAngles;
            if (currentRotation.y == 90) // Check for initial parent rotation
            {
                fly.transform.DORotate(new Vector3(0, -90, 0), 0.5f); // Rotate to 90 from -90
            }
            else
            {
                fly.transform.DORotate(new Vector3(0, 90, 0), 0.5f); // Rotate back to -90
            }
        }
    }
    public void RemoveAllItemsFromBelt()
    {

        foreach (GameObject item in itemsOnBelt)
        {
            if (item != null)
            {
                ItemID itemID = item.GetComponent<ItemID>();

                // Cập nhật GameManager trước khi xóa
                if (itemID != null)
                {
                    GameManager.Instance.InactiveItem.Remove(itemID.ID);
                    GameManager.Instance.ActiveItem.Remove(itemID.ID);
                    // Tăng số lượng và tổng giá trị
                    removedCount++;
                    totalValue += itemID.value;
                }

                // Reset parent
                item.transform.SetParent(null);

                // Xóa object
                Destroy(item);
            }
        }

        // Clear danh sách và reset counter
        itemsOnBelt.Clear();

    }
}
