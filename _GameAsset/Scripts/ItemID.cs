using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemID : MonoBehaviour
{
    public int ID { get; set; }
    public string ItemName { get; set; }
    public int value { get; set; }
    public void Start()
    {
        if (GameManager.Instance)
            Invoke("UpdatePosition", GameManager.Instance.timeRemaning);
    }
    public void UpdatePosition()
    {
        if (GameManager.Instance)
        {
            if (GameManager.Instance.ActiveItem.ContainsKey(ID))
                GameManager.Instance.ActiveItem[ID] = transform.position;
            else
                StartCoroutine(WaitTillInBoard());

        }
    }
    IEnumerator WaitTillInBoard()
    {
        while (true)
        {
            if (GameManager.Instance.ActiveItem.ContainsKey(ID))
                GameManager.Instance.ActiveItem[ID] = transform.position;
            yield return null;
        }
    }
}
