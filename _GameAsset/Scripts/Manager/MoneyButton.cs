using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MoneyButton : MonoBehaviour
{
    [SerializeField] TMP_Text textMoney;
    int money=0;
    public void SetMoney(int money)
    {
        this.money = money;
        textMoney.text = $"+${money}";
    }
    public void AddMoney()
    {
        // Chuyển đổi vị trí world space sang screen space
        Vector2 screenPos = Camera.main.WorldToScreenPoint(transform.position);
        UIManager.Instance.SpawnTextAddMoney(screenPos, $"+${money}",money);
        Destroy(this.gameObject);
    }

    public event System.Action OnDestroyed;
    
    private void OnDestroy()
    {
        OnDestroyed?.Invoke();
    }
}
