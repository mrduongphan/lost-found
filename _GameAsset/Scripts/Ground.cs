using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ground : MonoBehaviour
{
    [SerializeField] Transform board;
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("ItemDrag"))
            BackToBoard(collision.gameObject);
        if (collision.gameObject.CompareTag("Item"))
            BackToBoard(collision.gameObject);
    }

    void BackToBoard(GameObject item)
    {
        item.transform.position = board.transform.position + new Vector3(0,0.5f,0);
        item.GetComponent<Rigidbody>().velocity = Vector3.zero;
    }
}
