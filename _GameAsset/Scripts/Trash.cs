using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trash : MonoBehaviour
{
    private Animator animator;
    [SerializeField] private GameManager GameManager;
    [SerializeField] private UIManager UIManager;
    public float shrinkDuration = 0.01f; // Thời gian thu nhỏ (càng nhỏ càng nhanh)
    public string targetLayer = "Item"; // Tên Layer muốn kiểm tra
    public int DiscardItems = 0;
    public int PenaltyItemIntrash = 0;

    void Start()
    {
        animator = GetComponent<Animator>();
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Item"))
            HandleDeleteItem(collision);
        if (collision.gameObject.layer == LayerMask.NameToLayer("PhoneNumber"))
            HandleDeletePhoneNumber(collision);
    }

    private void HandleDeletePhoneNumber(Collision collision)
    {
        //animator.SetBool("isDroped", true);
        StartCoroutine(ShrinkAndDestroy(collision.gameObject));
        int phoneNumber = 0;
        foreach (var number in CustomerManager.Instance.PhoneNumbers)
        {
            if (collision.gameObject == number.Value)
            {
                /*int id = CustomerManager.Instance.CustomerWaitDict[number.Key].ItemId;
                GameManager.ActiveItem.Add(id, Vector3.zero);
                GameManager.ItemWaitDict.Remove(id);*/
                CustomerManager.Instance.CustomerWaitDict.Remove(number.Key);
                phoneNumber = number.Key;
                break;
            }
        }
        CustomerManager.Instance.PhoneNumbers.Remove(phoneNumber);
    }

    private void HandleDeleteItem(Collision collision)
    {
        //animator.SetBool("isDroped", true);
        ItemID itemID = collision.gameObject.GetComponent<ItemID>();
        if (itemID != null)
        {
            if (GameManager.gameMode == GameMode.Normal)
            {
                UIManager.LostMoneyEffectTextTrash($"-${itemID.value}");
                GameManager.UpdateMoney(-itemID.value);
                PenaltyItemIntrash += itemID.value;
            }
            GameManager.Instance.RemoveItemFromDict(GameManager.Instance.ActiveItem, itemID.ID);
            GameManager.Instance.ItemWaitDict.Remove(itemID.ID);
        }
        StartCoroutine(ShrinkAndDestroy(collision.gameObject)); // Gọi Coroutine
    }

    IEnumerator ShrinkAndDestroy(GameObject obj)
    {
        if (obj == null) yield break; // Kiểm tra nếu obj null từ đầu

        Vector3 originalScale = obj.transform.localScale;
        float elapsedTime = 0f;
        obj.GetComponent<Rigidbody>().isKinematic = true;
        while (elapsedTime < shrinkDuration)
        {
            if (obj == null) yield break; // Nếu obj bị hủy giữa chừng, dừng coroutine

            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / shrinkDuration;
            obj.transform.localScale = Vector3.Lerp(originalScale, Vector3.zero, progress);
            yield return null; // Chờ frame tiếp theo
        }

        if (obj != null) // Kiểm tra lần cuối trước khi hủy
        {
            DiscardItems++;
            Destroy(obj);
        }
        //animator.SetBool("isDroped", false);
    }
    public void SetAnimBool(bool isOpen)
    {
        animator.SetBool("isOpen", isOpen);
    }
}
