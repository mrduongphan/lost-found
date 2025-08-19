using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class CustomerMovement : MonoBehaviour
{
    private Tween tween;
    private Animator animator;
    [SerializeField] private GameObject character;
    private void Start()
    {
        animator = GetComponentInChildren<Animator>();
    }
    public void MoveIn(int indexCustomer)
    {
        //PlayAnimWalk();
        StartCoroutine(RotateCharacter(new Vector3(0, 0, 0)));
        if (indexCustomer == 0)
            tween = this.transform.DOMoveZ(-13f * 0.03f, 1f).SetId(this);
        else     
            tween = this.transform.DOMoveZ(-9.2f * 0.03f, 1f).SetId(this);

        GameEvents.OnSetMoveIn();

    }

    public void MoveOut()
    {
        //PlayAnimWalk();
        /*StartCoroutine(RotateCharacter(new Vector3(0, 0, 0))); 
        tween = this.transform.DOMove(new Vector3(transform.position.x, 0, 1.9f), 1f).SetId(this);*/
        StartCoroutine(RotateCharacter(new Vector3(0, 180, 0))); 
        tween = this.transform.DOMoveZ( -47.2f*0.03f, 1f).SetId(this);
    }
    private IEnumerator RotateCharacter(Vector3 targetRotation)
    {
        float duration = 0.2f;
        float elapsed = 0;
        Quaternion startRotation = character.transform.rotation;
        Quaternion endRotation = Quaternion.Euler(targetRotation);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            character.transform.rotation = Quaternion.Lerp(startRotation, endRotation, t);
            yield return null;
        }
        character.transform.rotation = endRotation;
    }
    void OnDisable()
    {
        tween.Kill(this);
    }
    void PlayAnimWalk()
    {
        animator.SetBool("isWalking", true);
    }

    void PlayAnimIdle()
    {
        animator.SetBool("isWalking", false);
    }
}
