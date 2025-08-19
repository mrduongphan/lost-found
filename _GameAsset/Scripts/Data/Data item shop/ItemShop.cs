using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ShopItemDatabase", menuName = "Shop/ItemDatabase", order = 2)]
public class ShopItemDatabase : ScriptableObject
{
    public List<ShopItemData> allItems = new List<ShopItemData>();
}