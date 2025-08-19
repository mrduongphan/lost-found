using System.Collections.Generic;
using UnityEngine;

public class BeltCountItem : MonoBehaviour
{
    [SerializeField] TranmissionBelt tranmissionBelt;
    private void OnCollisionEnter(Collision collision)
    {
        ItemID item = collision.gameObject.GetComponent<ItemID>();
        if (item == null) return;
        if (!tranmissionBelt.itemsOnBelt.Contains(collision.gameObject))
        {
            tranmissionBelt.itemsOnBelt.Add(collision.gameObject);
        }
        tranmissionBelt.MoneyOnBelt += item.value;
        tranmissionBelt.ItemOnBeltAmount++;
        collision.transform.SetParent(this.transform);
        if (!GameManager.Instance.InactiveItem.ContainsKey(item.ID))
        {
            GameManager.Instance.InactiveItem.Add(item.ID, collision.transform.position);
            GameManager.Instance.ActiveItem.Remove(item.ID);
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        ItemID item = collision.gameObject.GetComponent<ItemID>();
        if (item == null) return;
        tranmissionBelt.itemsOnBelt.Remove(collision.gameObject);
        tranmissionBelt.MoneyOnBelt -= item.value;
        tranmissionBelt.ItemOnBeltAmount--;
        collision.transform.SetParent(null);
        if (!GameManager.Instance.ActiveItem.ContainsKey(item.ID))
        {
            GameManager.Instance.ActiveItem.Add(item.ID, collision.transform.position);
            GameManager.Instance.InactiveItem.Remove(item.ID);
        }

    }

}