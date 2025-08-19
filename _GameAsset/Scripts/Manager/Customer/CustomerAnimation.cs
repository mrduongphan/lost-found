using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomerAnimation : MonoBehaviour
{
    [SerializeField] private Animator normalAnim;
    [SerializeField] private Animator beggarAnim;
    [SerializeField] private Animator robberAnim;
    [SerializeField] private Animator securityAnim;
    [SerializeField] private Animator mafiaAnim;
    public void PlayNormalAnimWalk()
    {
        normalAnim.SetBool("isWalking", true);
    }

    public void PlayNormalAnimIdle()
    {
        normalAnim.SetBool("isWalking", false);
    }
    //Beggar
    public void PlayBeggarAnimWalk()
    {
        beggarAnim.SetBool("isWalking", true);
    }

    public void PlayBeggarAnimIdle()
    {
        beggarAnim.SetBool("isWalking", false);
    }
    //Robber
    public void PlayRobberAnimWalk()
    {
        robberAnim.SetBool("isWalking", true);
    }

    public void PlayRobberAnimIdle()
    {
        robberAnim.SetBool("isWalking", false);
    }
    //Security
    public void PlaySecurityAnimWalk()
    {
        securityAnim.SetBool("isWalking", true);
    }

    public void PlaySecurityAnimIdle()
    {
        securityAnim.SetBool("isWalking", false);
    }
    //Mafia
 public void PlayMafiaAnimWalk()
    {
        securityAnim.SetBool("isWalking", true);
    }

    public void PlayMafiaAnimIdle()
    {
        securityAnim.SetBool("isWalking", false);
    }
}
