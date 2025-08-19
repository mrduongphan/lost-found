using UnityEngine;

using System;
using UnityEngine.UI;
[SerializeField]
[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]

[System.Serializable]
public class Item
{
    public int id;
    public string itemName;
    public GameObject prefab;
    public int value;
    public Sprite icon;
}