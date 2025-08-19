using UnityEngine;
[SerializeField]
[CreateAssetMenu(fileName = "ShopItemData", menuName = "Shop/Item", order = 1)]
[System.Serializable]
public class ShopItemData
{
    
    public string key;
    public string name;
    public int price;
    public int maxCount = 1;
    public Sprite icon;
    public string description;
}
