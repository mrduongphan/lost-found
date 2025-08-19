using DG.Tweening;
using UnityEngine;

public class UIPopupTween : MonoBehaviour
{
    [SerializeField] RectTransform _target;

    public bool OnTween { get; private set; }
    private void OnEnable()
    {
        ShowPopup();
    }
    //private void OnDisable()
    //{
        
    //}
    void ShowPopup()
    {
        OnTween = true;
        _target.localScale = Vector3.one * 0.5f;
        _target.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack).OnComplete(() => OnTween = false);
    }
}
