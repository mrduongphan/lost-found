using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class BoxBlackMarket : MonoBehaviour
{
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Item"))
            HandleAddItem(collision);
            
    }
    private void HandleAddItem(Collider collision)
    {
        ItemID itemID = collision.gameObject.GetComponent<ItemID>();
        if (itemID != null)
        {
            itemID.transform.DOScale(itemID.transform.localScale * 0.5f, 0.5f);
            itemID.gameObject.layer = LayerMask.NameToLayer("Default");
            GameLauncher.Instance.PlayerDataManager.AddItemToBlackMarket(itemID.ID);
            
        }
    }
}
