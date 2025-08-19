using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PanelShop : MonoBehaviour
{
    [SerializeField]
    public ShopItemDatabase shopItemDatabase;
    public PanelSell panelSell;
    public GameObject objectTarget;
    [SerializeField] List<GameObject> UIItem;
    private void Start()
    {
        panelSell.gameObject.SetActive(false);
        for (int i=0;i<shopItemDatabase.allItems.Count;i++)
        {
           
            if (PlayerPrefs.GetInt( shopItemDatabase.allItems[i].key) != 0)
            {
                foreach (var item in UIItem)
                {
                    if (item.name == shopItemDatabase.allItems[i].name)
                    {
                        if (PlayerPrefs.GetInt(shopItemDatabase.allItems[i].key) == shopItemDatabase.allItems[i].maxCount)

                            item.SetActive(false); 
                                    
                    }
                }
            }
        }
    }
    public void BuyItem(string keyItem)
    {
        GameObject clickedObject = EventSystem.current.currentSelectedGameObject;
        if (clickedObject != null)
        {
            objectTarget = clickedObject;
        }
        for (int i = 0; i < shopItemDatabase.allItems.Count; i++)
        {
            if (shopItemDatabase.allItems[i].key == keyItem) 
            {
                panelSell.SetInfo(shopItemDatabase.allItems[i], objectTarget);
            }
        }
    }
}
