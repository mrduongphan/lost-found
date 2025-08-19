using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PopupNoti : Singleton<PopupNoti>
{
    [SerializeField] Canvas _canvas;

    [SerializeField] UIPopupTween _internetPopup;
    

    private void Start()
    {
        _canvas= this.GetComponent<Canvas>();
    }
    public bool GetInternetPopupActive()
    {
        return _internetPopup.gameObject.activeSelf;
    }
    [ContextMenu("open internet popup")]
    public void ShowInternetPopup()
    {
        if (!_internetPopup.OnTween)
        {
            _canvas.sortingOrder = 32767;
            _internetPopup.gameObject.SetActive(true);
        }
    }
    public void DisableInternetPopup()
    {
        if (!SDKCaller.I.GetInternetState())
        {
            ShowInternetPopup();
        }
        else
        {
            _internetPopup.gameObject.SetActive(false);
        }
    }
}
