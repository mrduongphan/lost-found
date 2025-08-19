using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Sirenix.OdinInspector;
#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(fileName = "SOGameResources", menuName = "Gamedata/CreateSOGameResources")]
[Serializable]
public class SOGameResources : ScriptableObject
{
    [Header("----------LEVEL RESOURCES----------")] [SerializeField]
    List<Sprite> _lstLevelIconSprite;
    [SerializeField] List<Sprite> _lstLevelHintSprite;
    
    public Sprite GetLevelSelectionIcon(int id)
    {
        return GetItemFromList(id, _lstLevelIconSprite);
    }

    public Sprite GetLevelSelectionIconByAddress(string id)
    {
        Sprite icon = _lstLevelIconSprite.Find(x => x.name.Equals(id));
        if (icon)
            return icon;
        else
            return _lstLevelIconSprite[0];
    }
    
    public Sprite GetHintLevelSprite(int id)
    {
        return GetItemFromList(id, _lstLevelHintSprite);
    }

    public Sprite GetHintLevelSpriteByAddress(string id)
    {
        Sprite hint = _lstLevelHintSprite.Find(x => x.name.Equals(id));
        if (hint)
            return hint;
        else
            return _lstLevelHintSprite[0];
    }
    
    public static T GetItemFromList<T>(int id, List<T> itemList)
    {
        if (itemList.Count > 0)
        {
            if (id >= 0 && id < itemList.Count)
                return itemList[id];
            else
                return itemList[0];
        }
        else
        {
            Debug.LogWarning("Resource list is empty");
            return default;
        }
    }
}
