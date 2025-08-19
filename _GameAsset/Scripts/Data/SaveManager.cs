using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Mathematics;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;
    [SerializeField] ItemDatabase itemDatabase;
    public Dictionary<string, Vector3> itemPositions = new Dictionary<string, Vector3>();

    void Awake()
    {
        Instance = this;
    }
    public void SavePositions()
    {
        ItemPositionList dataList = new ItemPositionList();

        foreach (var item in GameManager.Instance.ActiveItem)
        {
            if (item.Key!=0)
            dataList.items.Add(new ItemPositionData
            {
                itemID = item.Key,
                x = item.Value.x,
                y = item.Value.y,
                z = item.Value.z
            });
        }

        string json = JsonUtility.ToJson(dataList, true);
        File.WriteAllText(Application.persistentDataPath + "/itemPositions.json", json);
        Debug.Log("Saved to: " + Application.persistentDataPath + "/itemPositions.json");
    }

    public void LoadAndInstantiateItems()
    {
        string path = Application.persistentDataPath + "/itemPositions.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            ItemPositionList dataList = JsonUtility.FromJson<ItemPositionList>(json);
            if (dataList.items.Count > 0)
            {
                foreach (var data in dataList.items)
                {
                    GameObject prefab = Instantiate(itemDatabase.items[data.itemID - 1].prefab, new Vector3(data.x, data.y, data.z),itemDatabase.items[data.itemID - 1].prefab.transform.rotation);
                 
                    ItemID PrefabID = prefab.GetComponent<ItemID>();
                    PrefabID.ID = data.itemID;
                    PrefabID.ItemName = itemDatabase.items[data.itemID - 1].itemName;
                    PrefabID.value = itemDatabase.items[data.itemID - 1].value;
                    GameManager.Instance.ActiveItem.Add(data.itemID,Vector3.zero);
                }
            }

        }
    }

}
[System.Serializable]
public class ItemPositionData
{
    public int itemID;
    public float x, y, z;
}

[System.Serializable]
public class ItemPositionList
{
    public List<ItemPositionData> items = new List<ItemPositionData>();
}