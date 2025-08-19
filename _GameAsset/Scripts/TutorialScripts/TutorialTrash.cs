using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialTrash : MonoBehaviour
{
    private Animator animator;
    public float shrinkDuration = 0.01f; // Thời gian thu nhỏ (càng nhỏ càng nhanh)
    public string targetLayer = "Item"; // Tên Layer muốn kiểm tra
    public int DiscardItems = 0;
    public int PenaltyItemIntrash = 0;

    void Start()
    {
        animator = GetComponent<Animator>();
    }
    public void SetAnimBool(bool isOpen)
    {
        animator.SetBool("isOpen", isOpen);
    }
}
