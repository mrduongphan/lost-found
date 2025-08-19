using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class QRCodeReaderGamePlay : MonoBehaviour
{
    [SerializeField] GameObject BoxCheck;
    [SerializeField] GameObject QRObject;
    Collider col;
    bool _canScan;
    void Start()
    {
        col = GetComponent<Collider>();
    }
    public void StartScan()
    {
        col.isTrigger = true;
        QRObject.transform.rotation = Quaternion.Euler(0, 0, 0);
        _canScan = true;
    }

    public void EndScan()
    {
        col.isTrigger = false;
        QRObject.transform.rotation = Quaternion.Euler(0, 0,-90 );
        _canScan = false;

    }
    public void OnTriggerEnter(Collider other)
    {
        if (_canScan && GameManager.Instance.timeRemaning >0 && other.gameObject.layer == LayerMask.NameToLayer("PhoneNumber"))
        {
            TMP_Text tMP_Text = other.gameObject.GetComponentInChildren<TMP_Text>();
            if (tMP_Text != null)
            {
                _canScan = false;
                string text = tMP_Text.text.Replace("-", "");
                CustomerManager.Instance.CallBack(int.Parse(text));
            }
        }
    }
   
}
