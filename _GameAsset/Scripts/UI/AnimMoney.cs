using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AnimMoney : MonoBehaviour
{
    private Animator animator;
    [SerializeField] TMP_Text money;

    void Start()
    {
        animator = gameObject.GetComponent<Animator>();
        
        money.alpha =0;
    }
    public void InscreaseMoney(string change)
    {
        money.alpha=1;
        money.text = change;
        animator.Play("MoneyInscrease",-1,0f);
    }

    public void DescreaseMoney(string change)
    {
        money.alpha=1;
        money.text = change;
        animator.Play("MoneyDescrease",-1,0f);
    }

}
