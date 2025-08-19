using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialSpray : MonoBehaviour
{
    void OnTriggerEnter(Collider collision)
    {
        TutorialCustomer tutorialCustomer = collision.GetComponent<TutorialCustomer>();
        if (tutorialCustomer == null)
            return;
        tutorialCustomer.IsSprayed = true;
    }

}
